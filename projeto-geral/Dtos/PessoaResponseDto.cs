namespace projeto_geral.Dtos;

// A resposta reúne os dados da pessoa e os textos dos interesses em um único objeto.
public record PessoaResponseDto(string Cpf, string Nome, int Idade, string[] Interesses);
