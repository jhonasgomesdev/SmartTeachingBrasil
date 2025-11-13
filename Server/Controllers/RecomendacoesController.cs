using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.DTOs;
using Server.Models;
using Server.Services;
using Server.Utils;

namespace Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RecomendacoesController : ControllerBase
    {
        private readonly IAppDbContext _context;
        private readonly PredictionService _predService;
        private readonly IRecomendacaoService _recomendacaoService;

        public RecomendacoesController(IAppDbContext context, PredictionService predService, IRecomendacaoService recomendacaoService)
        {
            _context = context;
            _recomendacaoService = recomendacaoService;
            _predService = predService;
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

            // ✅ Agora chamando corretamente os métodos estáticos
            var (mediaExatas, mediaHumanas, mediaBiologicas) = AlunoMetricsHelper.CalcularMediasPorArea(aluno);
            var (perfilMbti, perfilVocacional) = AlunoMetricsHelper.CalcularPerfis(aluno);

            var recomendacoesModelo = await _predService.PredictAsync(
                aluno.Id,
                mediaExatas, mediaHumanas, mediaBiologicas,
                perfilMbti, perfilVocacional
            );


            // Se o modelo retornou algo, usamos ele. Caso contrário, caímos no serviço padrão.
            var recomendacoes = recomendacoesModelo?.Any() == true
                ? recomendacoesModelo
                : await _recomendacaoService.GerarRecomendacoesAsync(aluno);

            return Ok(new RecomendacaoResponseDto
            {
                AlunoId = alunoId,
                CursosRecomendados = recomendacoes,
                DataRecomendacao = DateTime.UtcNow
            });
        }
    }
}
