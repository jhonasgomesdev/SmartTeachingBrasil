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

            // ✅ 1️⃣ Calcular métricas básicas do aluno
            var todasDisciplinas = aluno.HistoricosEscolares
                .SelectMany(h => h.ItensHistorico)
                .ToList();

            if (!todasDisciplinas.Any())
                return BadRequest("O aluno não possui histórico escolar suficiente para análise preditiva.");

            double mediaNota = (double)todasDisciplinas.Average(i => i.Nota);
            int qtdDisciplinas = todasDisciplinas.Count();

            // ✅ 2️⃣ Chamar predição no serviço FastAPI
            var (label, probability) = await _predService.PredictAsync(mediaNota, qtdDisciplinas);

            // ✅ 3️⃣ Log (opcional) — importante pra validar integração
            Console.WriteLine($"Predição IA -> Label: {label}, Probabilidade: {probability:P2}");

            // ✅ 4️⃣ Usar resultado da IA na recomendação
            // Você pode, por exemplo, ajustar o peso das recomendações
            var recomendacoes = await _recomendacaoService.GerarRecomendacoesAsync(aluno);

            // Exemplo: ponderar pelo resultado do modelo (ajuste adaptável)
            foreach (var curso in recomendacoes)
            {
                // se o label for "Exatas", e o curso pertencer à área Exatas,
                // aumentamos a pontuação base (simples, mas eficaz)
                if (label == 0 && curso.Area == "Exatas")
                    curso.Score *= (1 + probability); // reforça recomendação
                else if (label == 1 && curso.Area == "Humanas")
                    curso.Score *= (1 + probability);
                else
                    curso.Score *= (1 - probability / 2); // penaliza um pouco
            }

            // ✅ 5️⃣ Retornar resposta com IA integrada
            return Ok(new RecomendacaoResponseDto
            {
                AlunoId = alunoId,
                CursosRecomendados = recomendacoes
                    .OrderByDescending(c => c.Score)
                    .ToList(),
                DataRecomendacao = DateTime.UtcNow
            });
        }
    }
}
