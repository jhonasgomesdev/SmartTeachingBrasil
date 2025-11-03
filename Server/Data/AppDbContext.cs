using Microsoft.EntityFrameworkCore;
using Server.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Server.Data
{
    // Data/AppDbContext.cs
    public class AppDbContext : DbContext, IAppDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Questionario> Questionarios { get; set; }
        public DbSet<ItemQuestionario> ItensQuestionario { get; set; }
        public DbSet<Pergunta> Perguntas { get; set; }
        public DbSet<Opcao> Opcoes { get; set; }
        public DbSet<HistoricoEscolar> HistoricosEscolares { get; set; }
        public DbSet<ItemHistorico> ItensHistorico { get; set; }
        public DbSet<Disciplina> Disciplinas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Aluno -> Questionario (1:N)
            modelBuilder.Entity<Questionario>()
                .HasOne(q => q.Aluno)
                .WithMany(a => a.Questionarios)
                .HasForeignKey(q => q.AlunoId);

            // Questionario -> ItemQuestionario (1:N)
            modelBuilder.Entity<ItemQuestionario>()
                .HasOne(iq => iq.Questionario)
                .WithMany(q => q.ItemQuestionarios)
                .HasForeignKey(iq => iq.QuestionarioId);

            // ItemQuestionario -> Pergunta (N:1)
            modelBuilder.Entity<ItemQuestionario>()
                .HasOne(iq => iq.Pergunta)
                .WithMany(p => p.ItensQuestionario)
                .HasForeignKey(iq => iq.PerguntaId);

            // ItemQuestionario -> Opcao (N:1) - Opcional
            modelBuilder.Entity<ItemQuestionario>()
                .HasOne(iq => iq.Opcao)
                .WithMany(o => o.ItensQuestionario)
                .HasForeignKey(iq => iq.OpcaoId)
                .IsRequired(false);

            // Pergunta -> Opcao (1:N)
            modelBuilder.Entity<Opcao>()
                .HasOne(o => o.Pergunta)
                .WithMany(p => p.Opcoes)
                .HasForeignKey(o => o.PerguntaId);

            // Aluno -> HistoricoEscolar (1:N)
            modelBuilder.Entity<HistoricoEscolar>()
                .HasOne(h => h.Aluno)
                .WithMany(a => a.HistoricosEscolares)
                .HasForeignKey(h => h.AlunoId);

            // HistoricoEscolar -> ItemHistorico (1:N)
            modelBuilder.Entity<ItemHistorico>()
                .HasOne(ih => ih.HistoricoEscolar)
                .WithMany(h => h.ItensHistorico)
                .HasForeignKey(ih => ih.HistoricoEscolarId);

            // ItemHistorico -> Disciplina (N:1)
            modelBuilder.Entity<ItemHistorico>()
                .HasOne(ih => ih.Disciplina)
                .WithMany(d => d.ItensHistorico)
                .HasForeignKey(ih => ih.DisciplinaId);
        }
    }
}
