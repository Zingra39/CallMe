using AutoMapper;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddEmail;

public class AddEmailCommandHandler(
    IContactRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddEmailCommand, Guid>
{
    public async Task<Guid> Handle(AddEmailCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var email = mapper.Map<Email>(request.Data);

        var owner = await repository.GetEmailByAddressAsync(email.Address, ct);
        if (owner is not null)
            throw new ConflictException($"Contato já salvo para entidade {owner.Contact.Name}.");

        contact.AddEmail(email);
        repository.AddEmail(email);
        await unitOfWork.CommitAsync(ct);

        return email.Id;
    }
}
