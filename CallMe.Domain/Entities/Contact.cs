using CallMe.Domain.Enums;

namespace CallMe.Domain.Entities;

/// <summary>
/// Contato (pessoa com CPF). Concentra as regras de e-mails, telefones e endereço:
/// - no máximo um e-mail e um telefone principal;
/// - marcar um item como principal desmarca os outros;
/// - ao remover o principal, o item mais antigo restante vira principal.
/// </summary>
public class Contact
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Cpf { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    public Address? Address { get; set; }
    public ICollection<Email> Emails { get; private set; } = [];
    public ICollection<Phone> Phones { get; private set; } = [];

    // ---- Dados pessoais e endereço ----

    public void UpdatePersonalData(string name, string cpf)
    {
        Name = name;
        Cpf = cpf;
    }

    /// <summary>Cria o endereço, se ainda não houver, ou atualiza o atual com os dados recebidos.</summary>
    public void SetAddress(Address data)
    {
        if (Address is null)
        {
            data.ContactId = Id;
            Address = data;
        }
        else
        {
            Address.CopyFrom(data);
        }
    }

    // ---- E-mails ----

    public Email? FindEmail(Guid emailId) => Emails.FirstOrDefault(e => e.Id == emailId);

    public void AddEmail(Email email)
    {
        email.ContactId = Id;
        Add(Emails, email);
    }

    public void UpdateEmail(Email email, string address, bool isPrimary, ContactType type)
    {
        email.Address = address;
        email.Type = type;
        SetPrimary(Emails, email, isPrimary);
    }

    public void RemoveEmail(Email email) => Remove(Emails, email);

    // ---- Telefones ----

    public Phone? FindPhone(Guid phoneId) => Phones.FirstOrDefault(p => p.Id == phoneId);

    public void AddPhone(Phone phone)
    {
        phone.ContactId = Id;
        Add(Phones, phone);
    }

    public void UpdatePhone(Phone phone, string number, bool isPrimary, ContactType type)
    {
        phone.Number = number;
        phone.Type = type;
        SetPrimary(Phones, phone, isPrimary);
    }

    public void RemovePhone(Phone phone) => Remove(Phones, phone);

    // ---- Regra do principal (igual para e-mails e telefones) ----

    private static void Add<T>(ICollection<T> items, T item) where T : IContactMethod
    {
        if (item.IsPrimary)
            UnsetOthers(items, item);

        items.Add(item);
    }

    private static void SetPrimary<T>(ICollection<T> items, T item, bool isPrimary) where T : IContactMethod
    {
        item.IsPrimary = isPrimary;

        if (isPrimary)
            UnsetOthers(items, item);
    }

    private static void Remove<T>(ICollection<T> items, T item) where T : IContactMethod
    {
        items.Remove(item);

        if (!item.IsPrimary)
            return;

        var oldest = items
            .OrderBy(i => i.CreatedAt)
            .ThenBy(i => i.Id)
            .FirstOrDefault();

        if (oldest is not null)
            oldest.IsPrimary = true;
    }

    private static void UnsetOthers<T>(IEnumerable<T> items, T primary) where T : IContactMethod
    {
        foreach (var other in items.Where(i => i.Id != primary.Id))
            other.IsPrimary = false;
    }
}
