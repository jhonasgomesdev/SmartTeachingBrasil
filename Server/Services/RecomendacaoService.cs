using Server.DTOs;
using Server.Models;

namespace Server.Services
{
    public class RecomendacaoService : IRecomendacaoService
    {
        public async Task<List<CursoRecomendadoDto>> GerarRecomendacoesAsync(Aluno aluno)
        {
            var areasDominio = aluno.HistoricosEscolares
                .SelectMany(h => h.ItensHistorico)
                .Where(i => i.Nota >= 7)
                .Select(i => i.Disciplina.AreaConhecimento)
                .Distinct()
                .ToList();

            return areasDominio.Select(area => new CursoRecomendadoDto
            {
                Nome = ObterCursoPorArea(area),
                Area = area,
                Score = 0.8,
                Justificativa = $"Bom desempenho em {area}"
            }).ToList();
        }

        private string ObterCursoPorArea(string area)
            => area switch
            {
                "Exatas" => "Engenharia da Computação",
                "Humanas" => "Direito",
                "Biológicas" => "Medicina",
                _ => "Administração"
            };
    }
}
