using Microsoft.EntityFrameworkCore;
using projeto_geral.Models;

namespace projeto_geral.Data;

public class PessoasDbContext(DbContextOptions<PessoasDbContext> options) : DbContext(options)
{
    public DbSet<Pessoa> Pessoas => Set<Pessoa>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // O CPF identifica uma pessoa. Cada vínculo tem um ID gerado pelo EF.
        modelBuilder.Entity<Pessoa>().HasKey(pessoa => pessoa.Cpf);
        modelBuilder.Entity<PessoaInteresse>().HasKey(item => item.Id);

        // O CPF em PessoaInteresse é a FK. Ao excluir a pessoa, seus interesses são removidos.
        modelBuilder.Entity<Pessoa>()
            .HasMany(pessoa => pessoa.Interesses)
            .WithOne()
            .HasForeignKey(item => item.Cpf)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
