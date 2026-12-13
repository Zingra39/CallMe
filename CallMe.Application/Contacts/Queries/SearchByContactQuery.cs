using CallMe.Application.Contacts.Dtos;
using FluentValidation;
using MediatR;

namespace CallMe.Application.Contacts.Queries;

public record SearchByContactQuery(string Value, int Page = 1, int Length = 20)
    : IRequest<IReadOnlyList<ContactResponse>>;

public class SearchByContactQueryValidator : AbstractValidator<SearchByContactQuery>
{
    public SearchByContactQueryValidator()
    {
        RuleFor(x => x.Value).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1);
        RuleFor(x => x.Length).InclusiveBetween(1, 100);
    }
}

public class SearchByContactQueryHandler(IContactQueries queries)
    : IRequestHandler<SearchByContactQuery, IReadOnlyList<ContactResponse>>
{
    public Task<IReadOnlyList<ContactResponse>> Handle(SearchByContactQuery request, CancellationToken ct)
        => queries.SearchByContactAsync(request.Value, request.Page, request.Length, ct);
}