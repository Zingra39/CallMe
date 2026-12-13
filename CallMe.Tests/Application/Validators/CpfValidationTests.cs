using CallMe.Application.Contacts.Commands.CreateContact;
using CallMe.Tests.Support;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

/// <summary>
/// Casos de CPF da planilha. A API devolve sempre a mesma mensagem ("CPF inválido."),
/// e não uma mensagem específica para cada tipo de erro.
/// </summary>
public class CpfValidationTests
{
    private const string InvalidCpfMessage = "CPF inválido.";

    private readonly CreateContactCommandValidator _validator = new();

    private static CreateContactCommand CommandWithCpf(string cpf) => new() { Name = "Teste", Cpf = cpf };

    [Fact]
    [Trait("TestCase", "Inserir CPF Invalido")]
    public void Validate_CpfWithRepeatedDigits_ReturnsInvalidCpf()
    {
        // Arrange
        var command = CommandWithCpf("11111111111");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Cpf).WithErrorMessage(InvalidCpfMessage);
    }

    [Fact]
    [Trait("TestCase", "Inserir CPF Incompleto")]
    public void Validate_CpfWithFewerThan11Digits_ReturnsInvalidCpf()
    {
        // Arrange
        var command = CommandWithCpf("11111");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Cpf).WithErrorMessage(InvalidCpfMessage);
    }

    [Theory]
    [Trait("TestCase", "Inserir CPF com letra")]
    [InlineData("111111kk222")]   // sobram 9 dígitos
    [InlineData("111111kk22233")] // sobram 11 dígitos, mas o dígito verificador não bate
    public void Validate_CpfWithLetters_ReturnsInvalidCpf(string cpf)
    {
        // Arrange
        var command = CommandWithCpf(cpf);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Cpf).WithErrorMessage(InvalidCpfMessage);
    }

    [Fact]
    [Trait("TestCase", "Inserir CPF com mais digitos")]
    public void Validate_CpfWithMoreThan11Digits_ReturnsInvalidCpf()
    {
        // Arrange
        var command = CommandWithCpf(TestData.ValidCpf + "1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Cpf).WithErrorMessage(InvalidCpfMessage);
    }

    [Theory]
    [InlineData(TestData.ValidCpf)]
    [InlineData("529.982.247-25")] // com máscara
    public void Validate_ValidCpf_ReturnsNoError(string cpf)
    {
        // Arrange
        var command = CommandWithCpf(cpf);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveValidationErrorFor(c => c.Cpf);
    }
}
