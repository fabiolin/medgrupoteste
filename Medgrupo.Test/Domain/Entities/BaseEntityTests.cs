using FluentAssertions;
using Medgrupo.Domain.Entities;

namespace Medgrupo.Test.Domain.Entities
{
    // Classe concreta para testar a BaseEntity abstrata
    public class TestEntity : BaseEntity { }

    public class BaseEntityTests
    {
        [Fact]
        public void BaseEntity_DeveGerarULID_AoCriarNovaInstancia()
        {
            // Arrange & Act
            var entity = new TestEntity();

            // Assert
            entity.Id.Should().NotBeNullOrEmpty();
            entity.Id.Should().HaveLength(26); // ULID tem 26 caracteres
        }

        [Fact]
        public void BaseEntity_DeveDefinirCreatedAt_AoCriarNovaInstancia()
        {
            // Arrange
            var antes = DateTime.UtcNow.AddSeconds(-1);
            
            // Act
            var entity = new TestEntity();
            var depois = DateTime.UtcNow.AddSeconds(1);

            // Assert
            entity.CreatedAt.Should().NotBeNull();
            entity.CreatedAt.Should().BeOnOrAfter(antes);
            entity.CreatedAt.Should().BeOnOrBefore(depois);
        }

        [Fact]
        public void BaseEntity_DeveInicializarIsDeletedComoFalse()
        {
            // Arrange & Act
            var entity = new TestEntity();

            // Assert
            entity.IsDeleted.Should().BeFalse();
        }

        [Fact]
        public void BaseEntity_DeveInicializarUpdatedAtComoNull()
        {
            // Arrange & Act
            var entity = new TestEntity();

            // Assert
            entity.UpdatedAt.Should().BeNull();
        }

        [Fact]
        public void BaseEntity_DeveInicializarDeletedAtComoNull()
        {
            // Arrange & Act
            var entity = new TestEntity();

            // Assert
            entity.DeletedAt.Should().BeNull();
        }

        [Fact]
        public void BaseEntity_DeveGerarULIDsDiferentes_ParaInstanciasMultiplas()
        {
            // Arrange & Act
            var entity1 = new TestEntity();
            var entity2 = new TestEntity();

            // Assert
            entity1.Id.Should().NotBe(entity2.Id);
        }
    }
}