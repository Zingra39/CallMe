using MediatR;

namespace CallMe.Application.Contacts.Commands.BulkDeleteContacts;

public record BulkDeleteContactsCommand(List<Guid> Ids) : IRequest<int>;