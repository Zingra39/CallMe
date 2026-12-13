using MediatR;

namespace CallMe.Application.Contacts.Commands.DeleteEmail;

public record DeleteEmailCommand(Guid ContactId, Guid EmailId) : IRequest;
