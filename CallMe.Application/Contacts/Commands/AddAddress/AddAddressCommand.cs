using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddAddress;

public record AddAddressCommand(Guid ContactId, AddressDto Data) : IRequest;
