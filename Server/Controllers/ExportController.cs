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

        public ExportController(IAppDbContext context)
        {
            _context = context;
        }

        [HttpGet("alunos-completos")]
        public async Task<IActionResult> Exportar()
        {
            var alunos = await _context.Alunos
                .Include(a => a.HistoricosEscolares)
                    .ThenInclude(h => h.ItensHistorico)
                    .ThenInclude(i => i.Disciplina)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                    .ThenInclude(iq => iq.Pergunta)
                .ToListAsync();

            var export = alunos.Select(a => new AlunoExportDto
            {
                Id = a.Id,
                Nome = a.Nome,
                Email = a.Email,
                Cidade = a.Cidade,
                DataNascimento = a.DataNascimento,
                HistoricosEscolares = a.HistoricosEscolares.Select(h => new HistoricoExportDto
                {
                    Id = h.Id,
                    Serie = h.Serie,
                    Ano = h.Ano.Year,
                    Itens = h.ItensHistorico.Select(i => new ItemHistoricoExportDto
                    {
                        Disciplina = i.Disciplina.Nome,
                        AreaConhecimento = i.Disciplina.AreaConhecimento,
                        Nota = i.Nota,
                        Frequencia = i.Frequencia
                    }).ToList()
                }).ToList(),
                Questionarios = a.Questionarios.Select(q => new QuestionarioExportDto
                {
                    Tipo = q.Tipo,
                    Nome = q.Nome,
                    Itens = q.ItemQuestionarios.Select(iq => new ItemQuestionarioExportDto
                    {
                        Pergunta = iq.Pergunta.Titulo,
                        Resposta = iq.Opcao?.Descricao ?? iq.RespostaTexto,
                        Valor = iq.RespostaValor
                    }).ToList()
                }).ToList()
            }).ToList();

            return Ok(export);
        }
    }
}
