using FluentValidation;

namespace CallMe.Application.Contacts.Commands.BulkDeleteContacts;

public class BulkDeleteContactsCommandValidator : AbstractValidator<BulkDeleteContactsCommand>
{
    public BulkDeleteContactsCommandValidator()
    {
        RuleFor(x => x.Ids)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Informe ao menos um ID.")
            .Must(l => l.Count <= 100).WithMessage("Máximo de 100 IDs por requisição.")
            .Must(l => l.All(id => id != Guid.Empty)).WithMessage("Há IDs inválidos na lista.");
    }
}