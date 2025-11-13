using Microsoft.EntityFrameworkCore;
using Server.Models;

namespace Server.Data
{
    public class OlapDbContext : DbContext, IOlapDbContext
    {
        public OlapDbContext(DbContextOptions<OlapDbContext> options) : base(options) { }

        public DbSet<FatoPerfil> FatoPerfis { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<FatoPerfil>(entity =>
            {
                entity.ToTable("fato_perfil");
                entity.HasKey(e => e.AlunoId);

                entity.Property(e => e.AlunoId).HasColumnName("aluno_id");
                entity.Property(e => e.EI).HasColumnName("E/I");
                entity.Property(e => e.SN).HasColumnName("S/N");
                entity.Property(e => e.TF).HasColumnName("T/F");
                entity.Property(e => e.JP).HasColumnName("J/P");
                entity.Property(e => e.PerfilMbti).HasColumnName("perfil_mbti");
                entity.Property(e => e.PerfilVocacional).HasColumnName("perfil_vocacional");
                entity.Property(e => e.AreaVocacionalPredominante).HasColumnName("area_vocacional_predominante");
            });
        }
    }
}
