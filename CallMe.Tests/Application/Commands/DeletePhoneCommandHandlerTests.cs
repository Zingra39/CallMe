using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.DeletePhone;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class DeletePhoneCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly DeletePhoneCommandHandler _handler;

    public DeletePhoneCommandHandlerTests() => _handler = new DeletePhoneCommandHandler(_repository, _unitOfWork);

    [Fact]
    [Trait("TestCase", "Deletar telefone")]
    public async Task Handle_ContactPhone_RemovesAndSaves()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444").Build();
        var phone = contact.Phones.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new DeletePhoneCommand(contact.Id, phone.Id), CancellationToken.None);

        // Assert
        _repository.Received(1).RemovePhone(phone);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    [Trait("TestCase", "Deletar telefone principal")]
    public async Task Handle_PrimaryPhone_PromotesOldestRemaining()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithPhone("1133334444", isPrimary: true)
            .WithPhone("11988887777")   // mais antigo entre os que sobram
            .WithPhone("11977776666")
            .Build();
        var phones = contact.Phones.ToList();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new DeletePhoneCommand(contact.Id, phones[0].Id), CancellationToken.None);

        // Assert
        Assert.True(phones[1].IsPrimary);
        Assert.False(phones[2].IsPrimary);
        _repository.Received(1).RemovePhone(phones[0]);
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFound()
    {
        // Arrange
        var command = new DeletePhoneCommand(Guid.NewGuid(), Guid.NewGuid());

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
