using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddPhone;

public record AddPhoneCommand(Guid ContactId, PhoneDto Data) : IRequest<Guid>;
