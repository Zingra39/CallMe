using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.AddPhone;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class AddPhoneCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly AddPhoneCommandHandler _handler;

    public AddPhoneCommandHandlerTests() =>
        _handler = new AddPhoneCommandHandler(_repository, _unitOfWork, MapperFactory.Create());

    [Theory]
    [Trait("TestCase", "Inserir telefone duplicado")]
    [Trait("TestCase", "Inserir Telefone duplicado, mas com tipo diferente")]
    [InlineData(ContactType.Personal)]
    [InlineData(ContactType.Corporate)]
    public async Task Handle_PhoneOwnedByAnotherContact_ThrowsConflict(ContactType type)
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithPhone(TestData.ExistingPhone, type: ContactType.Personal).Build();
        var contact = new ContactBuilder().Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetPhoneByNumberAsync(TestData.ExistingPhone, Arg.Any<CancellationToken>())
            .Returns(owner.Phones.First());
        var command = new AddPhoneCommand(contact.Id, new PhoneDto("(11) 99999-8888", false, type));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("Contato já salvo para entidade Maria Souza.", error.Errors);
        _repository.DidNotReceive().AddPhone(Arg.Any<Phone>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    [Trait("TestCase", "Cadstrar um novo telefone com principal")]
    public async Task Handle_NewPrimaryPhone_UnsetsPreviousPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithPhone("1133334444", isPrimary: true).Build();
        var previous = contact.Phones.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        var command = new AddPhoneCommand(contact.Id, new PhoneDto("11988887777", true, ContactType.Personal));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(previous.IsPrimary);
        _repository.Received(1).AddPhone(Arg.Is<Phone>(p => p.Number == "11988887777" && p.IsPrimary));
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFound()
    {
        // Arrange
        var command = new AddPhoneCommand(Guid.NewGuid(), new PhoneDto("11988887777", false, ContactType.Personal));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
