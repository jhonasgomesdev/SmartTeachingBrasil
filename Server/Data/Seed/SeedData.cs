using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;

namespace Server.Data.Seed
{
    public static class SeedData
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Alunos.Any())
                return;

            var random = new Random();

            // 1️⃣ Disciplinas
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
            context.SaveChanges();

            // 2️⃣ Perguntas e Opções
            var perguntas = new List<Pergunta>
            {
                new() { Tipo = "MBTI", Titulo = "Como você se comporta em grupo?", Descricao = "Extroversão vs introversão" },
                new() { Tipo = "MBTI", Titulo = "Como você toma decisões?", Descricao = "Racional vs emocional" },
                new() { Tipo = "MBTI", Titulo = "Como você aprende melhor?", Descricao = "Intuição vs sensação" },
                new() { Tipo = "VOCACIONAL", Titulo = "Você prefere atividades:", Descricao = "Área de interesse" },
                new() { Tipo = "VOCACIONAL", Titulo = "Qual ambiente te motiva mais?", Descricao = "Estilo de trabalho" },
                new() { Tipo = "VOCACIONAL", Titulo = "O que te atrai em uma profissão?", Descricao = "Motivação profissional" }
            };
            context.Perguntas.AddRange(perguntas);
            context.SaveChanges();

            var opcoes = new List<Opcao>();
            int opcaoId = 1;
            foreach (var p in perguntas)
            {
                for (int i = 1; i <= 4; i++)
                {
                    opcoes.Add(new Opcao
                    {
                        Pergunta = p,
                        Descricao = $"Opção {i} para {p.Titulo}",
                        Valor = i
                    });
                    opcaoId++;
                }
            }
            context.Opcoes.AddRange(opcoes);
            context.SaveChanges();

            // 3️⃣ Alunos (10 gerados)
            var nomes = new[]
            {
                "João Silva", "Maria Santos", "Pedro Oliveira", "Ana Costa", "Lucas Pereira",
                "Juliana Almeida", "Rafael Souza", "Camila Rocha", "Fernando Lima", "Bianca Mendes"
            };
            var cidades = new[] { "São Paulo", "Rio de Janeiro", "Curitiba", "Belo Horizonte", "Recife", "Fortaleza" };

            var alunos = new List<Aluno>();
            for (int i = 0; i < nomes.Length; i++)
            {
                alunos.Add(new Aluno
                {
                    Nome = nomes[i],
                    Email = $"{nomes[i].ToLower().Replace(" ", ".")}@email.com",
                    Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                    DataNascimento = new DateTime(2005 + i % 2, random.Next(1, 12), random.Next(1, 28), 0, 0, 0, DateTimeKind.Utc),
                    Cidade = cidades[random.Next(cidades.Length)],
                    DataCadastro = DateTime.UtcNow
                });
            }
            context.Alunos.AddRange(alunos);
            context.SaveChanges();

            // 4️⃣ Históricos e Itens
            var historicos = new List<HistoricoEscolar>();
            foreach (var aluno in alunos)
            {
                var hist = new HistoricoEscolar
                {
                    Aluno = aluno,
                    Ano = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                    Serie = "3º Ano Ensino Médio"
                };
                historicos.Add(hist);
                context.HistoricosEscolares.Add(hist);
            }
            context.SaveChanges();

            // Itens Histórico (4–6 por aluno)
            foreach (var hist in historicos)
            {
                int qtd = random.Next(4, 7);
                var disciplinasSorteadas = disciplinas.OrderBy(_ => random.Next()).Take(qtd);
                int seq = 1;
                foreach (var d in disciplinasSorteadas)
                {
                    context.ItensHistorico.Add(new ItemHistorico
                    {
                        HistoricoEscolar = hist,
                        Disciplina = d,
                        Nota = Math.Round((decimal)(6 + random.NextDouble() * 4), 1), // 6–10
                        Frequencia = Math.Round((decimal)(85 + random.NextDouble() * 15), 1), // 85–100
                        Situacao = "Aprovado",
                        Sequencial = seq++
                    });
                }
            }
            context.SaveChanges();

            // 5️⃣ Questionários (MBTI + Vocacional)
            foreach (var aluno in alunos)
            {
                var qMbti = new Questionario
                {
                    Aluno = aluno,
                    Nome = $"Teste MBTI - {aluno.Nome}",
                    Tipo = "MBTI",
                    Descricao = "Avaliação de personalidade"
                };
                var qVoc = new Questionario
                {
                    Aluno = aluno,
                    Nome = $"Teste Vocacional - {aluno.Nome}",
                    Tipo = "VOCACIONAL",
                    Descricao = "Interesses profissionais"
                };
                context.Questionarios.AddRange(qMbti, qVoc);
                context.SaveChanges();

                // Itens MBTI
                foreach (var p in perguntas.Where(p => p.Tipo == "MBTI"))
                {
                    var opcao = opcoes.Where(o => o.PerguntaId == p.Id).OrderBy(_ => random.Next()).First();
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

                // Itens Vocacional
                foreach (var p in perguntas.Where(p => p.Tipo == "VOCACIONAL"))
                {
                    var opcao = opcoes.Where(o => o.PerguntaId == p.Id).OrderBy(_ => random.Next()).First();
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
                context.SaveChanges();
            }

            Console.WriteLine("✅ Seed completo criado com sucesso!");
            Console.WriteLine($"👨‍🎓 Alunos: {context.Alunos.Count()}");
            Console.WriteLine($"📚 Históricos: {context.HistoricosEscolares.Count()}");
            Console.WriteLine($"📊 ItensHistórico: {context.ItensHistorico.Count()}");
            Console.WriteLine($"🧠 Questionários: {context.Questionarios.Count()}");
            Console.WriteLine($"🧩 ItensQuestionário: {context.ItensQuestionario.Count()}");
        }
    }
}