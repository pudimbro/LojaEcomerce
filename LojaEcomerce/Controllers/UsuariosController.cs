using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LojaEcomerce.Data;
using LojaEcomerce.Models;

namespace LojaEcomerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly LojaDbContext _context;

        public UsuariosController(LojaDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuario>>> GetUsuarios()
        {
            return await _context.Usuarios.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
        {
            usuario.Senha = BCrypt.Net.BCrypt.HashPassword(usuario.Senha);
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetUsuarios), new { id = usuario.Id }, usuario);
        }
        
        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginDto login)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == login.Email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(login.Senha, usuario.Senha))
            {
                return Unauthorized(new { mensagem = "Email ou senha inválidos." });
            }
            return Ok(new { mensagem = "Login realizado com sucesso!", nome = usuario.Nome, nivel = usuario.Nivel });
        }
    }

    public class LoginDto 
    {
        public string Email { get; set; }
        public string Senha { get; set; }
    }
}
