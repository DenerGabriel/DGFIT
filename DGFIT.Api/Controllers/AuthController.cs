using DGFIT.Dominio.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DGFIT.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUsuarioRepositorio _usuarioRepo;

        public AuthController(IUsuarioRepositorio usuarioRepo)
        {
            _usuarioRepo = usuarioRepo;
        }

        public record LoginRequest(string Email, string Senha);

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest(new { mensagem = "Informe email e senha." });

            var usuario = await _usuarioRepo.ObterPorEmailAsync(request.Email);

            if (usuario == null)
                return Unauthorized(new { mensagem = "Usuário ou senha incorretos." });

            // Verifica o hash da senha
            if (!BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
                return Unauthorized(new { mensagem = "Usuário ou senha incorretos." });

            // Se chegou aqui, login OK
            return Ok(new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email
            });
        }
    }
}
