using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.DeleteContact;

public class DeleteContactCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteContactCommand>
{
    public async Task Handle(DeleteContactCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Entidade {request.Id} não encontrada.");

        repository.Delete(contact);
        await unitOfWork.CommitAsync(ct);
    }
}
