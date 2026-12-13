using MediatR;

namespace CallMe.Application.Contacts.Commands.DeletePhone;

public record DeletePhoneCommand(Guid ContactId, Guid PhoneId) : IRequest;
