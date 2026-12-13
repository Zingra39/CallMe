using CallMe.Application.Contacts.Dtos;
using FluentValidation;
using MediatR;

namespace CallMe.Application.Contacts.Queries;

public record SearchByNameQuery(string Name, int Page = 1, int Length = 20)
    : IRequest<IReadOnlyList<ContactResponse>>;

public class SearchByNameQueryValidator : AbstractValidator<SearchByNameQuery>
{
    public SearchByNameQueryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Length).InclusiveBetween(1, 100);
    }
}

public class SearchByNameQueryHandler(IContactQueries queries)
    : IRequestHandler<SearchByNameQuery, IReadOnlyList<ContactResponse>>
{
    public Task<IReadOnlyList<ContactResponse>> Handle(SearchByNameQuery request, CancellationToken ct)
        => queries.SearchByNameAsync(request.Name, request.Page, request.Length, ct);
}
