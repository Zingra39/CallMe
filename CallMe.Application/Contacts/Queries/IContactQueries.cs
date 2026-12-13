using CallMe.Application.Contacts.Dtos;

namespace CallMe.Application.Contacts.Queries;

public interface IContactQueries
{
    Task<ContactResponse?> GetByIdAsync(Guid id, CancellationToken ct);
    Task<IReadOnlyList<ContactResponse>> ListAsync(int page, int length, CancellationToken ct);
    Task<IReadOnlyList<ContactResponse>> SearchByNameAsync(string name, int page, int length, CancellationToken ct);
    Task<IReadOnlyList<ContactResponse>> SearchByContactAsync(string value, int page, int length, CancellationToken ct);
}
