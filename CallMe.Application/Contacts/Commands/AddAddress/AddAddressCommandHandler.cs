using AutoMapper;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.AddAddress;

public class AddAddressCommandHandler(
    IContactRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<AddAddressCommand>
{
    public async Task Handle(AddAddressCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.ContactId, ct)
            ?? throw new NotFoundException($"Entidade {request.ContactId} não encontrada.");

        // O EF passa a rastrear o endereço novo pela navegação do contato (já rastreado)
        contact.SetAddress(mapper.Map<Address>(request.Data));
        await unitOfWork.CommitAsync(ct);
    }
}
