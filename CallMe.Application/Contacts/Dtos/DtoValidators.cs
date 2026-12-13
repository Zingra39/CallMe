using CallMe.Application.Common;
using FluentValidation;

namespace CallMe.Application.Contacts.Dtos;

public class AddressDtoValidator : AbstractValidator<AddressDto>
{
    public AddressDtoValidator()
    {
        RuleFor(x => x.ZipCode).Must(c => string.IsNullOrEmpty(c) || Normalization.OnlyNumbers(c).Length == 8).WithMessage("CEP deve ter 8 dígitos.");
        RuleFor(x => x.Country).MaximumLength(100);
        RuleFor(x => x.City).MaximumLength(100);
        RuleFor(x => x.Neighborhood).MaximumLength(150);
        RuleFor(x => x.Street).MaximumLength(255);
    }
}

public class EmailDtoValidator : AbstractValidator<EmailDto>
{
    public EmailDtoValidator()
    {
        RuleFor(e => e.Address)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(150)
            .Must(ContactFormat.IsValidEmail).WithMessage("E-mail inválido.");
        RuleFor(e => e.Type).IsInEnum();
    }
}

public class PhoneDtoValidator : AbstractValidator<PhoneDto>
{
    public PhoneDtoValidator()
    {
        // Letras são recusadas antes; só então o tamanho é conferido (uma mensagem por vez)
        RuleFor(t => t.Number)
            .Cascade(CascadeMode.Stop)
            .Must(ContactFormat.HasOnlyPhoneCharacters)
            .WithMessage("Telefone inválido: use apenas números (máscara com espaço, parênteses, hífen ou + é aceita).")
            .Must(n => Normalization.OnlyNumbers(n).Length is >= 10 and <= 13)
            .WithMessage("Telefone deve ter entre 10 e 13 dígitos (DDD incluso).");
        RuleFor(t => t.Type).IsInEnum();
    }
}

public class ContactDataDtoValidator : AbstractValidator<ContactDataDto>
{
    public ContactDataDtoValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Cpf).NotEmpty().Must(CpfValidator.IsValid).WithMessage("CPF inválido.");
        RuleFor(x => x.Address!).SetValidator(new AddressDtoValidator()).When(x => x.Address is not null);
    }
}