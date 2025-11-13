using Server.DTOs;
using Server.Models;

namespace Server.Services
{
    public class RecomendacaoService : IRecomendacaoService
    {
        public Task<List<CursoRecomendadoDto>> GerarRecomendacoesAsync(Aluno aluno)
        {
            var areasDominio = aluno.HistoricosEscolares
                .SelectMany(h => h.ItensHistorico)
                .Where(i => i.Nota >= 7)
                .Select(i => i.Disciplina.AreaConhecimento)
                .Distinct()
                .ToList();

            var recomendacoes = areasDominio.Select(area => new CursoRecomendadoDto
            {
                Nome = ObterCursoPorArea(area),
                Area = area,
                Score = Math.Round(new Random().NextDouble(), 2), // Gera score aleatório apenas se modelo não usado
                Justificativa = $"Bom desempenho em {area}"
            }).ToList();

            return Task.FromResult(recomendacoes);
        }

        private string ObterCursoPorArea(string area) => area switch
        {
            "Exatas" => "Engenharia da Computação",
            "Humanas" => "Direito",
            "Biológicas" => "Medicina",
            _ => "Administração"
        };
    }
}
