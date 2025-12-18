using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace UsuarioAPI.Controllers;

[Route("/[controller]")]
[ApiController]
public class AcessoController : ControllerBase
{

    [HttpGet]
    [Authorize(Policy = "IdadeMinima")]
    public IActionResult GetAcesso()
    {
        return Ok("Acesso liberado");
    }
}
