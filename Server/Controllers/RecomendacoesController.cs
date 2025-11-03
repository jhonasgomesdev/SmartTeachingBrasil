using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs;
using Server.Models;
using Server.Services;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecomendacoesController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly IRecomendacaoService _recomendacaoService;

        public RecomendacoesController(IAppDbContext context, IRecomendacaoService recomendacaoService)
        {
            _context = context;
            _recomendacaoService = recomendacaoService;
        }

        [HttpGet("aluno/{alunoId}")]
        public async Task<ActionResult<RecomendacaoResponseDto>> GetRecomendacoes(int alunoId)
        {
            var aluno = await _context.Alunos
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                .Include(a => a.HistoricosEscolares)
                    .ThenInclude(h => h.ItensHistorico)
                    .ThenInclude(i => i.Disciplina)
                .FirstOrDefaultAsync(a => a.Id == alunoId);

            if (aluno == null)
                return NotFound($"Aluno com ID {alunoId} não encontrado.");

            var recomendacoes = await _recomendacaoService.GerarRecomendacoesAsync(aluno);

            return Ok(new RecomendacaoResponseDto
            {
                AlunoId = alunoId,
                CursosRecomendados = recomendacoes,
                DataRecomendacao = DateTime.UtcNow
            });
        }
    }
}
