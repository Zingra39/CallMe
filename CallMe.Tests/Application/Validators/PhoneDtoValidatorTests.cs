using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Enums;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

public class PhoneDtoValidatorTests
{
    private const string LengthMessage = "Telefone deve ter entre 10 e 13 dígitos (DDD incluso).";

    private readonly PhoneDtoValidator _validator = new();

    private static PhoneDto Phone(string number) => new(number, IsPrimary: false, ContactType.Personal);

    [Theory]
    [Trait("TestCase", "Inserir Telefone Incompleto")]
    [InlineData("119999")]
    [InlineData("119999888")] // 9 dígitos: falta um
    public void Validate_PhoneWithFewerThan10Digits_ReturnsError(string number)
    {
        // Arrange
        var dto = Phone(number);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(p => p.Number).WithErrorMessage(LengthMessage);
    }

    [Fact]
    [Trait("TestCase", "Inserir telefone com mais digitos")]
    public void Validate_PhoneWithMoreThan13Digits_ReturnsError()
    {
        // Arrange
        var dto = Phone("55119999988887"); // 14 dígitos

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(p => p.Number).WithErrorMessage(LengthMessage);
    }

    [Theory]
    [Trait("TestCase", "Inserir telefone com letra")]
    [InlineData("11999abc9999")]
    [InlineData("119999988x8")]
    [InlineData("(11) 9999A-8888")] // letra no meio da máscara
    [InlineData("11 99999-8888 ramal")]
    public void Validate_PhoneWithLetters_ReturnsInvalidPhone(string number)
    {
        // Arrange
        var dto = Phone(number);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert: só a mensagem de telefone inválido (a de tamanho não aparece junto)
        var error = Assert.Single(result.ShouldHaveValidationErrorFor(p => p.Number));
        Assert.StartsWith("Telefone inválido", error.ErrorMessage);
    }

    [Theory]
    [InlineData("11#99999888")]
    [InlineData("11*999998888")]
    public void Validate_PhoneWithSymbolOutsideMask_ReturnsInvalidPhone(string number)
    {
        // Arrange
        var dto = Phone(number);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(p => p.Number);
    }

    [Theory]
    [InlineData("1133334444")]        // 10 dígitos (fixo)
    [InlineData("+55 (11) 99999-8888")] // DDI com +
    [InlineData("11.99999.8888")]     // pontos
    [InlineData("(11) 99999-8888")]   // com máscara
    [InlineData("5511999998888")]     // 13 dígitos (com DDI)
    public void Validate_PhoneWithinRange_ReturnsNoError(string number)
    {
        // Arrange
        var dto = Phone(number);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
