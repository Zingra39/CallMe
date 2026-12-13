using CallMe.Application.Contacts.Dtos;
using FluentValidation;
using MediatR;

namespace CallMe.Application.Contacts.Queries;

public record ListContactsQuery(int Page = 1, int Length = 20)
    : IRequest<IReadOnlyList<ContactResponse>>;

public class ListContactsQueryValidator : AbstractValidator<ListContactsQuery>
{
    public ListContactsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Length).InclusiveBetween(1, 100);
    }
}

public class ListContactsQueryHandler(IContactQueries queries)
    : IRequestHandler<ListContactsQuery, IReadOnlyList<ContactResponse>>
{
    public Task<IReadOnlyList<ContactResponse>> Handle(ListContactsQuery request, CancellationToken ct)
        => queries.ListAsync(request.Page, request.Length, ct);
}