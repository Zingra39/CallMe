using CallMe.Domain.Entities;
using CallMe.Domain.Enums;

namespace CallMe.Tests.Support;

/// <summary>
/// Monta um <see cref="Contact"/> para os testes de forma legível:
/// <code>new ContactBuilder().WithEmail("a@b.com", isPrimary: true).Build()</code>
/// Cada e-mail/telefone recebe um <c>CreatedAt</c> crescente, na ordem em que foi adicionado.
/// </summary>
public class ContactBuilder
{
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly Contact _contact;
    private int _order;

    public ContactBuilder(string name = TestData.ExistingName)
    {
        _contact = new Contact { Name = name, Cpf = TestData.ValidCpf };
    }

    public ContactBuilder WithEmail(string address, bool isPrimary = false, ContactType type = ContactType.Personal)
    {
        _contact.Emails.Add(new Email
        {
            Address = address,
            IsPrimary = isPrimary,
            Type = type,
            ContactId = _contact.Id,
            Contact = _contact,
            CreatedAt = NextDate(),
        });
        return this;
    }

    public ContactBuilder WithPhone(string number, bool isPrimary = false, ContactType type = ContactType.Personal)
    {
        _contact.Phones.Add(new Phone
        {
            Number = number,
            IsPrimary = isPrimary,
            Type = type,
            ContactId = _contact.Id,
            Contact = _contact,
            CreatedAt = NextDate(),
        });
        return this;
    }

    public Contact Build() => _contact;

    private DateTime NextDate() => Start.AddMinutes(_order++);
}
