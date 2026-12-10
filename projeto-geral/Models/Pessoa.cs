namespace projeto_geral.Models;

public class Pessoa
{
    public required string Cpf { get; init; }
    public required string Nome { get; set; }
    public int Idade { get; set; }

    // O EF usa esta coleção para acessar os vínculos com os interesses da pessoa.
    public List<PessoaInteresse> Interesses { get; } = [];
}
