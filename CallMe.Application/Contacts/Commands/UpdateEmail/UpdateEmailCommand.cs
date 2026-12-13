using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdateEmail;

public record UpdateEmailCommand(Guid ContactId, Guid EmailId, EmailDto Data) : IRequest;
