using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdatePhone;

public record UpdatePhoneCommand(Guid ContactId, Guid PhoneId, PhoneDto Data) : IRequest;
