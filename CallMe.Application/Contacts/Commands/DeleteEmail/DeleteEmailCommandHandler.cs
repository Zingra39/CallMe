using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.DeleteEmail;

public class DeleteEmailCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteEmailCommand>
{
    public async Task Handle(DeleteEmailCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var email = contact.FindEmail(request.EmailId)
            ?? throw new NotFoundException($"E-mail {request.EmailId} não encontrado na entidade {contact.Name}.");

        contact.RemoveEmail(email);
        repository.RemoveEmail(email);
        await unitOfWork.CommitAsync(ct);
    }
}
