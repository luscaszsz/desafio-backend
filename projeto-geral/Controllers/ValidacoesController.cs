using Microsoft.AspNetCore.Mvc;
using projeto_geral.Dtos;
using projeto_geral.Services;

namespace projeto_geral.Controllers;

[ApiController]
[Route("api/v1/validacoes")]
public class ValidacoesController(ValidacaoService validacaoService) : ControllerBase
{
    [HttpPost]
    public ActionResult<ValidacaoResponseDto> Validar([FromBody] ValidacaoRequestDto dados)
    {
        return Ok(validacaoService.Validar(dados));
    }
}
