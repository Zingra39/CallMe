using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.UpdateContact;

public class UpdateContactCommandValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactCommandValidator()
        => RuleFor(x => x.Data).NotNull().SetValidator(new ContactDataDtoValidator());
}
