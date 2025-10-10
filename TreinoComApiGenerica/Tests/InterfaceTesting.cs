using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Security.Claims;
using TreinoComApiGenerica.Controllers;
using TreinoComApiGenerica.Data;
using TreinoComApiGenerica.Model;

namespace TreinoComApiGenerica.Tests
{
    public class InterfaceTesting
    {
        [Test]
        public async Task ControllerERepositorio_DevemTrabalharEmConjunto()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase("Db3")
                .Options;
            var context = new AppDbContext(options);
            var repo = new Repository<Tarefa>(context);
            var controller = new TaskController(repo);
            // 🧩 Injeção do HttpContext falso (situação incumum)
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[]
           {
        new Claim(ClaimTypes.Name, "teste")
           }, "mock"));

            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
            // fim da injeção
            var tarefa = new Tarefa { tarefa = "Aprender NUnit" };
            await controller.post(tarefa);//cria uma tarefa

            var todas = await repo.GetAllAsync();//verifica se ela foi registrada

            //e no fim isso garante que eles podem trabalhar juntos.
            //o controller chamou o repositório corretamente,
            //e o repositório persistiu no banco.

            Assert.That(todas.Count(), Is.EqualTo(1));
            Assert.That(todas.First().tarefa, Is.EqualTo("Aprender NUnit"));
        }


    }
}
