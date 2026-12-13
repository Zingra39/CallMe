using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.AddEmail;

public class AddEmailCommandValidator : AbstractValidator<AddEmailCommand>
{
    public AddEmailCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new EmailDtoValidator());
}
