using Microsoft.EntityFrameworkCore;
using projeto_geral.Models;

namespace projeto_geral.Data;

public class PessoasDbContext(DbContextOptions<PessoasDbContext> options) : DbContext(options)
{
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // O CPF identifica uma pessoa. Cada par CPF + interesse identifica um vínculo.
        modelBuilder.Entity<Pessoa>().HasKey(pessoa => pessoa.Cpf);
        modelBuilder.Entity<PessoaInteresse>().HasKey(item => new { item.Cpf, item.Interesse });

        // O CPF em PessoaInteresse é a FK. Ao excluir a pessoa, seus interesses são removidos.
        modelBuilder.Entity<Pessoa>()
            .HasMany(pessoa => pessoa.Interesses)
            .WithOne()
            .HasForeignKey(item => item.Cpf)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
