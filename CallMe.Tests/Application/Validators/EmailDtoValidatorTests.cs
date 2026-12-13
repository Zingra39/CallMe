using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Enums;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

public class EmailDtoValidatorTests
{
    private readonly EmailDtoValidator _validator = new();

    private static EmailDto Email(string address) => new(address, IsPrimary: false, ContactType.Personal);

    [Theory]
    [Trait("TestCase", "Inserir Email sem @dominio.com")]
    [InlineData("home")]
    [InlineData("@home")]
    public void Validate_EmailWithoutDomain_ReturnsError(string address)
    {
        // Arrange
        var dto = Email(address);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(e => e.Address);
    }

    [Fact]
    [Trait("TestCase", "Inserir email com mais de um @")]
    public void Validate_EmailWithMoreThanOneAtSign_ReturnsError()
    {
        // Arrange
        var dto = Email("teste@confra@home.com");

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(e => e.Address);
    }

    [Theory]
    [Trait("TestCase", "Inserir email com caracter especial")]
    [InlineData("teste,confra@home.com")] // EMAIL_COM_VIRGULA
    [InlineData("teste?confra@home.com")] // EMAIL_COM_INTERROGACAO
    [InlineData("começa@home.com")]       // EMAIL_COM_CEDILHA
    [InlineData("josé@home.com")]         // acento
    [InlineData("teste@hôme.com")]        // acento no domínio
    [InlineData("tes te@home.com")]       // espaço no meio
    public void Validate_EmailWithSpecialCharacter_ReturnsInvalidEmail(string address)
    {
        // Arrange
        var dto = Email(address);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(e => e.Address).WithErrorMessage("E-mail inválido.");
    }

    [Theory]
    [InlineData("teste@home.com")]
    [InlineData("nome@empresa.com.br")]      // caso 16: vários pontos no domínio são válidos
    [InlineData("nome.sobrenome+tag@x-y.io")]
    [InlineData("Teste_01%@Home.COM")]       // maiúsculas são normalizadas
    [InlineData(" teste@home.com ")]         // caso 14: espaços nas pontas são removidos, não recusados
    public void Validate_ValidEmail_ReturnsNoError(string address)
    {
        // Arrange
        var dto = Email(address);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
