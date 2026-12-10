namespace projeto_geral.Models;

public class Pessoa
{
    public required string Cpf { get; init; }
    public required string Nome { get; set; }
    public int Idade { get; set; }

    // O framework acessa os interesses de acordo com cada pessoa.
    public List<PessoaInteresse> Interesses { get; } = [];
}
