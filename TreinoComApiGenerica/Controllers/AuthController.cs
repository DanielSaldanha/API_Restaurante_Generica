using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TreinoComApiGenerica.Data;
using TreinoComApiGenerica.Token;

namespace TreinoComApiGenerica.Controllers
{
    public class AuthController: ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }
        [HttpPost("login")]
        public async Task<ActionResult> login([FromBody] Credenciais user)
        {
            var verificador = await _context.Cadastro.FirstOrDefaultAsync(u => u.nome == user.nome);//busca um objeto sob um condição especifica
            if (user == null || string.IsNullOrEmpty(verificador.senhas) ||
                !BCrypt.Net.BCrypt.Verify(user.senha, verificador.senhas))
            {
                return BadRequest("token não gerado");
                
            }
            var token = TokenService.generateToken(user.nome);
            return Ok(new{token});
        }
        [HttpPost("logout")]
        public IActionResult Logout([FromBody] string token)
        {
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest("Token inválido");
            }

            // Adiciona o token à lista de revogação
            RevokedTokens.Revoke(token);

            return NoContent(); // 204 No Content
        }
    }
    public class Credenciais { public string? nome { get; set; } public string? senha { get; set; } }
    public static class RevokedTokens
    {
        private static readonly HashSet<string> revokedTokens = new HashSet<string>();

        public static void Revoke(string token)
        {
            revokedTokens.Add(token);
        }

        public static bool IsRevoked(string token)
        {
            return revokedTokens.Contains(token);
        }
    }

}
