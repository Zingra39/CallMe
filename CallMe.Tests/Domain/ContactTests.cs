using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using CallMe.Tests.Support;

namespace CallMe.Tests.Domain;

/// <summary>
/// Regras da entidade <see cref="Contact"/>: principal único por lista, promoção do mais antigo
/// ao remover o principal, e criação/atualização do endereço.
/// </summary>
public class ContactTests
{
    private static Email NewEmail(string address, bool isPrimary = false) =>
        new() { Address = address, IsPrimary = isPrimary, Type = ContactType.Personal };

    private static Phone NewPhone(string number, bool isPrimary = false) =>
        new() { Number = number, IsPrimary = isPrimary, Type = ContactType.Personal };

    // ---- E-mails ----

    [Fact]
    [Trait("TestCase", "Cadstrar um novo emial com principal")]
    public void AddEmail_NewPrimary_UnsetsPreviousPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("antigo@home.com", isPrimary: true).Build();
        var previous = contact.Emails.First();
        var email = NewEmail("novo@home.com", isPrimary: true);

        // Act
        contact.AddEmail(email);

        // Assert
        Assert.False(previous.IsPrimary);
        Assert.True(email.IsPrimary);
        Assert.Equal(contact.Id, email.ContactId);
        Assert.Contains(email, contact.Emails);
    }

    [Fact]
    public void AddEmail_NotPrimary_KeepsCurrentPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("principal@home.com", isPrimary: true).Build();
        var current = contact.Emails.First();

        // Act
        contact.AddEmail(NewEmail("outro@home.com"));

        // Assert
        Assert.True(current.IsPrimary);
        Assert.Single(contact.Emails, e => e.IsPrimary);
    }

    [Fact]
    public void UpdateEmail_MarkAsPrimary_UnsetsOthersAndUpdatesFields()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithEmail("principal@home.com", isPrimary: true)
            .WithEmail("outro@home.com")
            .Build();
        var emails = contact.Emails.ToList();

        // Act
        contact.UpdateEmail(emails[1], "novo@home.com", isPrimary: true, ContactType.Corporate);

        // Assert
        Assert.False(emails[0].IsPrimary);
        Assert.True(emails[1].IsPrimary);
        Assert.Equal("novo@home.com", emails[1].Address);
        Assert.Equal(ContactType.Corporate, emails[1].Type);
    }

    [Fact]
    [Trait("TestCase", "Deletar email principal")]
    public void RemoveEmail_Primary_PromotesOldestRemaining()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithEmail("principal@home.com", isPrimary: true)
            .WithEmail("antigo@home.com")
            .WithEmail("recente@home.com")
            .Build();
        var emails = contact.Emails.ToList();

        // Act
        contact.RemoveEmail(emails[0]);

        // Assert
        Assert.DoesNotContain(emails[0], contact.Emails);
        Assert.True(emails[1].IsPrimary);
        Assert.False(emails[2].IsPrimary);
    }

    [Fact]
    public void RemoveEmail_NotPrimary_ChangesNothingElse()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithEmail("principal@home.com", isPrimary: true)
            .WithEmail("outro@home.com")
            .Build();
        var emails = contact.Emails.ToList();

        // Act
        contact.RemoveEmail(emails[1]);

        // Assert
        Assert.True(emails[0].IsPrimary);
        Assert.Single(contact.Emails);
    }

    // ---- Telefones ----

    [Fact]
    [Trait("TestCase", "Cadstrar um novo telefone com principal")]
    public void AddPhone_NewPrimary_UnsetsPreviousPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444", isPrimary: true).Build();
        var previous = contact.Phones.First();
        var phone = NewPhone("11988887777", isPrimary: true);

        // Act
        contact.AddPhone(phone);

        // Assert
        Assert.False(previous.IsPrimary);
        Assert.True(phone.IsPrimary);
        Assert.Equal(contact.Id, phone.ContactId);
    }

    [Fact]
    public void UpdatePhone_UnmarkPrimary_LeavesNoPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444", isPrimary: true).Build();
        var phone = contact.Phones.First();

        // Act
        contact.UpdatePhone(phone, "1133334444", isPrimary: false, ContactType.Other);

        // Assert
        Assert.False(phone.IsPrimary);
        Assert.Equal(ContactType.Other, phone.Type);
    }

    [Fact]
    [Trait("TestCase", "Deletar telefone principal")]
    public void RemovePhone_Primary_PromotesOldestRemaining()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithPhone("1133334444", isPrimary: true)
            .WithPhone("11988887777")
            .WithPhone("11977776666")
            .Build();
        var phones = contact.Phones.ToList();

        // Act
        contact.RemovePhone(phones[0]);

        // Assert
        Assert.True(phones[1].IsPrimary);
        Assert.False(phones[2].IsPrimary);
    }

    [Fact]
    public void RemovePhone_OnlyPhone_LeavesEmptyList()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444", isPrimary: true).Build();

        // Act
        contact.RemovePhone(contact.Phones.First());

        // Assert
        Assert.Empty(contact.Phones);
    }

    // ---- Dados pessoais e endereço ----

    [Fact]
    public void UpdatePersonalData_ChangesNameAndCpf()
    {
        // Arrange
        var contact = new ContactBuilder().Build();

        // Act
        contact.UpdatePersonalData("Novo Nome", "11144477735");

        // Assert
        Assert.Equal("Novo Nome", contact.Name);
        Assert.Equal("11144477735", contact.Cpf);
    }

    [Fact]
    public void SetAddress_WithoutAddress_LinksNewAddress()
    {
        // Arrange
        var contact = new ContactBuilder().Build();
        var address = new Address { ZipCode = "01310100", Street = "Av. Paulista" };

        // Act
        contact.SetAddress(address);

        // Assert
        Assert.Same(address, contact.Address);
        Assert.Equal(contact.Id, address.ContactId);
    }

    [Fact]
    public void SetAddress_WithAddress_CopiesFieldsKeepingSameRecord()
    {
        // Arrange
        var contact = new ContactBuilder().Build();
        var current = new Address { ZipCode = "01310100", Street = "Rua Antiga" };
        contact.SetAddress(current);
        var currentId = current.Id;

        // Act
        contact.SetAddress(new Address { ZipCode = "20040002", Street = "Rua Nova", Number = 10 });

        // Assert
        Assert.Same(current, contact.Address);
        Assert.Equal(currentId, current.Id);
        Assert.Equal("20040002", current.ZipCode);
        Assert.Equal("Rua Nova", current.Street);
        Assert.Equal(10, current.Number);
    }
}
