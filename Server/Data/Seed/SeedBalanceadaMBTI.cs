using Microsoft.EntityFrameworkCore;
using Server.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Server.Data.Seed
{
    public static class SeedBalanceadaMBTI
    {
        public static async Task ApplyAsync(AppDbContext context)
        {
            Console.WriteLine("🧩 Aplicando balanceamento MBTI por área vocacional...");

            var alunos = await context.Alunos
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(i => i.Pergunta)
                .Include(a => a.Questionarios)
                    .ThenInclude(q => q.ItemQuestionarios)
                        .ThenInclude(i => i.Opcao)
                .ToListAsync();

            if (!alunos.Any())
            {
                Console.WriteLine("⚠️ Nenhum aluno encontrado. Rode a SeedData primeiro.");
                return;
            }

            var random = new Random();
            var areasVocacionais = new[] { "Exatas", "Humanas", "Biológicas", "Negócios" };
            int alunosPorArea = alunos.Count / areasVocacionais.Length;
            int areaIndex = 0;
            int contador = 0;

            foreach (var aluno in alunos)
            {
                if (contador >= alunosPorArea && areaIndex < areasVocacionais.Length - 1)
                {
                    areaIndex++;
                    contador = 0;
                }
                string areaPreferida = areasVocacionais[areaIndex];
                contador++;

                var qMbti = aluno.Questionarios.FirstOrDefault(q => q.Tipo == "MBTI");
                if (qMbti == null) continue;

                foreach (var item in qMbti.ItemQuestionarios)
                {
                    var tipo = item.Pergunta.Tipo;
                    var opcoes = item.Pergunta.Opcoes.ToList();
                    int valor;

                    switch (areaPreferida)
                    {
                        case "Exatas":
                            valor = tipo switch
                            {
                                "T/F" => random.Next(4, 6), // T alto
                                "J/P" => random.Next(4, 6), // J alto
                                "E/I" => random.Next(2, 4), // leve I
                                "S/N" => random.Next(2, 5),
                                _ => random.Next(1, 6)
                            };
                            break;

                        case "Humanas":
                            valor = tipo switch
                            {
                                "T/F" => random.Next(1, 3), // F alto
                                "J/P" => random.Next(1, 3), // P alto
                                "E/I" => random.Next(4, 6), // E alto
                                _ => random.Next(1, 6)
                            };
                            break;

                        case "Biológicas":
                            valor = tipo switch
                            {
                                "S/N" => random.Next(3, 6), // S e N equilibrados
                                "T/F" => random.Next(3, 5), // leve F
                                "E/I" => random.Next(2, 5),
                                _ => random.Next(2, 5)
                            };
                            break;

                        case "Negócios":
                            valor = tipo switch
                            {
                                "T/F" => random.Next(4, 6), // T alto
                                "E/I" => random.Next(4, 6), // E alto
                                "J/P" => random.Next(3, 5), // J médio
                                _ => random.Next(2, 5)
                            };
                            break;

                        default:
                            valor = random.Next(1, 6);
                            break;
                    }

                    var opcao = opcoes.FirstOrDefault(o => o.Valor == valor) ?? opcoes[random.Next(opcoes.Count)];

                    item.Opcao = opcao;
                    item.RespostaValor = opcao.Valor;
                    item.RespostaTexto = opcao.Descricao;
                }
            }

            await context.SaveChangesAsync();

            Console.WriteLine("✅ MBTI balanceado de acordo com o perfil vocacional!");
        }
    }
}