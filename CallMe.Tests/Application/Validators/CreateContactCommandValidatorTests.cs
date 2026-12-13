using CallMe.Application.Contacts.Commands.CreateContact;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Enums;
using CallMe.Tests.Support;
using FluentValidation.TestHelper;

namespace CallMe.Tests.Application.Validators;

/// <summary>
/// Regras do cadastro além do CPF (o CPF fica em <see cref="CpfValidationTests"/>).
/// </summary>
public class CreateContactCommandValidatorTests
{
    private readonly CreateContactCommandValidator _validator = new();

    private static CreateContactCommand Command(
        string name = "Ana Souza",
        List<EmailDto>? emails = null,
        List<PhoneDto>? phones = null,
        AddressDto? address = null) => new()
        {
            Name = name,
            Cpf = TestData.ValidCpf,
            Emails = emails ?? [],
            Phones = phones ?? [],
            Address = address,
        };

    private static EmailDto Email(string address, bool isPrimary = false) => new(address, isPrimary, ContactType.Personal);
    private static PhoneDto Phone(string number, bool isPrimary = false) => new(number, isPrimary, ContactType.Personal);

    [Fact]
    public void Validate_CompleteContact_ReturnsNoError()
    {
        // Arrange
        var command = Command(
            emails: [Email("ana@home.com", isPrimary: true), Email("ana@work.com")],
            phones: [Phone("11999998888", isPrimary: true)],
            address: new AddressDto("01310100", "Brasil", "São Paulo", "Bela Vista", "Av. Paulista", 1000));

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_EmptyName_ReturnsError(string? name)
    {
        // Arrange
        var command = Command(name: name!);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Fact]
    public void Validate_NameLongerThan255_ReturnsError()
    {
        // Arrange
        var command = Command(name: new string('a', 256));

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Name);
    }

    [Fact]
    public void Validate_TwoPrimaryEmails_ReturnsError()
    {
        // Arrange
        var command = Command(emails: [Email("a@home.com", isPrimary: true), Email("b@home.com", isPrimary: true)]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Emails).WithErrorMessage("Informe no máximo um e-mail principal.");
    }

    [Fact]
    public void Validate_RepeatedEmailsIgnoringCaseAndSpaces_ReturnsError()
    {
        // Arrange
        var command = Command(emails: [Email("ana@home.com"), Email(" ANA@home.com ")]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Emails).WithErrorMessage("Há e-mails repetidos na requisição.");
    }

    [Fact]
    public void Validate_InvalidEmailInList_ReturnsErrorForThatItem()
    {
        // Arrange
        var command = Command(emails: [Email("ana@home.com"), Email("invalido")]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Emails[1].Address");
    }

    [Fact]
    public void Validate_TwoPrimaryPhones_ReturnsError()
    {
        // Arrange
        var command = Command(phones: [Phone("11999998888", isPrimary: true), Phone("1133334444", isPrimary: true)]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Phones).WithErrorMessage("Informe no máximo um telefone principal.");
    }

    [Fact]
    public void Validate_RepeatedPhonesIgnoringMask_ReturnsError()
    {
        // Arrange
        var command = Command(phones: [Phone("11999998888"), Phone("(11) 99999-8888")]);

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(c => c.Phones).WithErrorMessage("Há telefones repetidos na requisição.");
    }

    [Fact]
    public void Validate_InvalidAddress_ReturnsAddressError()
    {
        // Arrange
        var command = Command(address: new AddressDto("123", null, null, null, null, null));

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor("Address.ZipCode");
    }
}
