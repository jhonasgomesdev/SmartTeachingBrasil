using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs;
using Server.Models;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QuestionariosController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly ILogger<QuestionariosController> _logger;

        public QuestionariosController(IAppDbContext context, ILogger<QuestionariosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // ✅ Corrigido: havia duplicidade [HttpPost]
        [HttpPost]
        public async Task<ActionResult<QuestionarioResponseDto>> Create(QuestionarioCreateDto dto)
        {
            // 1️⃣ Validação de integridade
            var alunoExiste = await _context.Alunos.AnyAsync(a => a.Id == dto.AlunoId);
            if (!alunoExiste)
            {
                _logger.LogWarning("Tentativa de criar questionário para aluno inexistente (ID={AlunoId})", dto.AlunoId);
                return NotFound($"Aluno com ID {dto.AlunoId} não encontrado.");
            }

            // 2️⃣ Criação do questionário (aceita null em AlunoId)
            var questionario = new Questionario
            {
                AlunoId = dto.AlunoId,
                Tipo = dto.Tipo,
                Nome = $"Questionário {dto.Tipo}",
                Descricao = $"Questionário do tipo {dto.Tipo}",
                ItemQuestionarios = new List<ItemQuestionario>()
            };

            _context.Questionarios.Add(questionario);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Questionário {Tipo} criado para Aluno {AlunoId} (ID={QuestionarioId})",
                dto.Tipo, dto.AlunoId, questionario.Id);

            // 3️⃣ Mapeamento da resposta
            var response = new QuestionarioResponseDto
            {
                Id = questionario.Id,
                Nome = questionario.Nome,
                Tipo = questionario.Tipo,
                Descricao = questionario.Descricao,
                AlunoId = questionario.AlunoId ?? 0,
                DataCriacao = DateTime.UtcNow,
                Perguntas = new List<PerguntaDto>()
            };

            // 4️⃣ Retorno RESTful com Location Header
            return CreatedAtAction(nameof(GetCompleto), new { id = questionario.Id }, response);
        }

        [HttpGet("aluno/{alunoId}")]
        public async Task<ActionResult<List<QuestionarioResponseDto>>> GetByAluno(int alunoId)
        {
            // ✅ Corrigido: evita comparar nullables diretamente
            var questionarios = await _context.Questionarios
                .Where(q => q.AlunoId.HasValue && q.AlunoId.Value == alunoId)
                .Include(q => q.ItemQuestionarios)
                .ToListAsync();

            var response = questionarios.Select(q => new QuestionarioResponseDto
            {
                Id = q.Id,
                Nome = q.Nome,
                Tipo = q.Tipo,
                Descricao = q.Descricao,
                AlunoId = q.AlunoId ?? 0,
                DataCriacao = DateTime.Now,
                Perguntas = new List<PerguntaDto>()
            }).ToList();

            return Ok(response);
        }

        [HttpGet("{id}/completo")]
        public async Task<ActionResult<QuestionarioResponseDto>> GetCompleto(int id)
        {
            var questionario = await _context.Questionarios
                .Include(q => q.ItemQuestionarios)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (questionario == null) return NotFound();

            var perguntas = await _context.Perguntas
                .Where(p => p.Tipo == questionario.Tipo)
                .Include(p => p.Opcoes)
                .ToListAsync();

            var response = new QuestionarioResponseDto
            {
                Id = questionario.Id,
                Nome = questionario.Nome,
                Tipo = questionario.Tipo,
                Descricao = questionario.Descricao,
                AlunoId = questionario.AlunoId ?? 0,
                DataCriacao = DateTime.Now,
                Perguntas = perguntas.Select(p => new PerguntaDto
                {
                    Id = p.Id,
                    Tipo = p.Tipo,
                    Titulo = p.Titulo,
                    Descricao = p.Descricao,
                    Opcoes = p.Opcoes.Select(o => new OpcaoDto
                    {
                        Id = o.Id,
                        Descricao = o.Descricao,
                        Valor = o.Valor
                    }).ToList()
                }).ToList()
            };

            return Ok(response);
        }

        [HttpPost("{id}/responder")]
        public async Task<IActionResult> Responder(int id, ResponderQuestionarioDto dto)
        {
            var questionario = await _context.Questionarios.FindAsync(id);
            if (questionario == null) return NotFound();

            foreach (var resposta in dto.Respostas)
            {
                var item = new ItemQuestionario
                {
                    QuestionarioId = id,
                    PerguntaId = resposta.PerguntaId,
                    OpcaoId = resposta.OpcaoId,
                    RespostaTexto = resposta.RespostaTexto,
                    RespostaValor = resposta.RespostaValor,
                    DataResposta = DateTime.Now,
                    Sequencial = dto.Respostas.IndexOf(resposta) + 1
                };

                _context.ItensQuestionario.Add(item);
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = "Questionário respondido com sucesso" });
        }

        [HttpGet("{id}/respostas")]
        public async Task<ActionResult<List<RespostaDto>>> GetRespostas(int id)
        {
            var respostas = await _context.ItensQuestionario
                .Where(iq => iq.QuestionarioId == id)
                .Include(iq => iq.Pergunta)
                .Include(iq => iq.Opcao)
                .Select(iq => new RespostaDto
                {
                    PerguntaId = iq.PerguntaId,
                    OpcaoId = iq.OpcaoId,
                    RespostaTexto = iq.RespostaTexto,
                    RespostaValor = iq.RespostaValor
                })
                .ToListAsync();

            return Ok(respostas);
        }
    }
}