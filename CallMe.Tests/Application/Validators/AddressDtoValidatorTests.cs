using CallMe.Application.Contacts.Dtos;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

public class AddressDtoValidatorTests
{
    private readonly AddressDtoValidator _validator = new();

    private static AddressDto Address(string? zipCode = "01310100", string? street = "Av. Paulista") =>
        new(zipCode, "Brasil", "São Paulo", "Bela Vista", street, 1000);

    [Theory]
    [InlineData("01310100")]
    [InlineData("01310-100")] // com máscara
    [InlineData("")]          // CEP é opcional
    [InlineData(null)]
    public void Validate_ValidOrEmptyZipCode_ReturnsNoError(string? zipCode)
    {
        // Arrange
        var dto = Address(zipCode);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("0131010")]   // 7 dígitos
    [InlineData("013101000")] // 9 dígitos
    public void Validate_ZipCodeWithWrongLength_ReturnsError(string zipCode)
    {
        // Arrange
        var dto = Address(zipCode);

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(a => a.ZipCode).WithErrorMessage("CEP deve ter 8 dígitos.");
    }

    [Fact]
    public void Validate_StreetLongerThan255_ReturnsError()
    {
        // Arrange
        var dto = Address(street: new string('a', 256));

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(a => a.Street);
    }
}
