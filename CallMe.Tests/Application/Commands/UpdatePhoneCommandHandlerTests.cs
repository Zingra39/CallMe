using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.UpdatePhone;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Enums;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class UpdatePhoneCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly UpdatePhoneCommandHandler _handler;

    public UpdatePhoneCommandHandlerTests() => _handler = new UpdatePhoneCommandHandler(_repository, _unitOfWork);

    [Fact]
    [Trait("TestCase", "Alterar contato do telefone para o mesmo que um existente")]
    public async Task Handle_ChangeToPhoneOfAnotherContact_ThrowsConflict()
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithPhone(TestData.ExistingPhone).Build();
        var contact = new ContactBuilder().WithPhone("1133334444").Build();
        var myPhone = contact.Phones.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetPhoneByNumberAsync(TestData.ExistingPhone, Arg.Any<CancellationToken>())
            .Returns(owner.Phones.First());
        var command = new UpdatePhoneCommand(contact.Id, myPhone.Id,
            new PhoneDto(TestData.ExistingPhone, false, ContactType.Personal));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("Contato já salvo para entidade Maria Souza.", error.Errors);
        Assert.Equal("1133334444", myPhone.Number);
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_KeepOwnPhone_DoesNotThrowConflict()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444").Build();
        var myPhone = contact.Phones.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetPhoneByNumberAsync("1133334444", Arg.Any<CancellationToken>()).Returns(myPhone);
        var command = new UpdatePhoneCommand(contact.Id, myPhone.Id,
            new PhoneDto("(11) 3333-4444", true, ContactType.Corporate));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.True(myPhone.IsPrimary);
        Assert.Equal(ContactType.Corporate, myPhone.Type);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }
}
