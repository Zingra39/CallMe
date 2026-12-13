using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddEmail;

public record AddEmailCommand(Guid ContactId, EmailDto Data) : IRequest<Guid>;
