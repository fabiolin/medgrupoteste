using FluentAssertions;
using Medgrupo.Domain.Entities;

namespace Medgrupo.Test.Domain.Entities
{
    public class ContatoTests
    {
        [Fact]
        public void Contato_DeveHerdarDeBaseEntity()
        {
            // Arrange & Act
            var contato = new Contato();

            // Assert
            contato.Should().BeAssignableTo<BaseEntity>();
        }

        [Fact]
        public void Contato_DeveTerPropriedadesInicializadas()
        {
            // Arrange & Act
            var contato = new Contato();

            // Assert
            contato.Nome.Should().Be(string.Empty);
            contato.Sexo.Should().Be(string.Empty);
            contato.DataNascimento.Should().Be(default(DateOnly));
        }

        [Fact]
        public void Contato_DevePermitirDefinirPropriedades()
        {
            // Arrange
            var contato = new Contato();
            var dataNascimento = new DateOnly(1990, 1, 1);

            // Act
            contato.Nome = "João Silva";
            contato.DataNascimento = dataNascimento;
            contato.Sexo = "M";

            // Assert
            contato.Nome.Should().Be("João Silva");
            contato.DataNascimento.Should().Be(dataNascimento);
            contato.Sexo.Should().Be("M");
        }
    }
}