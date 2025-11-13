using Server.Models;
using System;
using System.Linq;

namespace Server.Utils
{
    public static class AlunoMetricsHelper
    {
        public static (double MediaExatas, double MediaHumanas, double MediaBiologicas) CalcularMediasPorArea(Aluno aluno)
        {
            var itens = aluno.HistoricosEscolares
                .SelectMany(h => h.ItensHistorico)
                .Where(i => i.Disciplina != null && i.Nota > 0)
                .ToList();

            if (!itens.Any())
                return (0, 0, 0);

            double mediaExatas = itens
                .Where(i => i.Disciplina.AreaConhecimento.Equals("Exatas", StringComparison.OrdinalIgnoreCase))
                .Select(i => (double)i.Nota)
                .DefaultIfEmpty(0)
                .Average();

            double mediaHumanas = itens
                .Where(i => i.Disciplina.AreaConhecimento.Equals("Humanas", StringComparison.OrdinalIgnoreCase))
                .Select(i => (double)i.Nota)
                .DefaultIfEmpty(0)
                .Average();

            double mediaBiologicas = itens
                .Where(i => i.Disciplina.AreaConhecimento.Equals("Biológicas", StringComparison.OrdinalIgnoreCase))
                .Select(i => (double)i.Nota)
                .DefaultIfEmpty(0)
                .Average();

            return (mediaExatas, mediaHumanas, mediaBiologicas);
        }

        public static (double PerfilMBTI, double PerfilVocacional) CalcularPerfis(Aluno aluno)
        {
            var itens = aluno.Questionarios
                .SelectMany(q => q.ItemQuestionarios)
                .Where(iq => iq.RespostaValor.HasValue)
                .ToList();

            if (!itens.Any())
                return (0, 0);

            double perfilMbti = itens
                .Where(iq => iq.Questionario?.Tipo == "MBTI")
                .Select(iq => (double)iq.RespostaValor.Value)
                .DefaultIfEmpty(0)
                .Average();

            double perfilVocacional = itens
                .Where(iq => iq.Questionario?.Tipo == "VOCACIONAL")
                .Select(iq => (double)iq.RespostaValor.Value)
                .DefaultIfEmpty(0)
                .Average();

            return (perfilMbti, perfilVocacional);
        }
    }
}
