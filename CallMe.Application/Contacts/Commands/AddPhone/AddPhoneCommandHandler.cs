using AutoMapper;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddPhone;

public class AddPhoneCommandHandler(
    IContactRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddPhoneCommand, Guid>
{
    public async Task<Guid> Handle(AddPhoneCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        var phone = mapper.Map<Phone>(request.Data);

        var owner = await repository.GetPhoneByNumberAsync(phone.Number, ct);
        if (owner is not null)
            throw new ConflictException($"Contato já salvo para entidade {owner.Contact.Name}.");

        contact.AddPhone(phone);
        repository.AddPhone(phone);
        await unitOfWork.CommitAsync(ct);

        return phone.Id;
    }
}
