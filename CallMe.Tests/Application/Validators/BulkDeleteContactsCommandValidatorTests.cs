using CallMe.Application.Contacts.Commands.BulkDeleteContacts;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

public class BulkDeleteContactsCommandValidatorTests
{
    private readonly BulkDeleteContactsCommandValidator _validator = new();

    [Fact]
    public void Validate_EmptyList_ReturnsError()
    {
        // Arrange
        var command = new BulkDeleteContactsCommand([]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Ids).WithErrorMessage("Informe ao menos um ID.");
    }

    [Fact]
    public void Validate_MoreThan100Ids_ReturnsError()
    {
        // Arrange
        var command = new BulkDeleteContactsCommand([.. Enumerable.Range(0, 101).Select(_ => Guid.NewGuid())]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Ids).WithErrorMessage("Máximo de 100 IDs por requisição.");
    }

    [Fact]
    public void Validate_EmptyGuid_ReturnsError()
    {
        // Arrange
        var command = new BulkDeleteContactsCommand([Guid.NewGuid(), Guid.Empty]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Ids).WithErrorMessage("Há IDs inválidos na lista.");
    }

    [Fact]
    public void Validate_ValidIds_ReturnsNoError()
    {
        // Arrange
        var command = new BulkDeleteContactsCommand([Guid.NewGuid(), Guid.NewGuid()]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
