using Microsoft.AspNetCore.Mvc;
using projeto_geral.Dtos;
using projeto_geral.Services;

namespace projeto_geral.Controllers;

// Se a validação do DTO falhar, o ASP.NET Core retorna HTTP 400 antes de executar a ação.
[ApiController]
[Route("api/pessoas")]
public class PessoasController(PessoasService pessoas) : ControllerBase
{
    [HttpGet]
    public ActionResult<PessoaResponseDto[]> Listar()
    {
        return Ok(pessoas.Listar());
    }

    [HttpGet("{cpf}")]
    public ActionResult<PessoaResponseDto> Buscar(string cpf)
    {
        var pessoa = pessoas.Buscar(cpf);
        return pessoa is null ? NotFound() : Ok(pessoa);
    }

    [HttpPost]
    public ActionResult<PessoaResponseDto> Criar(CriarPessoaDto dados)
    {
        if (!ValidacaoService.ValidarCpf(dados.Cpf))
        {
            ModelState.AddModelError(nameof(dados.Cpf), "CPF inválido.");
            return ValidationProblem(ModelState);
        }

        var pessoa = pessoas.Criar(dados);
        // Em caso de sucesso, o cabeçalho Location aponta para a consulta pelo CPF.
        return pessoa is null
            ? Conflict(new ProblemDetails { Title = "Já existe uma pessoa com esse CPF." })
            : CreatedAtAction(nameof(Buscar), new { cpf = pessoa.Cpf }, pessoa);
    }

    [HttpPut("{cpf}")]
    public ActionResult<PessoaResponseDto> Atualizar(string cpf, DadosPessoaDto dados)
    {
        // O CPF na rota identifica a pessoa. O corpo contém os dados editáveis.
        var pessoa = pessoas.Atualizar(cpf, dados);
        return pessoa is null ? NotFound() : Ok(pessoa);
    }

    [HttpDelete("{cpf}")]
    public IActionResult Excluir(string cpf)
    {
        return pessoas.Excluir(cpf) ? NoContent() : NotFound();
    }
}
