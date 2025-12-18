using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Query.Internal;

namespace UsuarioAPI.Models;


public class Usuario : IdentityUser
{
    public DateTime DataNascimento { get; set; }

    public Usuario () : base()
    {
        
    }
}
