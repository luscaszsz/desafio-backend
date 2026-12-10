namespace projeto_geral.Models;

public class PessoaInteresse
{
    public int Id { get; set; }
    public required string Cpf { get; init; }
    public required string Interesse { get; init; }
}
