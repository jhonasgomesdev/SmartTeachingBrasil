// Data/SeedData.cs
using Microsoft.EntityFrameworkCore;
using Server.Data;
using Server.Models;

namespace Server.Data.Seed;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        // Garantir que o banco está criado
        context.Database.EnsureCreated();

        // Verificar se já existem dados
        if (context.Alunos.Any() || context.Disciplinas.Any() || context.Perguntas.Any())
        {
            return; // DB já foi seedado
        }

        // 1. Seed Disciplinas (com datas UTC)
        var disciplinas = new[]
        {
            new Disciplina { Id = 1, Nome = "Matemática", AreaConhecimento = "Exatas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 2, Nome = "Português", AreaConhecimento = "Humanas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 3, Nome = "História", AreaConhecimento = "Humanas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 4, Nome = "Geografia", AreaConhecimento = "Humanas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 5, Nome = "Física", AreaConhecimento = "Exatas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 6, Nome = "Química", AreaConhecimento = "Exatas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 7, Nome = "Biologia", AreaConhecimento = "Biológicas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 8, Nome = "Inglês", AreaConhecimento = "Humanas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 9, Nome = "Artes", AreaConhecimento = "Humanas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) },
            new Disciplina { Id = 10, Nome = "Educação Física", AreaConhecimento = "Biológicas", Ano = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc) }
        };
        context.Disciplinas.AddRange(disciplinas);
        context.SaveChanges();

        // 2. Seed Perguntas
        var perguntas = new[]
        {
            new Pergunta { Id = 1, Tipo = "MBTI", Titulo = "Em uma festa, você geralmente:", Descricao = "Comportamento em eventos sociais" },
            new Pergunta { Id = 2, Tipo = "MBTI", Titulo = "Ao aprender algo novo, você:", Descricao = "Estilo de aprendizagem" },
            new Pergunta { Id = 3, Tipo = "MBTI", Titulo = "Na tomada de decisões, você:", Descricao = "Processo decisório" },
            new Pergunta { Id = 4, Tipo = "VOCACIONAL", Titulo = "Você se interessa mais por:", Descricao = "Áreas de interesse profissional" },
            new Pergunta { Id = 5, Tipo = "VOCACIONAL", Titulo = "No seu tempo livre, você prefere:", Descricao = "Atividades de lazer" },
            new Pergunta { Id = 6, Tipo = "VOCACIONAL", Titulo = "Seu ambiente de trabalho ideal:", Descricao = "Preferência de ambiente profissional" }
        };
        context.Perguntas.AddRange(perguntas);
        context.SaveChanges();

        // 3. Seed Opções
        var opcoes = new[]
        {
            // MBTI - Pergunta 1
            new Opcao { Id = 1, PerguntaId = 1, Descricao = "Interage com muitas pessoas", Valor = 1 },
            new Opcao { Id = 2, PerguntaId = 1, Descricao = "Fica em um pequeno grupo", Valor = 2 },
            new Opcao { Id = 3, PerguntaId = 1, Descricao = "Prefere observar", Valor = 3 },
            
            // MBTI - Pergunta 2
            new Opcao { Id = 4, PerguntaId = 2, Descricao = "Prefere teoria e conceitos", Valor = 1 },
            new Opcao { Id = 5, PerguntaId = 2, Descricao = "Gosta de prática e experiência", Valor = 2 },
            new Opcao { Id = 6, PerguntaId = 2, Descricao = "Aprende observando", Valor = 3 },
            
            // MBTI - Pergunta 3
            new Opcao { Id = 7, PerguntaId = 3, Descricao = "Segue a lógica e fatos", Valor = 1 },
            new Opcao { Id = 8, PerguntaId = 3, Descricao = "Considera valores pessoais", Valor = 2 },
            new Opcao { Id = 9, PerguntaId = 3, Descricao = "Analisa todas as opções", Valor = 3 },
            
            // VOCACIONAL - Pergunta 4
            new Opcao { Id = 10, PerguntaId = 4, Descricao = "Números e cálculos", Valor = 1 },
            new Opcao { Id = 11, PerguntaId = 4, Descricao = "Pessoas e relacionamentos", Valor = 2 },
            new Opcao { Id = 12, PerguntaId = 4, Descricao = "Ciências e pesquisa", Valor = 3 },
            new Opcao { Id = 13, PerguntaId = 4, Descricao = "Artes e criatividade", Valor = 4 },
            
            // VOCACIONAL - Pergunta 5
            new Opcao { Id = 14, PerguntaId = 5, Descricao = "Ler e estudar", Valor = 1 },
            new Opcao { Id = 15, PerguntaId = 5, Descricao = "Esportes e atividades físicas", Valor = 2 },
            new Opcao { Id = 16, PerguntaId = 5, Descricao = "Artes e música", Valor = 3 },
            new Opcao { Id = 17, PerguntaId = 5, Descricao = "Socializar com amigos", Valor = 4 },
            
            // VOCACIONAL - Pergunta 6
            new Opcao { Id = 18, PerguntaId = 6, Descricao = "Escritório organizado", Valor = 1 },
            new Opcao { Id = 19, PerguntaId = 6, Descricao = "Ao ar livre", Valor = 2 },
            new Opcao { Id = 20, PerguntaId = 6, Descricao = "Laboratório", Valor = 3 },
            new Opcao { Id = 21, PerguntaId = 6, Descricao = "Ambiente criativo", Valor = 4 }
        };
        context.Opcoes.AddRange(opcoes);
        context.SaveChanges();

        // 4. Seed Alunos (com datas UTC)
        var alunos = new[]
        {
            new Aluno
            {
                Id = 1,
                Nome = "João Silva",
                Email = "joao.silva@email.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                DataNascimento = new DateTime(2005, 3, 15, 0, 0, 0, DateTimeKind.Utc),
                Cidade = "São Paulo",
                DataCadastro = DateTime.UtcNow
            },
            new Aluno
            {
                Id = 2,
                Nome = "Maria Santos",
                Email = "maria.santos@email.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                DataNascimento = new DateTime(2006, 7, 22, 0, 0, 0, DateTimeKind.Utc),
                Cidade = "Rio de Janeiro",
                DataCadastro = DateTime.UtcNow
            },
            new Aluno
            {
                Id = 3,
                Nome = "Pedro Oliveira",
                Email = "pedro.oliveira@email.com",
                Senha = BCrypt.Net.BCrypt.HashPassword("123456"),
                DataNascimento = new DateTime(2005, 11, 8, 0, 0, 0, DateTimeKind.Utc),
                Cidade = "Belo Horizonte",
                DataCadastro = DateTime.UtcNow
            }
        };
        context.Alunos.AddRange(alunos);
        context.SaveChanges();

        // 5. Seed Históricos Escolares (com datas UTC)
        var historicos = new[]
        {
            new HistoricoEscolar
            {
                Id = 1,
                AlunoId = 1,
                Ano = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Serie = "3º Ano Ensino Médio"
            },
            new HistoricoEscolar
            {
                Id = 2,
                AlunoId = 2,
                Ano = new DateTime(2023, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Serie = "3º Ano Ensino Médio"
            }
        };
        context.HistoricosEscolares.AddRange(historicos);
        context.SaveChanges();

        // 6. Seed Itens Histórico
        var itensHistorico = new[]
        {
            new ItemHistorico { HistoricoEscolarId = 1, DisciplinaId = 1, Nota = 8.5m, Frequencia = 95m, Situacao = "Aprovado", Sequencial = 1 },
            new ItemHistorico { HistoricoEscolarId = 1, DisciplinaId = 2, Nota = 9.0m, Frequencia = 98m, Situacao = "Aprovado", Sequencial = 2 },
            new ItemHistorico { HistoricoEscolarId = 1, DisciplinaId = 5, Nota = 8.0m, Frequencia = 92m, Situacao = "Aprovado", Sequencial = 3 },
            new ItemHistorico { HistoricoEscolarId = 1, DisciplinaId = 6, Nota = 8.8m, Frequencia = 96m, Situacao = "Aprovado", Sequencial = 4 },
            new ItemHistorico { HistoricoEscolarId = 2, DisciplinaId = 2, Nota = 9.5m, Frequencia = 99m, Situacao = "Aprovado", Sequencial = 1 },
            new ItemHistorico { HistoricoEscolarId = 2, DisciplinaId = 3, Nota = 9.2m, Frequencia = 97m, Situacao = "Aprovado", Sequencial = 2 },
            new ItemHistorico { HistoricoEscolarId = 2, DisciplinaId = 4, Nota = 9.8m, Frequencia = 100m, Situacao = "Aprovado", Sequencial = 3 },
            new ItemHistorico { HistoricoEscolarId = 2, DisciplinaId = 9, Nota = 9.0m, Frequencia = 95m, Situacao = "Aprovado", Sequencial = 4 }
        };
        context.ItensHistorico.AddRange(itensHistorico);
        context.SaveChanges();

        // 7. Seed Questionários
        var questionarios = new[]
        {
            new Questionario
            {
                Id = 1,
                AlunoId = 1,
                Nome = "Teste MBTI - João",
                Tipo = "MBTI",
                Descricao = "Questionário de personalidade MBTI"
            },
            new Questionario
            {
                Id = 2,
                AlunoId = 1,
                Nome = "Teste Vocacional - João",
                Tipo = "VOCACIONAL",
                Descricao = "Questionário vocacional"
            }
        };
        context.Questionarios.AddRange(questionarios);
        context.SaveChanges();

        // 8. Seed Itens Questionário (com datas UTC)
        var itensQuestionario = new[]
        {
            new ItemQuestionario { QuestionarioId = 1, PerguntaId = 1, OpcaoId = 2, RespostaValor = 2, DataResposta = DateTime.UtcNow, Sequencial = 1 },
            new ItemQuestionario { QuestionarioId = 1, PerguntaId = 2, OpcaoId = 5, RespostaValor = 2, DataResposta = DateTime.UtcNow, Sequencial = 2 },
            new ItemQuestionario { QuestionarioId = 1, PerguntaId = 3, OpcaoId = 7, RespostaValor = 1, DataResposta = DateTime.UtcNow, Sequencial = 3 },
            new ItemQuestionario { QuestionarioId = 2, PerguntaId = 4, OpcaoId = 10, RespostaValor = 1, DataResposta = DateTime.UtcNow, Sequencial = 1 },
            new ItemQuestionario { QuestionarioId = 2, PerguntaId = 5, OpcaoId = 14, RespostaValor = 1, DataResposta = DateTime.UtcNow, Sequencial = 2 },
            new ItemQuestionario { QuestionarioId = 2, PerguntaId = 6, OpcaoId = 18, RespostaValor = 1, DataResposta = DateTime.UtcNow, Sequencial = 3 }
        };
        context.ItensQuestionario.AddRange(itensQuestionario);
        context.SaveChanges();

        Console.WriteLine("✅ Seed data criado com sucesso!");
        Console.WriteLine($"📚 Disciplinas: {context.Disciplinas.Count()}");
        Console.WriteLine($"❓ Perguntas: {context.Perguntas.Count()}");
        Console.WriteLine($"👨‍🎓 Alunos: {context.Alunos.Count()}");
        Console.WriteLine($"📊 Históricos: {context.HistoricosEscolares.Count()}");
        Console.WriteLine($"📝 Questionários: {context.Questionarios.Count()}");
    }
}