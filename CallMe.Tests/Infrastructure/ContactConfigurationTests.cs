using CallMe.Domain.Entities;
using CallMe.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace CallMe.Tests.Infrastructure;

/// <summary>
/// Confere no modelo do EF que excluir um contato apaga junto seus dependentes (delete em cascata).
/// Só monta o modelo: não abre conexão com o banco.
/// </summary>
public class ContactConfigurationTests
{
    private static IModel CreateModel()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql("Host=localhost;Database=model_only")
            .Options;
        using var context = new AppDbContext(options);
        return context.Model;
    }

    [Theory]
    [Trait("TestCase", "Deletar Entidade")]
    [InlineData(typeof(Email))]
    [InlineData(typeof(Phone))]
    [InlineData(typeof(Address))]
    public void Model_DeletingContact_CascadesToDependents(Type dependentType)
    {
        // Arrange
        var model = CreateModel();

        // Act
        var relationship = model.FindEntityType(dependentType)!
            .GetForeignKeys()
            .Single(fk => fk.PrincipalEntityType.ClrType == typeof(Contact));

        // Assert
        Assert.Equal(DeleteBehavior.Cascade, relationship.DeleteBehavior);
    }
}
