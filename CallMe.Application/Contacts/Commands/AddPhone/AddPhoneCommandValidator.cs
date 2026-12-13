using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.AddPhone;

public class AddPhoneCommandValidator : AbstractValidator<AddPhoneCommand>
{
    public AddPhoneCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new PhoneDtoValidator());
}
