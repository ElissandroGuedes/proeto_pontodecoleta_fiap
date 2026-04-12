using Microsoft.EntityFrameworkCore;
using PontosDeColeta.Model;

namespace PontosDeColeta.Data.Contexts
{
    public class DatabaseContext : DbContext
    {

        public DbSet<PontoColeta> PontosDeColeta { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DatabaseContext(DbContextOptions options) : base(options)
        {
        }

        protected DatabaseContext()
        {
        }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PontoColeta>(
                entity =>
                {
                entity.ToTable("PONTO_COLETA", "SYS");
                entity.Property(e => e.Id).HasColumnName("ID");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).HasColumnName("NOME").IsRequired().HasMaxLength(120);
                entity.Property(e => e.Endereco).HasColumnName("ENDERECO").IsRequired().HasMaxLength(255);
                entity.Property(e => e.Cidade).HasColumnName("CIDADE").IsRequired().HasMaxLength(255);
                entity.Property(e => e.Bairro).HasColumnName("BAIRRO").IsRequired().HasMaxLength(255);
                entity.Property(e => e.Estado).HasColumnName("ESTADO").IsRequired().HasMaxLength(255);
                entity.Property(e => e.Latitude).HasColumnName("LATITUDE").IsRequired();
                entity.Property(e => e.Longitude).HasColumnName("LONGITUDE").IsRequired();
                entity.Property(e => e.HorarioDeFuncionamento).HasColumnName("HORARIO_FUNCIONAMENTO").IsRequired().HasMaxLength(100);
                entity.Property(e => e.Ativo).HasColumnName("ATIVO").HasColumnType("NUMBER(1)").IsRequired();

                }
                );

            modelBuilder.Entity<Usuario>(
                entity =>
                {
                    entity.ToTable("USUARIO", "SYS");
                    entity.Property(e => e.Id).HasColumnName("ID");
                    entity.HasKey(e => e.Id);
                    entity.Property(e => e.Nome).HasColumnName("NOME").IsRequired().HasMaxLength(120);
                    entity.Property(e => e.Email).HasColumnName("EMAIL").IsRequired().HasMaxLength(255);
                    entity.Property(e => e.SenhaHash).HasColumnName("SENHA_HASH").IsRequired().HasMaxLength(255);
                    entity.Property(e => e.Role).HasColumnName("ROLE").IsRequired().HasMaxLength(50);
                }
                );
        }
    }
}
