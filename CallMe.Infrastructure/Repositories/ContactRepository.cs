using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using CallMe.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CallMe.Infrastructure.Repositories;

public class ContactRepository(AppDbContext context) : IContactRepository
{
    public void AddEmail(Email email)
        => context.Emails.Add(email);

    public async Task AddContactAsync(Contact contact, CancellationToken ct = default)
        => await context.Contacts.AddAsync(contact, ct);

    public void AddPhone(Phone phone)
        => context.Phones.Add(phone);

    public void BulkDelete(IEnumerable<Contact> contacts)
        => context.Contacts.RemoveRange(contacts);

    public void Delete(Contact contact)
        => context.Contacts.Remove(contact);

    public Task<List<Contact>> GetAllByIdAsync(IEnumerable<Guid> ids, CancellationToken ct = default)
        => context.Contacts.Where(e => ids.Contains(e.Id)).ToListAsync(ct);

    public Task<Contact?> GetByCpfAsync(string cpf, CancellationToken ct = default)
        => context.Contacts.FirstOrDefaultAsync(e => e.Cpf == cpf, ct);

    public Task<Contact?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => context.Contacts
                .Include(e => e.Emails)
                .Include(e => e.Phones)
                .Include(e => e.Address)
                .FirstOrDefaultAsync(e => e.Id == id, ct);
    
    public Task<Email?> GetEmailByAddressAsync(string address, CancellationToken ct = default)
        => context.Emails
            .Include(e => e.Contact)
            .FirstOrDefaultAsync(e => e.Address == address, ct);

    public Task<Phone?> GetPhoneByNumberAsync(string number, CancellationToken ct = default)
        => context.Phones
            .Include(t => t.Contact)
            .FirstOrDefaultAsync(t => t.Number == number, ct);

    public void RemoveEmail(Email email)
        => context.Emails.Remove(email);

    public void RemovePhone(Phone phone)
        => context.Phones.Remove(phone);
}
