using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using projeto_geral.Dtos;

namespace projeto_geral.Tests;

public class ValidacoesTests(WebApplicationFactory<Program> app)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Rota = "/api/v1/validacoes";
    private const string CpfValido = "529.982.247-25";
    private const string EmailValido = "pessoa@exemplo.com";

    [Theory]
    [InlineData(CpfValido, "válido")]
    [InlineData("529.982.247-35", "inválido")]
    [InlineData("529.982.247-26", "inválido")]
    [InlineData("111.111.111-11", "inválido")]
    [InlineData(null, "inválido")]
    [InlineData("", "inválido")]
    public async Task RetornaResultadoDoCpf(string? cpf, string esperado)
    {
        using var cliente = app.CreateClient();
        using var resposta = await cliente.PostAsJsonAsync(Rota, new ValidacaoRequestDto(cpf, EmailValido));
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        var resultado = await resposta.Content.ReadFromJsonAsync<ValidacaoResponseDto>();
        Assert.NotNull(resultado);
        Assert.Equal(esperado, resultado.CpfValido);
    }

    [Theory]
    [InlineData(EmailValido, "válido")]
    [InlineData(null, "inválido")]
    [InlineData("", "inválido")]
    public async Task RetornaResultadoDoEmail(string? email, string esperado)
    {
        using var cliente = app.CreateClient();
        using var resposta = await cliente.PostAsJsonAsync(Rota, new ValidacaoRequestDto(CpfValido, email));
        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);

        var resultado = await resposta.Content.ReadFromJsonAsync<ValidacaoResponseDto>();
        Assert.NotNull(resultado);
        Assert.Equal(esperado, resultado.EmailValido);
    }

    [Theory]
    [InlineData("52998224725", EmailValido, "Cpf")]
    [InlineData(CpfValido, "pessoa.exemplo.com", "Email")]
    [InlineData(CpfValido, "pessoa@@exemplo.com", "Email")]
    [InlineData(CpfValido, "pessoa @exemplo.com", "Email")]
    [InlineData(CpfValido, "pessoa@exemplo.org", "Email")]
    [InlineData(CpfValido, "pessoa@exemplo.COM", "Email")]
    public async Task RejeitaFormatoInvalido(string cpf, string email, string campo)
    {
        using var cliente = app.CreateClient();
        using var resposta = await cliente.PostAsJsonAsync(Rota, new ValidacaoRequestDto(cpf, email));
        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);

        var problema = await resposta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problema);
        Assert.Contains(campo, problema.Errors.Keys);
    }
}
