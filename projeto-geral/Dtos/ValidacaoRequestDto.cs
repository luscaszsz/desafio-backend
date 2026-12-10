using System.ComponentModel.DataAnnotations;

namespace projeto_geral.Dtos;

public record ValidacaoRequestDto(
    [RegularExpression(ValidacaoRequestDto.PadraoCpf, ErrorMessage = "Informe o CPF no formato 000.000.000-00.")]
    string? Cpf,
    [RegularExpression(ValidacaoRequestDto.PadraoEmail, ErrorMessage = "Informe um e-mail com um único @, sem espaços e com final .com em minúsculas.")]
    string? Email)
{
    internal const string PadraoCpf = @"\A[0-9]{3}\.[0-9]{3}\.[0-9]{3}-[0-9]{2}\z";
    private const string PadraoEmail = @"\A[^@\s]+@[^@\s]+\.com\z";
}
