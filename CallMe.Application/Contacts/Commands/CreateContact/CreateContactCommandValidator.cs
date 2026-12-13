using CallMe.Application.Common;
using CallMe.Application.Contacts.Dtos;
using FluentValidation;

namespace CallMe.Application.Contacts.Commands.CreateContact;

public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Cpf).NotEmpty().Must(CpfValidator.IsValid).WithMessage("CPF inválido.");
        RuleFor(x => x.Address!).SetValidator(new AddressDtoValidator()).When(x => x.Address is not null);

        RuleForEach(x => x.Emails).SetValidator(new EmailDtoValidator());
        RuleFor(x => x.Emails)
            .Must(l => l.Count(e => e.IsPrimary) <= 1).WithMessage("Informe no máximo um e-mail principal.")
            .Must(l => l.Select(e => Normalization.Email(e.Address)).Distinct().Count() == l.Count).WithMessage("Há e-mails repetidos na requisição.");

        RuleForEach(x => x.Phones).SetValidator(new PhoneDtoValidator());
        RuleFor(x => x.Phones)
            .Must(l => l.Count(t => t.IsPrimary) <= 1).WithMessage("Informe no máximo um telefone principal.")
            .Must(l => l.Select(t => Normalization.OnlyNumbers(t.Number)).Distinct().Count() == l.Count).WithMessage("Há telefones repetidos na requisição.");
    }
}
