using CallMe.Application.Common;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdatePhone;

public class UpdatePhoneCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdatePhoneCommand>
{
    public async Task Handle(UpdatePhoneCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var phone = contact.FindPhone(request.PhoneId)
            ?? throw new NotFoundException($"Telefone {request.PhoneId} não encontrado na entidade {contact.Name}.");

        var number = Normalization.OnlyNumbers(request.Data.Number);
        var owner = await repository.GetPhoneByNumberAsync(number, ct);
        if (owner is not null && owner.Id != phone.Id)
            throw new ConflictException($"Contato já salvo para entidade {owner.Contact.Name}.");

        contact.UpdatePhone(phone, number, request.Data.IsPrimary, request.Data.Type);
        await unitOfWork.CommitAsync(ct);
    }
}
