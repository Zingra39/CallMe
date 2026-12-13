using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.BulkDeleteContacts
{
    public class BulkDeleteContactsCommandHandler(IContactRepository repository, IUnitOfWork unitOfWork)
        : IRequestHandler<BulkDeleteContactsCommand, int>
    {
        public async Task<int> Handle(BulkDeleteContactsCommand request, CancellationToken ct)
        {
            var ids = request.Ids.Distinct().ToList();
            var contacts = await repository.GetAllByIdAsync(ids, ct);

            var notFound = ids.Except(contacts.Select(e => e.Id)).ToList();
            if (notFound.Count > 0)
                throw new NotFoundException(
                    $"Entidades não encontradas: {string.Join(", ", notFound)}. Nenhuma entidade foi excluída.");

            repository.BulkDelete(contacts);
            await unitOfWork.CommitAsync(ct);

            return contacts.Count;
        }
    }
}