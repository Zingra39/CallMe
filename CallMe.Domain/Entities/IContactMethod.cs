namespace CallMe.Domain.Entities;

/// <summary>
/// Meio de contato (e-mail ou telefone). Os dois seguem a mesma regra de "principal",
/// aplicada em <see cref="Contact"/>.
/// </summary>
public interface IContactMethod
{
    Guid Id { get; }
    bool IsPrimary { get; set; }
    DateTime CreatedAt { get; }
}
