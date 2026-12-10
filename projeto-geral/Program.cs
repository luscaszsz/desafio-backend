using Microsoft.EntityFrameworkCore;
using projeto_geral.Data;
using projeto_geral.Services;

//porta de entrada do projeto

var builder = WebApplication.CreateBuilder(args);

// adiciona o suporte a controllers
builder.Services.AddControllers();
// adiciona a service de validação como RequestScoped
builder.Services.AddScoped<ValidacaoService>();
builder.Services.AddScoped<PessoasService>();

// Cada requisição recebe seu próprio contexto. Os dados ficam no banco em memória
// compartilhado pela aplicação e são descartados quando o processo termina.
builder.Services.AddDbContext<PessoasDbContext>(options =>
    options.UseInMemoryDatabase("Pessoas"));
// Configura a documentação da aplicação
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // disponibilizaçao de documentação
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Projeto Geral v1");
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

// Permite que os testes de integração iniciem a aplicação em memória.
public partial class Program { }
