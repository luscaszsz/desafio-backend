using System.ComponentModel.DataAnnotations;

namespace projeto_geral.Dtos;

public class CriarPessoaDto : DadosPessoaDto
{
    // No cadastro, o CPF vem no corpo. O regex confere a máscara e o controller verifica os dígitos.
    [Required]
    [RegularExpression(ValidacaoRequestDto.PadraoCpf, ErrorMessage = "Informe o CPF no formato 000.000.000-00.")]
    public required string Cpf { get; init; }
}
