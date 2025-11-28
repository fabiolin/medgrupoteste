using FluentAssertions;
using Medgrupo.API.DTOs.Contato;
using System.ComponentModel.DataAnnotations;

namespace Medgrupo.Test.Application.DTOs
{
    public class CreateContatoDtoTests
    {
        [Fact]
        public void CreateContatoDto_DeveCriarComPropriedadesCorretas()
        {
            // Arrange
            var nome = "João Silva";
            var dataNascimento = new DateOnly(1990, 1, 1);
            var sexo = "M";

            // Act
            var dto = new CreateContatoDto
            {
                Nome = nome,
                DataNascimento = dataNascimento,
                Sexo = sexo
            };

            // Assert
            dto.Nome.Should().Be(nome);
            dto.DataNascimento.Should().Be(dataNascimento);
            dto.Sexo.Should().Be(sexo);
        }

        [Fact]
        public void CreateContatoDto_DeveValidarNomeObrigatorio()
        {
            // Arrange
            var dto = new CreateContatoDto
            {
                Nome = "",
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "M"
            };
            var validationContext = new ValidationContext(dto);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Nome"));
        }

        [Fact]
        public void CreateContatoDto_DeveValidarTamanhoMaximoNome()
        {
            // Arrange
            var nomeGrande = new string('A', 51); // Maior que 50 caracteres
            var dto = new CreateContatoDto
            {
                Nome = nomeGrande,
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "M"
            };
            var validationContext = new ValidationContext(dto);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Nome"));
        }

        [Fact]
        public void CreateContatoDto_DeveValidarTamanhoMaximoSexo()
        {
            // Arrange
            var dto = new CreateContatoDto
            {
                Nome = "João",
                DataNascimento = new DateOnly(1990, 1, 1),
                Sexo = "MF"
            };
            var validationContext = new ValidationContext(dto);
            var validationResults = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(dto, validationContext, validationResults, true);

            // Assert
            isValid.Should().BeFalse();
            validationResults.Should().Contain(vr => vr.MemberNames.Contains("Sexo"));
        }
    }
}