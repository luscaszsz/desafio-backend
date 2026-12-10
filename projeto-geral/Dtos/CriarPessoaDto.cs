using System.ComponentModel.DataAnnotations;

namespace projeto_geral.Dtos;

public class CriarPessoaDto : IValidatableObject
{
    // No cadastro, o CPF vem no corpo. O regex confere a máscara e o controller verifica os dígitos.
    [Required]
    [RegularExpression(ValidacaoRequestDto.PadraoCpf, ErrorMessage = "Informe o CPF no formato 000.000.000-00.")]
    public required string Cpf { get; init; }

    // required exige a presença no JSON. [Required] rejeita nome nulo, vazio ou só com espaços.
    [Required]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public required string Nome { get; init; }

    [Range(0, 120, ErrorMessage = "A idade deve estar entre 0 e 120 anos.")]
    public required int Idade { get; init; }

    // A lista deve ser informada. Use [] para cadastrar sem interesses.
    [Required]
    public required List<string> Interesses { get; init; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        // Os atributos validam a lista como um todo. Aqui conferimos cada item.
        if (Interesses.Any(string.IsNullOrWhiteSpace))
        {
            yield return new ValidationResult("Informe interesses não vazios.", [nameof(Interesses)]);
        }
    }
}
