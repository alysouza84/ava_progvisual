using System.Data.Common;
using System.Reflection;

namespace API. Models;

public class AppDataContext : DbContext
{
    public DbSet<Pessoa> Pessoas { get; set;}

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Alyssondb");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pessoa>().HasData(
            new Pessoa { Id = 1, Nome = "João", Altura = 1.80, Peso = 90.0, Imc = 24.69, Classificacao = "Normal" },
            new Pessoa { Id = 2, Nome = "Carlos", Altura = 1.80, Peso = 110.0, Imc = 33.95, Classificacao = "Obesidade I" }
        );
    }
}