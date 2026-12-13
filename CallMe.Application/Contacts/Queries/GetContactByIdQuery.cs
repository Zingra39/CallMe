using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Dtos;
using MediatR;

namespace CallMe.Application.Contacts.Queries;

public record GetContactByIdQuery(Guid Id) : IRequest<ContactResponse>;

public class GetContactByIdQueryHandler(IContactQueries queries)
    : IRequestHandler<GetContactByIdQuery, ContactResponse>
{
    public async Task<ContactResponse> Handle(GetContactByIdQuery request, CancellationToken ct)
        => await queries.GetByIdAsync(request.Id, ct)
           ?? throw new NotFoundException($"Entidade {request.Id} não encontrada.");
}