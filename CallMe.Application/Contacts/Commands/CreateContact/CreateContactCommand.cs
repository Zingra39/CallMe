using MediatR;
using CallMe.Application.Contacts.Dtos;

namespace CallMe.Application.Contacts.Commands.CreateContact;

public record CreateContactCommand : IRequest<Guid>
{
    public string Name { get; init; } = string.Empty;
    public string Cpf { get; init; } = string.Empty;
    public AddressDto? Address { get; init; }
    public List<EmailDto> Emails { get; init; } = [];
    public List<PhoneDto> Phones { get; init; } = [];
}
