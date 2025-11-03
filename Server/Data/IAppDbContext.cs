using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Server.Models;

namespace Server.Data
{
    public interface IAppDbContext
    {
        // DbSets
        DbSet<Aluno> Alunos { get; set; }
        DbSet<Questionario> Questionarios { get; set; }
        DbSet<ItemQuestionario> ItensQuestionario { get; set; }
        DbSet<Pergunta> Perguntas { get; set; }
        DbSet<Opcao> Opcoes { get; set; }
        DbSet<HistoricoEscolar> HistoricosEscolares { get; set; }
        DbSet<ItemHistorico> ItensHistorico { get; set; }
        DbSet<Disciplina> Disciplinas { get; set; }

        // Métodos do DbContext
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        DbSet<T> Set<T>() where T : class;
        DatabaseFacade Database { get; }
    }
}
