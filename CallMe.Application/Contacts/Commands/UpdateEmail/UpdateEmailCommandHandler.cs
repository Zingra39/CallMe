using CallMe.Application.Common;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdateEmail;

public class UpdateEmailCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEmailCommand>
{
    public async Task Handle(UpdateEmailCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var email = contact.FindEmail(request.EmailId)
            ?? throw new NotFoundException($"E-mail {request.EmailId} não encontrado na entidade {contact.Name}.");

        var address = Normalization.Email(request.Data.Address);
        var owner = await repository.GetEmailByAddressAsync(address, ct);
        if (owner is not null && owner.Id != email.Id)
            throw new ConflictException($"Contato já salvo para entidade {owner.Contact.Name}.");

        contact.UpdateEmail(email, address, request.Data.IsPrimary, request.Data.Type);
        await unitOfWork.CommitAsync(ct);
    }
}
