using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using UsuarioAPI.Data.Dtos;
using UsuarioAPI.Models;


namespace UsuarioAPI.Services;

public class UsuarioService
{
    private readonly IMapper _mappper;
    private readonly TokenService _tokenService;
    private readonly UserManager<Usuario> _userManager;
    private readonly SignInManager<Usuario> _singInManager;

    public UsuarioService ( IMapper mapper , UserManager<Usuario> userManager , SignInManager<Usuario> singInManager , TokenService tokenService )
    {
        _mappper = mapper;
        _userManager = userManager;
        _singInManager = singInManager;
        _tokenService = tokenService;
    }

    public async Task<IdentityResult> CadastrarAsync ( CreateUsuarioDto usuarioDto )
    {
        Usuario usuario = _mappper.Map<Usuario>(usuarioDto);

        return await _userManager.CreateAsync(usuario , usuarioDto.Password);

    }

    public async Task<string> Login (LoginUsuarioDto usuarioDto)
    {
       var resultado =  await  _singInManager.PasswordSignInAsync(usuarioDto.UserName, usuarioDto.Password, false , false);
        if ( !resultado.Succeeded )
        {
            throw new Exception("Falha ao realizar o login");
        }

        var usuario =  _singInManager.UserManager.Users.FirstOrDefault(user => user.NormalizedUserName == user.UserName.ToUpper());

        
        var token = _tokenService.GenerateToken(usuario);
        return token;
    }
}
