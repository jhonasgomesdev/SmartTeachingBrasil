using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs.Export;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExportController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public ExportController(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet("alunos-completos")]
        public async Task<IActionResult> GetAlunosCompletos()
        {
            // Carrega todas as relações explicitamente
            var alunos = await _context.Alunos
                .Include(a => a.HistoricosEscolares)
                    .ThenInclude(h => h.ItensHistorico)
                        .ThenInclude(i => i.Disciplina)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(iq => iq.Pergunta)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(iq => iq.Opcao)
                .AsNoTracking()
                .ToListAsync();

            var result = alunos.Select(a => new
            {
                id = a.Id,
                nome = a.Nome,
                email = a.Email,
                cidade = a.Cidade,
                dataNascimento = a.DataNascimento,
                historicosEscolares = a.HistoricosEscolares.Select(h => new
                {
                    id = h.Id,
                    serie = h.Serie,
                    ano = h.Ano.Year,
                    itens = h.ItensHistorico.Select(i => new
                    {
                        disciplina = i.Disciplina.Nome,
                        areaConhecimento = i.Disciplina.AreaConhecimento,
                        nota = i.Nota,
                        frequencia = i.Frequencia
                    })
                }),
                questionarios = a.Questionarios.Select(q => new
                {
                    tipo = q.Tipo,
                    nome = q.Nome,
                    itens = q.ItemQuestionarios.Select(iq => new
                    {
                        pergunta = iq.Pergunta.Titulo,
                        resposta = iq.Opcao != null ? iq.Opcao.Descricao : iq.RespostaTexto,
                        valor = iq.RespostaValor
                    })
                })
            });

            return Ok(result);
        }

        [HttpGet("alunos-detalhados")]
        public async Task<ActionResult<List<AlunoExportDto>>> GetAlunosDetalhados()
        {
            // AsNoTracking + projeção via AutoMapper evita ciclos e overfetch
            var alunos = await _context.Alunos
                .AsNoTracking()
                .Include(a => a.HistoricosEscolares)
                    .ThenInclude(h => h.ItensHistorico)
                        .ThenInclude(ih => ih.Disciplina)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(iq => iq.Pergunta)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(iq => iq.Opcao)
                .ToListAsync();

            var dto = _mapper.Map<List<AlunoExportDto>>(alunos);
            return Ok(dto);
        }
    }
}