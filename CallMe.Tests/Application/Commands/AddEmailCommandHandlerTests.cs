using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.AddEmail;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class AddEmailCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly AddEmailCommandHandler _handler;

    public AddEmailCommandHandlerTests() =>
        _handler = new AddEmailCommandHandler(_repository, _unitOfWork, MapperFactory.Create());

    [Fact]
    [Trait("TestCase", "Inserir Emial com espaço no incio e final")]
    public async Task Handle_EmailWithSurroundingSpaces_SavesTrimmedEmail()
    {
        // Arrange
        var contact = new ContactBuilder().Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        var command = new AddEmailCommand(contact.Id, new EmailDto(" teste@home.com ", false, ContactType.Personal));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _repository.Received(1).AddEmail(Arg.Is<Email>(e => e.Address == "teste@home.com"));
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Theory]
    [Trait("TestCase", "Inserir email duplicado")]
    [Trait("TestCase", "Email duplicado, mas com tipos diferentes")]
    [InlineData(ContactType.Personal)]  // mesmo tipo do e-mail já cadastrado
    [InlineData(ContactType.Corporate)] // tipo diferente: continua sendo duplicado
    public async Task Handle_EmailOwnedByAnotherContact_ThrowsConflict(ContactType type)
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithEmail(TestData.ExistingEmail, type: ContactType.Personal).Build();
        var contact = new ContactBuilder().Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        _repository.GetEmailByAddressAsync(TestData.ExistingEmail, Arg.Any<CancellationToken>())
            .Returns(owner.Emails.First());
        var command = new AddEmailCommand(contact.Id, new EmailDto(TestData.ExistingEmail, false, type));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("Contato já salvo para entidade Maria Souza.", error.Errors);
        _repository.DidNotReceive().AddEmail(Arg.Any<Email>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    [Trait("TestCase", "Cadstrar um novo emial com principal")]
    public async Task Handle_NewPrimaryEmail_UnsetsPreviousPrimary()
    {
        // Arrange
        var contact = new ContactBuilder().WithEmail("antigo@home.com", isPrimary: true).Build();
        var previous = contact.Emails.First();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        var command = new AddEmailCommand(contact.Id, new EmailDto("novo@home.com", true, ContactType.Personal));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.False(previous.IsPrimary);
        _repository.Received(1).AddEmail(Arg.Is<Email>(e => e.Address == "novo@home.com" && e.IsPrimary));
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFound()
    {
        // Arrange
        var command = new AddEmailCommand(Guid.NewGuid(), new EmailDto("novo@home.com", false, ContactType.Personal));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
