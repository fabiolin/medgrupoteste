using FluentAssertions;
using Medgrupo.API.Controllers;
using Medgrupo.API.DTOs.Contato;
using Medgrupo.Domain.Entities;
using Medgrupo.Persistence.Context;
using Medgrupo.Test.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;

namespace Medgrupo.Test.Controllers
{
    public class ContatoControllerTests : IDisposable
    {
        private readonly MedgrupoDbContext _context;
        private readonly Mock<ILogger<ContatoController>> _loggerMock;
        private readonly ContatoController _controller;

        public ContatoControllerTests()
        {
            _context = TestDbContextFactory.CreateInMemoryContext();
            _loggerMock = new Mock<ILogger<ContatoController>>();
            _controller = new ContatoController(_loggerMock.Object, _context);
        }

        public void Dispose()
        {
            _context.Database.EnsureDeleted();
            _context.Dispose();
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_DeveRetornarListaVazia_QuandoNaoHouverContatos()
        {
            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var contatos = okResult.Value.Should().BeAssignableTo<IEnumerable<Contato>>().Subject;
            contatos.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAll_DeveRetornarTodosContatos_QuandoExistiremContatos()
        {
            // Arrange
            var contatos = new List<Contato>
            {
                new Contato { Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" },
                new Contato { Nome = "Maria Santos", DataNascimento = new DateOnly(1995, 5, 15), Sexo = "F" }
            };
            await _context.Contatos.AddRangeAsync(contatos);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedContatos = okResult.Value.Should().BeAssignableTo<IEnumerable<Contato>>().Subject;
            returnedContatos.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAll_NaoDeveRetornarContatosDesativados_QuandoFiltroGlobalEstiverAtivo()
        {
            // Arrange
            var contatoAtivo = new Contato { Nome = "Ativo", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" };
            var contatoDesativado = new Contato
            {
                Nome = "Desativado",
                DataNascimento = new DateOnly(1995, 5, 15),
                Sexo = "F",
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow
            };
            await _context.Contatos.AddRangeAsync(contatoAtivo, contatoDesativado);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedContatos = okResult.Value.Should().BeAssignableTo<IEnumerable<Contato>>().Subject.ToList();
            returnedContatos.Should().HaveCount(1);
            returnedContatos.First().Nome.Should().Be("Ativo");
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_DeveRetornarContato_QuandoContatoExistir()
        {
            // Arrange
            var contato = new Contato { Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" };
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.GetById(contato.Id);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedContato = okResult.Value.Should().BeOfType<Contato>().Subject;
            returnedContato.Id.Should().Be(contato.Id);
            returnedContato.Nome.Should().Be("João Silva");
        }

        [Fact]
        public async Task GetById_DeveRetornarNotFound_QuandoContatoNaoExistir()
        {
            // Act
            var result = await _controller.GetById("id-inexistente");

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_DeveCriarContato_QuandoDadosValidos()
        {
            // Arrange
            var createDto = new CreateContatoDto
            {
                Nome = "João Silva",
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "M"
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var contato = createdResult.Value.Should().BeOfType<Contato>().Subject;
            contato.Nome.Should().Be("João Silva");
            contato.DataNascimento.Should().Be(new DateOnly(1990, 1, 1));
            contato.Sexo.Should().Be("M");
            contato.Id.Should().NotBeNullOrEmpty();
            contato.CreatedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task Create_DeveGerarULID_QuandoCriarNovoContato()
        {
            // Arrange
            var createDto = new CreateContatoDto
            {
                Nome = "Maria Santos",
                DataNascimento = new DateOnly(1995, 5, 15),
                Sexo = "F"
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var contato = createdResult.Value.Should().BeOfType<Contato>().Subject;
            contato.Id.Should().HaveLength(26); // ULID tem 26 caracteres
        }

        [Fact]
        public async Task Create_DeveSalvarNoBancoDeDados_QuandoCriarContato()
        {
            // Arrange
            var createDto = new CreateContatoDto
            {
                Nome = "João Silva",
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "M"
            };

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Result.Should().BeOfType<CreatedAtActionResult>().Subject;
            var contato = createdResult.Value.Should().BeOfType<Contato>().Subject;

            var savedContato = await _context.Contatos.FindAsync(contato.Id);
            savedContato.Should().NotBeNull();
            savedContato!.Nome.Should().Be("João Silva");
        }

        #endregion

        #region Deactivate Tests

        [Fact]
        public async Task Deactivate_DeveDesativarContato_QuandoContatoExistir()
        {
            // Arrange
            var contato = new Contato { Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" };
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();

            // Act
            var result = await _controller.Deactivate(contato.Id);

            // Assert
            result.Should().BeOfType<NoContentResult>();

            var updatedContato = await _context.Contatos.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == contato.Id);
            updatedContato.Should().NotBeNull();
            updatedContato!.IsDeleted.Should().BeTrue();
            updatedContato.DeletedAt.Should().NotBeNull();
            updatedContato.UpdatedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task Deactivate_DeveRetornarNotFound_QuandoContatoNaoExistir()
        {
            // Act
            var result = await _controller.Deactivate("id-inexistente");

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task Deactivate_DevePreservarDados_AposDesativacao()
        {
            // Arrange
            var contato = new Contato { Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" };
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();
            var originalNome = contato.Nome;

            // Act
            await _controller.Deactivate(contato.Id);

            // Assert
            var updatedContato = await _context.Contatos.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == contato.Id);
            updatedContato!.Nome.Should().Be(originalNome);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_DeveExcluirPermanentemente_QuandoContatoExistir()
        {
            // Arrange
            var contato = new Contato { Nome = "João Silva", DataNascimento = new DateOnly(1990, 1, 1), Sexo = "M" };
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();
            var contatoId = contato.Id;

            // Act
            var result = await _controller.Delete(contatoId);

            // Assert
            result.Should().BeOfType<NoContentResult>();

            var deletedContato = await _context.Contatos.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == contatoId);
            deletedContato.Should().BeNull();
        }

        [Fact]
        public async Task Delete_DeveRetornarNotFound_QuandoContatoNaoExistir()
        {
            // Act
            var result = await _controller.Delete("id-inexistente");

            // Assert
            result.Should().BeOfType<NotFoundObjectResult>();
        }

        [Fact]
        public async Task Delete_DeveExcluirContatoDesativado_QuandoUsarIgnoreQueryFilters()
        {
            // Arrange
            var contato = new Contato
            {
                Nome = "João Silva",
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "M",
                IsDeleted = true,
                DeletedAt = DateTime.UtcNow
            };
            await _context.Contatos.AddAsync(contato);
            await _context.SaveChangesAsync();
            var contatoId = contato.Id;

            // Act
            var result = await _controller.Delete(contatoId);

            // Assert
            result.Should().BeOfType<NoContentResult>();

            var deletedContato = await _context.Contatos.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == contatoId);
            deletedContato.Should().BeNull();
        }

        #endregion
    }
}