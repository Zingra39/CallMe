using CallMe.Application.Contacts.Dtos;
using CallMe.Application.Contacts.Queries;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Queries;

/// <summary>
/// A busca em si (ILIKE no PostgreSQL) fica em <see cref="IContactQueries"/>, que aqui é mockado.
/// Estes testes garantem que o handler repassa o termo e devolve o que a consulta encontrou.
/// A mensagem "nenhum contato encontrado" é exibida pelo front quando a lista vem vazia.
/// </summary>
public class SearchByNameQueryHandlerTests
{
    private readonly IContactQueries _queries = Substitute.For<IContactQueries>();
    private readonly SearchByNameQueryHandler _handler;

    public SearchByNameQueryHandlerTests() => _handler = new SearchByNameQueryHandler(_queries);

    private static ContactResponse Response(string name) =>
        new(Guid.NewGuid(), TestData.ValidCpf, name, null, [], []);

    [Fact]
    [Trait("TestCase", "Buscar por nome Inexistente")]
    public async Task Handle_MissingName_ReturnsEmptyList()
    {
        // Arrange
        _queries.SearchByNameAsync(TestData.MissingName, 1, 20, Arg.Any<CancellationToken>())
            .Returns([]);
        var query = new SearchByNameQuery(TestData.MissingName);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    [Trait("TestCase", "Buscar por nome existente")]
    public async Task Handle_ExistingName_ReturnsContactWithItsData()
    {
        // Arrange
        var expected = Response(TestData.ExistingName);
        _queries.SearchByNameAsync(TestData.ExistingName, 1, 20, Arg.Any<CancellationToken>())
            .Returns([expected]);
        var query = new SearchByNameQuery(TestData.ExistingName);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        var contact = Assert.Single(result);
        Assert.Equal(expected, contact);
        Assert.Equal(TestData.ExistingName, contact.Name);
    }

    [Fact]
    [Trait("TestCase", "Buscar Nome por palavra chave")]
    public async Task Handle_Keyword_ReturnsAllMatchingContacts()
    {
        // Arrange
        ContactResponse[] found = [Response("Ana Souza"), Response("Bruno de Souza Lima")];
        _queries.SearchByNameAsync(TestData.NameKeyword, 1, 20, Arg.Any<CancellationToken>())
            .Returns(found);
        var query = new SearchByNameQuery(TestData.NameKeyword);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.Equal(found, result);
        Assert.All(result, c => Assert.Contains(TestData.NameKeyword, c.Name));
    }
}
