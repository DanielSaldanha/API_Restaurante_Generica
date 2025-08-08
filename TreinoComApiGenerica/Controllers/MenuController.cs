using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreinoComApiGenerica.Model;
using TreinoComApiGenerica.Token;

namespace TreinoComApiGenerica.Controllers
{
    [Authorize]
    public class MenuController : ControllerBase//GenericController<Menu> // permite a resgatação
    {
        private readonly IRepository<Menu> _context;

        public MenuController(IRepository<Menu> contexto)// : base(contexto) //faz você resgatar controller preprontos
        {
            _context = contexto;
        }

        [HttpPost("registrarPrato")]
        public async Task<ActionResult> post([FromBody] Menu menu)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //verifica se token ainda é valido
            var token = Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            if (token == null || !TokenService.IsTokenValid(token))
            {
                return Unauthorized("Token não é válido ou foi revogado.");
            }

            // Verifica se o prato já existe
            var pratosExistentes = await _context.GetAllAsync();

            foreach (var prato in pratosExistentes)
            {
                // Supondo que prato tenha uma propriedade chamada Nome ou similar
                if (menu.prato.Trim().Equals(prato.prato.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("Prato já registrado");
                }
            }

            await _context.AddAsync(menu);
            return Ok("Prato registrado com sucesso");
        }
    }
}
