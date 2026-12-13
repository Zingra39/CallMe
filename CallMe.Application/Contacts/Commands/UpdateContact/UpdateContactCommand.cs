using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdateContact;

public record UpdateContactCommand(Guid Id, ContactDataDto Data) : IRequest;
