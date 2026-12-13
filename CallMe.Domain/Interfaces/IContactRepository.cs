using CallMe.Domain.Entities;

namespace CallMe.Domain.Interfaces;

public interface IContactRepository
{
    Task<Contact?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Contact?> GetByCpfAsync(string cpf, CancellationToken ct = default);
    Task<List<Contact>> GetAllByIdAsync(IEnumerable<Guid> ids, CancellationToken ct = default);
    Task AddContactAsync(Contact contact,  CancellationToken ct = default);
    void Delete(Contact contact);
    void BulkDelete(IEnumerable<Contact> contacts);
    Task<Email?> GetEmailByAddressAsync(string address, CancellationToken ct = default);
    Task<Phone?> GetPhoneByNumberAsync(string number, CancellationToken ct = default);
    void RemoveEmail(Email email);
    void RemovePhone(Phone phone);
    void AddEmail(Email email);
    void AddPhone(Phone phone);
}
