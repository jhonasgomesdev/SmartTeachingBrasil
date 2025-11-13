using Microsoft.EntityFrameworkCore;
using Server.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Server.Data.Seed
{
    public static class SeedData
    {
        public static async Task Initialize(AppDbContext context)
        {
            if (await context.Alunos.AnyAsync())
            {
                Console.WriteLine("⚠️ SeedData ignorado — já existem alunos no banco.");
                return;
            }

            var random = new Random();

            // ==========================================================
            // 1️⃣ DISCIPLINAS
            // ==========================================================
            var disciplinas = new[]
            {
                new Disciplina { Nome = "Matemática", AreaConhecimento = "Exatas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Física", AreaConhecimento = "Exatas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Química", AreaConhecimento = "Exatas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Biologia", AreaConhecimento = "Biológicas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Português", AreaConhecimento = "Humanas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "História", AreaConhecimento = "Humanas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Geografia", AreaConhecimento = "Humanas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Inglês", AreaConhecimento = "Humanas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Artes", AreaConhecimento = "Humanas", Ano = DateTime.UtcNow },
                new Disciplina { Nome = "Educação Física", AreaConhecimento = "Biológicas", Ano = DateTime.UtcNow }
            };

            context.Disciplinas.AddRange(disciplinas);
            await context.SaveChangesAsync();

            // ==========================================================
            // 2️⃣ ALUNOS (50 simulados)
            // ==========================================================
            string[] primeirosNomes = { "João", "Maria", "Pedro", "Ana", "Lucas", "Juliana", "Rafael", "Camila", "Fernando", "Bianca", "Thiago", "Larissa", "Diego", "Bruna", "Felipe", "Isabela", "Vinícius", "Gabriela", "Henrique", "Letícia" };
            string[] sobrenomes = { "Silva", "Santos", "Oliveira", "Costa", "Pereira", "Almeida", "Souza", "Rocha", "Lima", "Mendes", "Gomes", "Barbosa", "Ribeiro", "Martins", "Araújo", "Teixeira" };
            string[] cidades = { "São Paulo", "Rio de Janeiro", "Curitiba", "Belo Horizonte", "Recife", "Fortaleza", "Salvador", "Manaus", "Porto Alegre" };

            var alunos = Enumerable.Range(1, 50).Select(i =>
            {
                var nome = $"{primeirosNomes[random.Next(primeirosNomes.Length)]} {sobrenomes[random.Next(sobrenomes.Length)]}";
                return new Aluno
                {
                    Nome = nome,
                    Email = $"{nome.ToLower().Replace(" ", ".")}@email.com",
                    Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                    DataNascimento = new DateTime(2005 + random.Next(0, 2), random.Next(1, 12), random.Next(1, 28), 0, 0, 0, DateTimeKind.Utc),
                    Cidade = cidades[random.Next(cidades.Length)],
                    DataCadastro = DateTime.UtcNow
                };
            }).ToList();

            context.Alunos.AddRange(alunos);
            await context.SaveChangesAsync();

            // ==========================================================
            // 3️⃣ HISTÓRICOS ESCOLARES E ITENS — correlacionados
            // ==========================================================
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

                var historico = new HistoricoEscolar
                {
                    Aluno = aluno,
                    Ano = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Serie = "3º Ano Ensino Médio"
                };
                context.HistoricosEscolares.Add(historico);
                await context.SaveChangesAsync();

                var disciplinasAluno = disciplinas.OrderBy(_ => random.Next()).Take(random.Next(6, 9)).ToList();
                int seq = 1;

                foreach (var disc in disciplinasAluno)
                {
                    bool isAreaForte = disc.AreaConhecimento == areaPreferida;

                    double baseNota;
                    if (areaPreferida == "Negócios")
                        baseNota = 6.8 + random.NextDouble() * 2.0; // médio-alto e versátil
                    else
                        baseNota = isAreaForte ? 7.5 + random.NextDouble() * 2.0 : 5.5 + random.NextDouble() * 2.0;

                    context.ItensHistorico.Add(new ItemHistorico
                    {
                        HistoricoEscolar = historico,
                        Disciplina = disc,
                        Nota = Math.Round((decimal)baseNota, 1),
                        Frequencia = Math.Round((decimal)(80 + random.NextDouble() * 20), 1),
                        Situacao = "Aprovado",
                        Sequencial = seq++
                    });
                }

                await context.SaveChangesAsync();
            }

            // ==========================================================
            // 4️⃣ QUESTIONÁRIOS BALANCEADOS (MBTI + VOCACIONAL)
            // ==========================================================
            var perguntasMbti = await context.Perguntas
                .Include(p => p.Opcoes)
                .Where(p => p.Tipo == "E/I" || p.Tipo == "S/N" || p.Tipo == "T/F" || p.Tipo == "J/P")
                .ToListAsync();

            var perguntasVoc = await context.Perguntas
                .Include(p => p.Opcoes)
                .Where(p => p.Tipo == "Exatas" || p.Tipo == "Humanas" || p.Tipo == "Biológicas" || p.Tipo == "Negócios")
                .ToListAsync();

            contador = 0;
            areaIndex = 0;

            foreach (var aluno in alunos)
            {
                if (contador >= alunosPorArea && areaIndex < areasVocacionais.Length - 1)
                {
                    areaIndex++;
                    contador = 0;
                }
                string areaPreferida = areasVocacionais[areaIndex];
                contador++;

                var qMbti = new Questionario
                {
                    Aluno = aluno,
                    Nome = $"Teste MBTI - {aluno.Nome}",
                    Tipo = "MBTI",
                    Descricao = "Avaliação de personalidade baseada no MBTI."
                };

                var qVoc = new Questionario
                {
                    Aluno = aluno,
                    Nome = $"Teste Vocacional - {aluno.Nome}",
                    Tipo = "VOCACIONAL",
                    Descricao = "Inventário de interesses profissionais (RIASEC)."
                };

                context.Questionarios.AddRange(qMbti, qVoc);
                await context.SaveChangesAsync();

                // MBTI
                foreach (var p in perguntasMbti.OrderBy(_ => random.Next()).Take(20))
                {
                    var opcao = p.Opcoes.OrderBy(_ => random.Next()).First();

                    context.ItensQuestionario.Add(new ItemQuestionario
                    {
                        Questionario = qMbti,
                        Pergunta = p,
                        Opcao = opcao,
                        RespostaValor = opcao.Valor,
                        RespostaTexto = opcao.Descricao,
                        DataResposta = DateTime.UtcNow.AddDays(-random.Next(0, 30)),
                        Sequencial = p.Id
                    });
                }

                // Vocacional (com viés controlado)
                foreach (var p in perguntasVoc.OrderBy(_ => random.Next()).Take(20))
                {
                    int valor;
                    if (p.Tipo == areaPreferida)
                        valor = random.Next(4, 6); // 4–5 (alta afinidade)
                    else
                        valor = random.Next(1, 4); // 1–3 (baixa afinidade)

                    var opcoes = p.Opcoes.ToList();
                    var opcao = opcoes.FirstOrDefault(o => o.Valor == valor) ?? opcoes[random.Next(opcoes.Count)];

                    context.ItensQuestionario.Add(new ItemQuestionario
                    {
                        Questionario = qVoc,
                        Pergunta = p,
                        Opcao = opcao,
                        RespostaValor = opcao.Valor,
                        RespostaTexto = opcao.Descricao,
                        DataResposta = DateTime.UtcNow.AddDays(-random.Next(0, 30)),
                        Sequencial = p.Id
                    });
                }

                await context.SaveChangesAsync();
            }

            Console.WriteLine("✅ Seed de alunos simulados com correlação real concluída!");
            Console.WriteLine($"👨‍🎓 Alunos: {await context.Alunos.CountAsync()}");
            Console.WriteLine($"📚 Históricos: {await context.HistoricosEscolares.CountAsync()}");
            Console.WriteLine($"🧠 Questionários: {await context.Questionarios.CountAsync()}");
            Console.WriteLine($"🧩 ItensQuestionário: {await context.ItensQuestionario.CountAsync()}");
        }
    }
}