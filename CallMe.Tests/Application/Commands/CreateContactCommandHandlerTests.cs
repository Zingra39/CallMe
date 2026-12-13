using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.CreateContact;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class CreateContactCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly CreateContactCommandHandler _handler;

    public CreateContactCommandHandlerTests() =>
        _handler = new CreateContactCommandHandler(_repository, _unitOfWork, MapperFactory.Create());

    private static CreateContactCommand Command(List<EmailDto>? emails = null, List<PhoneDto>? phones = null) => new()
    {
        Name = "Ana Souza",
        Cpf = "529.982.247-25",
        Emails = emails ?? [],
        Phones = phones ?? [],
    };

    [Fact]
    public async Task Handle_NewContact_SavesNormalizedDataAndReturnsId()
    {
        // Arrange
        var command = Command(
            emails: [new EmailDto(" Ana@Home.com ", true, ContactType.Personal)],
            phones: [new PhoneDto("(11) 99999-8888", true, ContactType.Corporate)]);
        Contact? saved = null;
        await _repository.AddContactAsync(Arg.Do<Contact>(c => saved = c), Arg.Any<CancellationToken>());

        // Act
        var id = await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(saved);
        Assert.Equal(saved.Id, id);
        Assert.Equal(TestData.ValidCpf, saved.Cpf);
        Assert.Equal("ana@home.com", Assert.Single(saved.Emails).Address);
        Assert.Equal("11999998888", Assert.Single(saved.Phones).Number);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_CpfAlreadyRegistered_ThrowsConflict()
    {
        // Arrange
        var existing = new ContactBuilder("Maria Souza").Build();
        _repository.GetByCpfAsync(TestData.ValidCpf, Arg.Any<CancellationToken>()).Returns(existing);

        // Act
        var act = () => _handler.Handle(Command(), CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("CPF já cadastrado para a entidade Maria Souza", error.Errors);
        await _repository.DidNotReceive().AddContactAsync(Arg.Any<Contact>(), Arg.Any<CancellationToken>());
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_EmailOwnedByAnotherContact_ThrowsConflict()
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithEmail(TestData.ExistingEmail).Build();
        _repository.GetEmailByAddressAsync(TestData.ExistingEmail, Arg.Any<CancellationToken>())
            .Returns(owner.Emails.First());
        var command = Command(emails: [new EmailDto(TestData.ExistingEmail, true, ContactType.Personal)]);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains($"Contato já salvo para entidade Maria Souza: {TestData.ExistingEmail}", error.Errors);
    }

    [Fact]
    public async Task Handle_PhoneOwnedByAnotherContact_ThrowsConflict()
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza").WithPhone(TestData.ExistingPhone).Build();
        _repository.GetPhoneByNumberAsync(TestData.ExistingPhone, Arg.Any<CancellationToken>())
            .Returns(owner.Phones.First());
        var command = Command(phones: [new PhoneDto("(11) 99999-8888", true, ContactType.Personal)]);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains($"Contato já salvo para entidade Maria Souza: {TestData.ExistingPhone}", error.Errors);
    }

    [Fact]
    public async Task Handle_SeveralConflicts_ReportsAllAtOnce()
    {
        // Arrange
        var owner = new ContactBuilder("Maria Souza")
            .WithEmail(TestData.ExistingEmail)
            .WithPhone(TestData.ExistingPhone)
            .Build();
        _repository.GetByCpfAsync(TestData.ValidCpf, Arg.Any<CancellationToken>()).Returns(owner);
        _repository.GetEmailByAddressAsync(TestData.ExistingEmail, Arg.Any<CancellationToken>()).Returns(owner.Emails.First());
        _repository.GetPhoneByNumberAsync(TestData.ExistingPhone, Arg.Any<CancellationToken>()).Returns(owner.Phones.First());
        var command = Command(
            emails: [new EmailDto(TestData.ExistingEmail, true, ContactType.Personal)],
            phones: [new PhoneDto(TestData.ExistingPhone, true, ContactType.Personal)]);

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Equal(3, error.Errors.Count);
    }
}
