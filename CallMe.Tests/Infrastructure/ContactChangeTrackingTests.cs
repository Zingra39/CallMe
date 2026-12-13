using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using CallMe.Infrastructure.Data;
using CallMe.Tests.Support;
using Microsoft.EntityFrameworkCore;

namespace CallMe.Tests.Infrastructure;

/// <summary>
/// Os métodos do domínio só mexem nas navegações de <see cref="Contact"/>. Estes testes confirmam que
/// o EF entende essas mudanças (o que vira INSERT/DELETE no SaveChanges), sem abrir conexão com o banco:
/// o contato é anexado como já existente e o change tracker é inspecionado.
/// </summary>
public class ContactChangeTrackingTests : IDisposable
{
    private readonly AppDbContext _context = new(
        new DbContextOptionsBuilder<AppDbContext>().UseNpgsql("Host=localhost;Database=model_only").Options);

    public void Dispose() => _context.Dispose();

    private Contact TrackedContact(Action<ContactBuilder>? setup = null)
    {
        var builder = new ContactBuilder();
        setup?.Invoke(builder);
        var contact = builder.Build();
        _context.Attach(contact); // simula um contato carregado do banco
        return contact;
    }

    [Fact]
    public void SetAddress_WithoutAddress_NewAddressIsInserted()
    {
        // Arrange
        var contact = TrackedContact();
        var address = new Address { ZipCode = "01310100" };

        // Act
        contact.SetAddress(address);
        _context.ChangeTracker.DetectChanges();

        // Assert
        Assert.Equal(EntityState.Added, _context.Entry(address).State);
    }

    [Fact]
    public void SetAddress_WithAddress_ExistingAddressIsUpdated()
    {
        // Arrange
        var contact = TrackedContact();
        var current = new Address { ZipCode = "01310100", Street = "Rua Antiga", ContactId = contact.Id };
        contact.Address = current;
        _context.Attach(current);

        // Act
        contact.SetAddress(new Address { ZipCode = "01310100", Street = "Rua Nova" });
        _context.ChangeTracker.DetectChanges();

        // Assert
        Assert.Equal(EntityState.Modified, _context.Entry(current).State);
        Assert.Single(_context.ChangeTracker.Entries<Address>());
    }

    [Fact]
    public void AddEmail_NewEmailIsInserted()
    {
        // Arrange
        var contact = TrackedContact();
        var email = new Email { Address = "novo@home.com", Type = ContactType.Personal };

        // Act
        contact.AddEmail(email);
        _context.ChangeTracker.DetectChanges();

        // Assert
        Assert.Equal(EntityState.Added, _context.Entry(email).State);
    }

    [Fact]
    public void RemovePhone_PrimaryPhone_IsDeletedAndOldestIsUpdated()
    {
        // Arrange
        var contact = TrackedContact(b => b
            .WithPhone("1133334444", isPrimary: true)
            .WithPhone("11988887777"));
        var phones = contact.Phones.ToList();

        // Act
        contact.RemovePhone(phones[0]);
        _context.ChangeTracker.DetectChanges();

        // Assert
        Assert.Equal(EntityState.Deleted, _context.Entry(phones[0]).State);
        Assert.Equal(EntityState.Modified, _context.Entry(phones[1]).State);
    }
}
