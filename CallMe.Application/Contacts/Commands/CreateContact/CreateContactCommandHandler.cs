using AutoMapper;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.CreateContact;

public class CreateContactCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<CreateContactCommand, Guid>
{
    public async Task<Guid> Handle(CreateContactCommand request, CancellationToken ct)
    {
        // Dados pessoais e endereço vêm do mapeamento; e-mails e telefones passam pelo domínio,
        // que aplica a regra do principal
        var contact = mapper.Map<Contact>(request);
        foreach (var email in request.Emails)
            contact.AddEmail(mapper.Map<Email>(email));
        foreach (var phone in request.Phones)
            contact.AddPhone(mapper.Map<Phone>(phone));

        var conflicts = new List<string>();

        var contactWithCpf = await repository.GetByCpfAsync(contact.Cpf, ct);
        if (contactWithCpf is not null)
            conflicts.Add($"CPF já cadastrado para a entidade {contactWithCpf.Name}");

        foreach (var email in contact.Emails)
        {
            var existing = await repository.GetEmailByAddressAsync(email.Address, ct);
            if (existing is not null)
                conflicts.Add($"Contato já salvo para entidade {existing.Contact.Name}: {email.Address}");
        }

        foreach (var phone in contact.Phones)
        {
            var existing = await repository.GetPhoneByNumberAsync(phone.Number, ct);
            if (existing is not null)
                conflicts.Add($"Contato já salvo para entidade {existing.Contact.Name}: {phone.Number}");
        }

        if (conflicts.Count > 0)
            throw new ConflictException(conflicts);

        await repository.AddContactAsync(contact, ct);
        await unitOfWork.CommitAsync(ct);

        return contact.Id;
    }
}
