using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TreinoComApiGenerica.Model;
using TreinoComApiGenerica.Token;

namespace TreinoComApiGenerica.Controllers
{
    [Authorize]
    public class TaskController : ControllerBase//GenericController<Tarefa>//ControllerBase
    {
        private readonly IRepository<Tarefa> _context;
        public TaskController(IRepository<Tarefa> context)
        {
            _context = context;
        }

        [HttpPost("CriarTarefa")]
        public async Task<ActionResult> post([FromBody] Tarefa task)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            //o middleare recebe essas informacçoes automaticamente graças ao httpContext. 
            //tudo porque ele foi registrado como app.UseMiddleware<MeuMiddleware>(); no program.cs
            var user = HttpContext.User; // Aqui você pode obter as informações do usuário

            if (user == null || !user.Identity.IsAuthenticated)
            {
                return Unauthorized("Token não é válido ou não autenticado.");
            }

            // Verifica se o prato já existe
            var tarefasExistentes = await _context.GetAllAsync();

            foreach (var tarefa in tarefasExistentes)
            {
                // Supondo que prato tenha uma propriedade chamada Nome ou similar
                if (task.tarefa.Trim().Equals(tarefa.tarefa.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    return BadRequest("Tarefa já registrada");
                }
            }

            await _context.AddAsync(task);
            return Ok("Prato registrado com sucesso");
        }
    }
}
