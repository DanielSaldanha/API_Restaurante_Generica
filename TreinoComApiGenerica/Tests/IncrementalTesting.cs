using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System.Security.Claims;
using TreinoComApiGenerica.Controllers;
using TreinoComApiGenerica.Data;
using TreinoComApiGenerica.Model;

namespace TreinoComApiGenerica.Tests
{
    public class IncrementalTesting
    {
        [Test]
        public async Task Post_DeveRetornarOk_QuandoTarefaForNova()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "Db1")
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
            var novaTarefa = new Tarefa { tarefa = "Estudar C#" };

            // Act
            var result = await controller.post(novaTarefa) as OkObjectResult;


            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Value, Is.EqualTo("Prato registrado com sucesso"));
        }

        [Test]
        public async Task Post_DeveRetornarBadRequest_QuandoTarefaJaExistir()
        {
            // Arrange
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: "Db2")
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
            await repo.AddAsync(new Tarefa { tarefa = "Estudar C#" });
            var tarefaDuplicada = new Tarefa { tarefa = "Estudar C#" };

            // Act
            var result = await controller.post(tarefaDuplicada) as BadRequestObjectResult;

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Value, Is.EqualTo("Tarefa já registrada"));
        }


    }
}
