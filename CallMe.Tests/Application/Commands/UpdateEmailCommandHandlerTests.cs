using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.UpdateEmail;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Enums;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class UpdateEmailCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly UpdateEmailCommandHandler _handler;

    public UpdateEmailCommandHandlerTests() => _handler = new UpdateEmailCommandHandler(_repository, _unitOfWork);

    [Fact]
    [Trait("TestCase", "Alterar contato do email para o mesmo que um existente")]
    public async Task Handle_ChangeToEmailOfAnotherContact_ThrowsConflict()
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithEmail(TestData.ExistingEmail).Build();
        var contact = new ContactBuilder().WithEmail("meu@home.com").Build();
        var myEmail = contact.Emails.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetEmailByAddressAsync(TestData.ExistingEmail, Arg.Any<CancellationToken>())
            .Returns(owner.Emails.First());
        var command = new UpdateEmailCommand(contact.Id, myEmail.Id,
            new EmailDto(TestData.ExistingEmail, false, ContactType.Personal));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("Contato já salvo para entidade Maria Souza.", error.Errors);
        Assert.Equal("meu@home.com", myEmail.Address);
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KeepOwnEmail_DoesNotThrowConflict()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("meu@home.com").Build();
        var myEmail = contact.Emails.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetEmailByAddressAsync("meu@home.com", Arg.Any<CancellationToken>()).Returns(myEmail);
        var command = new UpdateEmailCommand(contact.Id, myEmail.Id,
            new EmailDto("meu@home.com", false, ContactType.Corporate));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal(ContactType.Corporate, myEmail.Type);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }
}
