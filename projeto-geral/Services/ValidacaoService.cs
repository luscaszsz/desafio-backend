using projeto_geral.Dtos;

namespace projeto_geral.Services;

public class ValidacaoService
{
    private const string VALIDO = "válido";
    private const string INVALIDO = "inválido";

    public ValidacaoResponseDto Validar(ValidacaoRequestDto dados)
    {
        // O DTO valida o formato do e-mail. Aqui só conferimos se ele foi preenchido.
        return new ValidacaoResponseDto(
            ValidarCpf(dados.Cpf) ? VALIDO : INVALIDO,
            string.IsNullOrEmpty(dados.Email) ? INVALIDO : VALIDO);
    }

    internal static bool ValidarCpf(string? cpf)
    {
        // Um CPF nulo ou vazio é inválido.
        if (string.IsNullOrEmpty(cpf))
        {
            return false;
        }

        // Remove a máscara e rejeita sequências com todos os dígitos iguais.
        var digitos = cpf.Replace(".", "").Replace("-", "");
        if (digitos.All(digito => digito == digitos[0]))
        {
            return false;
        }

        // Usa os nove primeiros dígitos para conferir o primeiro verificador.
        // Para conferir o segundo, inclui o primeiro verificador na conta.
        return CalcularDigito(digitos, 9) == digitos[9] - '0'
            && CalcularDigito(digitos, 10) == digitos[10] - '0';
    }

    private static int CalcularDigito(string digitos, int quantidade)
    {
        // Converte cada caractere em número e soma os produtos com pesos decrescentes até 2.
        var soma = 0;
        for (var indice = 0; indice < quantidade; indice++)
        {
            soma += (digitos[indice] - '0') * (quantidade + 1 - indice);
        }

        // Se o resto da divisão por 11 for 0 ou 1, o verificador é 0.
        // Nos demais casos, o verificador é 11 menos o resto.
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }
}
