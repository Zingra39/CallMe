using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.UpdatePhone;

public class UpdatePhoneCommandValidator : AbstractValidator<UpdatePhoneCommand>
{
    public UpdatePhoneCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new PhoneDtoValidator());
}
