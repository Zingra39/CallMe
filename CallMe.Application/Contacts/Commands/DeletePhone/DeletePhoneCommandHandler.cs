using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.DeletePhone;

public class DeletePhoneCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeletePhoneCommand>
{
    public async Task Handle(DeletePhoneCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var phone = contact.FindPhone(request.PhoneId)
            ?? throw new NotFoundException($"Telefone {request.PhoneId} não encontrado na entidade {contact.Name}.");

        contact.RemovePhone(phone);
        repository.RemovePhone(phone);
        await unitOfWork.CommitAsync(ct);
    }
}
