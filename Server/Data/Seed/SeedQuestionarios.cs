using CsvHelper;
using Microsoft.EntityFrameworkCore;
using Server.Models;
using System.Globalization;

namespace Server.Data.Seed
{
    public static class SeedQuestionarios
    {
        public static async Task SeedAsync(AppDbContext context)
        {
            Console.WriteLine("🚀 Iniciando seed dos questionários base (MBTI e Vocacional)...");

            // Evita duplicação total
            if (await context.Perguntas.AnyAsync())
            {
                Console.WriteLine("⚠️ Perguntas já existentes. SeedQuestionarios ignorado.");
                return;
            }

            // Caminhos dos CSVs (ajuste se necessário)
            string basePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Utils");
            string mbtiPath = Path.Combine(basePath, "questionario_mbti.csv");
            string vocPath = Path.Combine(basePath, "questionario_vocacional.csv");

            if (!File.Exists(mbtiPath) || !File.Exists(vocPath))
            {
                Console.WriteLine("❌ Arquivos CSV não encontrados em /Data/Utils");
                return;
            }

            // ============================================================
            // 🧩 QUESTIONÁRIO BASE MBTI
            // ============================================================
            var qMbti = new Questionario
            {
                Nome = "Questionário Base MBTI",
                Tipo = "MBTI",
                Descricao = "Avaliação de personalidade baseada no modelo Myers-Briggs (MBTI).",
                ItemQuestionarios = new List<ItemQuestionario>()
            };

            var perguntasMbti = new List<Pergunta>();

            using (var reader = new StreamReader(mbtiPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var rec in records)
                {
                    string titulo = rec.Pergunta;
                    string dimensao = rec.Dimensao;

                    var pergunta = new Pergunta
                    {
                        Tipo = dimensao,
                        Titulo = titulo,
                        Descricao = $"Questão relacionada à dimensão {dimensao} do MBTI.",
                        Opcoes = GerarOpcoesLikert()
                    };

                    var item = new ItemQuestionario
                    {
                        Pergunta = pergunta
                    };

                    qMbti.ItemQuestionarios.Add(item);
                    perguntasMbti.Add(pergunta);
                }
            }

            await context.Perguntas.AddRangeAsync(perguntasMbti);
            await context.Questionarios.AddAsync(qMbti);
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ {perguntasMbti.Count} perguntas MBTI criadas com sucesso!");

            // ============================================================
            // 🧭 QUESTIONÁRIO BASE VOCACIONAL (RIASEC)
            // ============================================================
            var qVoc = new Questionario
            {
                Nome = "Questionário Base Vocacional",
                Tipo = "VOCACIONAL",
                Descricao = "Inventário de interesses profissionais baseado no modelo RIASEC (Holland).",
                ItemQuestionarios = new List<ItemQuestionario>()
            };

            var perguntasVoc = new List<Pergunta>();

            using (var reader = new StreamReader(vocPath))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                var records = csv.GetRecords<dynamic>().ToList();
                foreach (var rec in records)
                {
                    string titulo = rec.Pergunta;
                    string area = rec.Area;

                    var pergunta = new Pergunta
                    {
                        Tipo = area,
                        Titulo = titulo,
                        Descricao = $"Questão relacionada à área {area} do modelo RIASEC.",
                        Opcoes = GerarOpcoesLikert()
                    };

                    var item = new ItemQuestionario
                    {
                        Pergunta = pergunta
                    };

                    qVoc.ItemQuestionarios.Add(item);
                    perguntasVoc.Add(pergunta);
                }
            }

            await context.Perguntas.AddRangeAsync(perguntasVoc);
            await context.Questionarios.AddAsync(qVoc);
            await context.SaveChangesAsync();

            Console.WriteLine($"✅ {perguntasVoc.Count} perguntas Vocacionais criadas com sucesso!");
            Console.WriteLine("🎯 SeedQuestionarios concluído com êxito!");
        }

        // ============================================================
        // 🔹 Gera opções de resposta padrão (escala Likert 1–5)
        // ============================================================
        private static List<Opcao> GerarOpcoesLikert()
        {
            return new List<Opcao>
            {
                new() { Descricao = "Discordo totalmente", Valor = 1 },
                new() { Descricao = "Discordo parcialmente", Valor = 2 },
                new() { Descricao = "Neutro", Valor = 3 },
                new() { Descricao = "Concordo parcialmente", Valor = 4 },
                new() { Descricao = "Concordo totalmente", Valor = 5 },
            };
        }
    }
}
