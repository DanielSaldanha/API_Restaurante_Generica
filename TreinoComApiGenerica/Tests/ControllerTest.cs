using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using TreinoComApiGenerica.Controllers;
using TreinoComApiGenerica.Data;
using TreinoComApiGenerica.Model;

namespace TreinoComApiGenerica.Tests
{
    public class ControllerTest
    {
        private TaskController _controller;
        private Mock<DbSet<User>> _mockSet;
        private Mock<AppDbContext> _mockContext;
        private Mock<IRepository<Tarefa>> _IRes;

        [SetUp]
        public void Setup()
        {
            _mockSet = new Mock<DbSet<User>>();
            _mockContext = new Mock<AppDbContext>(new DbContextOptions<AppDbContext>());
            _controller = new TaskController(_mockContext.Object);
        }

        private void SetupMockData(List<Tarefa> data)
        {
            var queryableData = data.AsQueryable();
            _mockSet.As<IQueryable<Tarefa>>().Setup(m => m.Provider).Returns(queryableData.Provider);
            _mockSet.As<IQueryable<Tarefa>>().Setup(m => m.Expression).Returns(queryableData.Expression);
            _mockSet.As<IQueryable<Tarefa>>().Setup(m => m.ElementType).Returns(queryableData.ElementType);
            _mockSet.As<IQueryable<Tarefa>>().Setup(m => m.GetEnumerator()).Returns(queryableData.GetEnumerator());

            _mockContext.Setup(c => c.Cadastro).Returns(_mockSet.Object);
            var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: "TesteDb")
            .Options;

            _mockContext = new Mock<AppDbContext>(options);

        }
    }
}
