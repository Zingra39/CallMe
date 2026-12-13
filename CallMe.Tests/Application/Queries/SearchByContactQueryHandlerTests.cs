using CallMe.Application.Contacts.Dtos;
using CallMe.Application.Contacts.Queries;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Queries;

/// <summary>
/// Busca por contato (e-mail ou telefone). Assim como na busca por nome, a consulta ao banco
/// é mockada; a mensagem "Nenhum contato foi encontrado" é responsabilidade do front.
/// </summary>
public class SearchByContactQueryHandlerTests
{
    private readonly IContactQueries _queries = Substitute.For<IContactQueries>();
    private readonly SearchByContactQueryHandler _handler;

    public SearchByContactQueryHandlerTests() => _handler = new SearchByContactQueryHandler(_queries);

    private static ContactResponse WithEmail(string name, string email) =>
        new(Guid.NewGuid(), TestData.ValidCpf, name, null,
            [new EmailResponse(Guid.NewGuid(), email, true, "Personal")], []);

    private static ContactResponse WithPhone(string name, string number) =>
        new(Guid.NewGuid(), TestData.ValidCpf, name, null,
            [], [new PhoneResponse(Guid.NewGuid(), number, true, "Personal")]);

    private void QueryReturns(string term, params ContactResponse[] result) =>
        _queries.SearchByContactAsync(term, 1, 20, Arg.Any<CancellationToken>()).Returns(result);

    [Theory]
    [Trait("TestCase", "Buscar email inexistente pela opção de contato")]
    [Trait("TestCase", "Buscar telefone inexistente pela opção de contato")]
    [InlineData(TestData.MissingEmail)]
    [InlineData(TestData.MissingPhone)]
    public async Task Handle_MissingContact_ReturnsEmptyList(string term)
    {
        // Arrange
        QueryReturns(term);
        var query = new SearchByContactQuery(term);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    [Trait("TestCase", "Buscar email existente pela opção de contato")]
    public async Task Handle_ExistingEmail_ReturnsEmailOwner()
    {
        // Arrange
        QueryReturns(TestData.ExistingEmail, WithEmail(TestData.ExistingName, TestData.ExistingEmail));
        var query = new SearchByContactQuery(TestData.ExistingEmail);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var contact = Assert.Single(result);
        Assert.Equal(TestData.ExistingName, contact.Name);
        Assert.Contains(contact.Emails, e => e.Address == TestData.ExistingEmail);
    }

    [Fact]
    [Trait("TestCase", "Buscar telefone existente pela opção de contato")]
    public async Task Handle_ExistingPhone_ReturnsPhoneOwner()
    {
        // Arrange
        QueryReturns(TestData.ExistingPhone, WithPhone(TestData.ExistingName, TestData.ExistingPhone));
        var query = new SearchByContactQuery(TestData.ExistingPhone);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var contact = Assert.Single(result);
        Assert.Equal(TestData.ExistingName, contact.Name);
        Assert.Contains(contact.Phones, p => p.Number == TestData.ExistingPhone);
    }

    [Fact]
    [Trait("TestCase", "Buscar contato por palavra chave")]
    public async Task Handle_Keyword_ReturnsAllContactsWithMatchingEmail()
    {
        // Arrange
        ContactResponse[] found =
        [
            WithEmail("Ana Souza", "ana@gmail.com"),
            WithEmail("Bruno Lima", "bruno.lima@gmail.com"),
        ];
        QueryReturns(TestData.EmailKeyword, found);
        var query = new SearchByContactQuery(TestData.EmailKeyword);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.All(result, c => Assert.Contains(c.Emails, e => e.Address.Contains(TestData.EmailKeyword)));
    }
}
