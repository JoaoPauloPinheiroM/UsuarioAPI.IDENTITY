using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UsuarioAPI.Data.Dtos;
using UsuarioAPI.Models;
using UsuarioAPI.Services;

namespace UsuarioAPI.Controllers;

[Route("/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{

    private UsuarioService _usuarioServices;
    

    public UsuarioController ( UsuarioService cadastroService  )
    {
        _usuarioServices = cadastroService;
        
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> CadastrarUsuario(CreateUsuarioDto usuarioDto)
    {

       var resultado = await _usuarioServices.CadastrarAsync(usuarioDto);


        if (!resultado.Succeeded)
        {
            return BadRequest(resultado.Errors);
        }


        return Ok("Usuário cadastrado com sucesso...");

    }

    [HttpPost("login")]
    public async Task<IActionResult> LoginAsync( LoginUsuarioDto usuarioDto )
    {
       var token = await _usuarioServices.Login( usuarioDto);
 
       return Ok(token);

        
    }
}
