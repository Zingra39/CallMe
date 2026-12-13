using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.DeleteEmail;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class DeleteEmailCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly DeleteEmailCommandHandler _handler;

    public DeleteEmailCommandHandlerTests() => _handler = new DeleteEmailCommandHandler(_repository, _unitOfWork);

    [Fact]
    [Trait("TestCase", "Deletar Email")]
    public async Task Handle_ContactEmail_RemovesAndSaves()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("remover@home.com").Build();
        var email = contact.Emails.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new DeleteEmailCommand(contact.Id, email.Id), CancellationToken.None);

        // Assert
        _repository.Received(1).RemoveEmail(email);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    [Trait("TestCase", "Deletar email principal")]
    public async Task Handle_PrimaryEmail_PromotesOldestRemaining()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithEmail("principal@home.com", isPrimary: true)
            .WithEmail("segundo@home.com")   // mais antigo entre os que sobram
            .WithEmail("terceiro@home.com")
            .Build();
        var emails = contact.Emails.ToList();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new DeleteEmailCommand(contact.Id, emails[0].Id), CancellationToken.None);

        // Assert
        Assert.True(emails[1].IsPrimary);
        Assert.False(emails[2].IsPrimary);
        _repository.Received(1).RemoveEmail(emails[0]);
    }

    [Fact]
    public async Task Handle_EmailFromAnotherContact_ThrowsNotFound()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("meu@home.com").Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        var act = () => _handler.Handle(new DeleteEmailCommand(contact.Id, Guid.NewGuid()), CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }
}
