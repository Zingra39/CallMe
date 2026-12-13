using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.UpdateEmail;

public class UpdateEmailCommandValidator : AbstractValidator<UpdateEmailCommand>
{
    public UpdateEmailCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new EmailDtoValidator());
}
