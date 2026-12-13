using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.BulkDeleteContacts;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class BulkDeleteContactsCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly BulkDeleteContactsCommandHandler _handler;

    public BulkDeleteContactsCommandHandlerTests() => _handler = new BulkDeleteContactsCommandHandler(_repository, _unitOfWork);

    private void RepositoryFinds(params Contact[] contacts) =>
        _repository.GetAllByIdAsync(Arg.Any<IEnumerable<Guid>>(), Arg.Any<CancellationToken>()).Returns([.. contacts]);

    [Fact]
    public async Task Handle_AllIdsExist_DeletesAllAndReturnsCount()
    {
        // Arrange
        var first = new ContactBuilder("Ana").Build();
        var second = new ContactBuilder("Bruno").Build();
        RepositoryFinds(first, second);
        var command = new BulkDeleteContactsCommand([first.Id, second.Id]);

        // Act
        var deleted = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(2, deleted);
        _repository.Received(1).BulkDelete(Arg.Is<IEnumerable<Contact>>(c => c.Count() == 2));
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_OneIdMissing_DeletesNothing()
    {
        // Arrange
        var existing = new ContactBuilder("Ana").Build();
        var missingId = Guid.NewGuid();
        RepositoryFinds(existing);
        var command = new BulkDeleteContactsCommand([existing.Id, missingId]);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<NotFoundException>(act);
        Assert.Contains(missingId.ToString(), error.Message);
        _repository.DidNotReceive().BulkDelete(Arg.Any<IEnumerable<Contact>>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_RepeatedIds_AreCountedOnce()
    {
        // Arrange
        var contact = new ContactBuilder("Ana").Build();
        RepositoryFinds(contact);
        var command = new BulkDeleteContactsCommand([contact.Id, contact.Id]);

        // Act
        var deleted = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(1, deleted);
        await _repository.Received(1).GetAllByIdAsync(
            Arg.Is<IEnumerable<Guid>>(ids => ids.Count() == 1), Arg.Any<CancellationToken>());
    }
}
