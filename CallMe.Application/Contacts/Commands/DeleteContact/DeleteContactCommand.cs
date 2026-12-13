using MediatR;

namespace CallMe.Application.Contacts.Commands.DeleteContact;

public record DeleteContactCommand(Guid Id) : IRequest;
