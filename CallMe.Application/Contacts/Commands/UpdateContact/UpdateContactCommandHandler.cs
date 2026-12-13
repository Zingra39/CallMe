using AutoMapper;
using CallMe.Application.Common;
using CallMe.Application.Common.Exceptions;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using MediatR;

namespace CallMe.Application.Contacts.Commands.UpdateContact;

public class UpdateContactCommandHandler(
    IContactRepository repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateContactCommand>
{
    public async Task Handle(UpdateContactCommand request, CancellationToken ct)
    {
        var contact = await repository.GetByIdAsync(request.Id, ct)
            ?? throw new NotFoundException($"Entidade {request.Id} não encontrada.");

        var cpf = Normalization.OnlyNumbers(request.Data.Cpf);
        var contactWithCpf = await repository.GetByCpfAsync(cpf, ct);
        if (contactWithCpf is not null && contactWithCpf.Id != contact.Id)
            throw new ConflictException($"CPF já cadastrado para a entidade {contactWithCpf.Name}.");

        contact.UpdatePersonalData(request.Data.Name, cpf);

        // Endereço ausente na requisição: mantém o atual
        if (request.Data.Address is not null)
            contact.SetAddress(mapper.Map<Address>(request.Data.Address));

        await unitOfWork.CommitAsync(ct);
    }
}
