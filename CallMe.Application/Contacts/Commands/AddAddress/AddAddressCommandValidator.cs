using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.AddAddress;

public class AddAddressCommandValidator : AbstractValidator<AddAddressCommand>
{
    public AddAddressCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new AddressDtoValidator());
}