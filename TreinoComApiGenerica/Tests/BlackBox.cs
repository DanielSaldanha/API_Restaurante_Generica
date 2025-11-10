using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit;
using NUnit.Framework;
using System.Security.Claims;
using TreinoComApiGenerica.Controllers;
using TreinoComApiGenerica.Model;
namespace TreinoComApiGenerica.Tests
{
    [TestFixture]
    public class BlackBox
    {

        private Mock<IRepository<Tarefa>> _mockRepo;
        private TaskController _controller;

        [SetUp]
        public void Setup()
        {
            _mockRepo = new Mock<IRepository<Tarefa>>();
            _controller = new TaskController(_mockRepo.Object);

            // Injeta um HttpContext falso simulando usuário autenticado
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, "usuario_teste")
            }, "mockAuth"));

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext { User = user }
            };
        }

        [Test]
        public async Task CriarTarefa_Valida_DeveRetornarOk()
        {
            // Arrange
            var novaTarefa = new Tarefa { tarefa = "Lavar louça" };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Tarefa>());

            // Act
            var result = await _controller.post(novaTarefa) as OkObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(200));
            Assert.That(result.Value, Is.EqualTo("Prato registrado com sucesso"));
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Tarefa>()), Times.Once);
        }

        [Test]
        public async Task CriarTarefa_Duplicada_DeveRetornarBadRequest()
        {
            // Arrange
            var novaTarefa = new Tarefa { tarefa = "Lavar louça" };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Tarefa>
            {
                new Tarefa { tarefa = "Lavar louça" }
            });

            // Act
            var result = await _controller.post(novaTarefa) as BadRequestObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Value, Is.EqualTo("Tarefa já registrada"));
            _mockRepo.Verify(r => r.AddAsync(It.IsAny<Tarefa>()), Times.Never);
        }

        [Test]
        public async Task CriarTarefa_ComTokenInvalido_DeveRetornarUnauthorized()
        {
            // Arrange – usuário não autenticado
            var controllerSemUser = new TaskController(_mockRepo.Object);
            controllerSemUser.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            var novaTarefa = new Tarefa { tarefa = "Lavar roupa" };

            // Act
            var result = await controllerSemUser.post(novaTarefa) as UnauthorizedObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(401));
            Assert.That(result.Value, Is.EqualTo("Token não é válido ou não autenticado."));
        }

        [Test]
        public async Task CriarTarefa_ModeloInvalido_DeveRetornarBadRequest()
        {
            // Arrange
            _controller.ModelState.AddModelError("tarefa", "Campo obrigatório");
            var tarefa = new Tarefa { tarefa = null };

            // Act
            var result = await _controller.post(tarefa) as BadRequestObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(400));
        }

        [Test]
        public async Task CriarTarefa_CaseInsensitive_DeveDetectarDuplicata()
        {
            // Arrange
            var novaTarefa = new Tarefa { tarefa = "lavar louça" };
            _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Tarefa>
            {
                new Tarefa { tarefa = "LAVAR LOUÇA" }
            });

            // Act
            var result = await _controller.post(novaTarefa) as BadRequestObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.That(result.StatusCode, Is.EqualTo(400));
            Assert.That(result.Value, Is.EqualTo("Tarefa já registrada"));
        }

    }
}
