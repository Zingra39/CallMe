using CallMe.Domain.Enums;

namespace CallMe.Domain.Entities;

public class Email : IContactMethod
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string Address { get; set; } = string.Empty;
    public bool IsPrimary { get; set; }
    public ContactType Type { get; set; }

    public Guid ContactId { get; set; }
    public Contact? Contact { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}