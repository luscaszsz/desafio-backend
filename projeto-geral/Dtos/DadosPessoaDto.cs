using System.ComponentModel.DataAnnotations;

namespace projeto_geral.Dtos;

// Campos editáveis, compartilhados pelo cadastro e pela atualização.
public class DadosPessoaDto : IValidatableObject
{
    // required exige que a propriedade esteja presente no JSON.
    // [Required] rejeita nome nulo, vazio ou composto só de espaços.
    [Required]
    public required string Nome { get; init; }

    [Range(0, int.MaxValue)]
    public required int Idade { get; init; }

    // A lista deve ser informada. Use [] para cadastrar ou atualizar sem interesses.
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
