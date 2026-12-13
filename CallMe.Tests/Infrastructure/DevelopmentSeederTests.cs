using CallMe.Application.Common;
using CallMe.Application.Contacts.Dtos;
using CallMe.Infrastructure.Data.Seed;

namespace CallMe.Tests.Infrastructure;

/// <summary>
/// Os dados fictícios precisam obedecer às mesmas regras da API; senão o avaliador veria contatos que
/// não conseguiria cadastrar nem editar pela interface.
/// </summary>
public class DevelopmentSeederTests
{
    private readonly List<CallMe.Domain.Entities.Contact> _contacts = DevelopmentSeeder.BuildContacts();

    [Fact]
    public void BuildContacts_AllCpfsAreValidAndUnique()
    {
        // Arrange (contatos gerados no construtor)

        // Act
        var cpfs = _contacts.Select(c => c.Cpf).ToList();

        // Assert
        Assert.All(cpfs, cpf => Assert.True(CpfValidator.IsValid(cpf), $"CPF inválido: {cpf}"));
        Assert.Equal(cpfs.Count, cpfs.Distinct().Count());
    }

    [Fact]
    public void BuildContacts_AllEmailsPassValidatorAndAreUnique()
    {
        // Arrange
        var validator = new EmailDtoValidator();
        var emails = _contacts.SelectMany(c => c.Emails).ToList();

        // Act
        var invalid = emails
            .Where(e => !validator.Validate(new EmailDto(e.Address, e.IsPrimary, e.Type)).IsValid)
            .Select(e => e.Address)
            .ToList();

        // Assert
        Assert.Empty(invalid);
        Assert.Equal(emails.Count, emails.Select(e => e.Address).Distinct().Count());
    }

    [Fact]
    public void BuildContacts_AllPhonesPassValidatorAndAreUnique()
    {
        // Arrange
        var validator = new PhoneDtoValidator();
        var phones = _contacts.SelectMany(c => c.Phones).ToList();

        // Act
        var invalid = phones
            .Where(p => !validator.Validate(new PhoneDto(p.Number, p.IsPrimary, p.Type)).IsValid)
            .Select(p => p.Number)
            .ToList();

        // Assert
        Assert.Empty(invalid);
        Assert.Equal(phones.Count, phones.Select(p => p.Number).Distinct().Count());
    }

    [Fact]
    public void BuildContacts_EachListHasExactlyOnePrimary()
    {
        // Arrange (contatos gerados no construtor)

        // Act
        var wrongEmails = _contacts.Where(c => c.Emails.Count > 0 && c.Emails.Count(e => e.IsPrimary) != 1);
        var wrongPhones = _contacts.Where(c => c.Phones.Count > 0 && c.Phones.Count(p => p.IsPrimary) != 1);

        // Assert
        Assert.Empty(wrongEmails);
        Assert.Empty(wrongPhones);
    }

    [Fact]
    public void BuildContacts_CoversSpreadsheetSearchCases()
    {
        // Arrange (contatos gerados no construtor)

        // Act
        var names = _contacts.Select(c => c.Name).ToList();
        var emails = _contacts.SelectMany(c => c.Emails).Select(e => e.Address).ToList();

        // Assert
        Assert.Contains("Gustavo Prevideli Zingra", names);                  // nome existente
        Assert.DoesNotContain("Kassio Rodrigues de Alcantara", names);       // nome inexistente
        Assert.Contains("contato.ficticio.callme@gmail.com", emails);        // e-mail existente / "@gmail"
        Assert.DoesNotContain("kassio.ronal@endevar.com.br", emails);        // e-mail inexistente
        Assert.True(names.Count(n => n.Contains("Souza")) >= 5);             // palavra-chave "Souza"
        Assert.True(_contacts.Count > 30);                                   // várias páginas (10 por página)
    }

    [Fact]
    public void BuildContacts_IsDeterministic()
    {
        // Arrange
        var other = DevelopmentSeeder.BuildContacts();

        // Act
        var first = _contacts.Select(c => c.Cpf + string.Join(",", c.Phones.Select(p => p.Number)));
        var second = other.Select(c => c.Cpf + string.Join(",", c.Phones.Select(p => p.Number)));

        // Assert: rodar de novo gera os mesmos dados, então o seed pula o que já foi incluído
        Assert.Equal(first, second);
    }
}
