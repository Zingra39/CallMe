using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.UpdateContact;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class UpdateContactCommandHandlerTests
{
    private const string OtherValidCpf = "11144477735";

    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly UpdateContactCommandHandler _handler;

    public UpdateContactCommandHandlerTests() =>
        _handler = new UpdateContactCommandHandler(_repository, _unitOfWork, MapperFactory.Create());

    private static AddressDto AddressDto(string street = "Av. Paulista") =>
        new("01310-100", "Brasil", "São Paulo", "Bela Vista", street, 1000);

    private Contact ExistingContact(Address? address = null)
    {
        var contact = new ContactBuilder().Build();
        contact.Address = address;
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);
        return contact;
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFound()
    {
        // Arrange
        var command = new UpdateContactCommand(Guid.NewGuid(), new ContactDataDto("Ana", TestData.ValidCpf, null));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task Handle_CpfOfAnotherContact_ThrowsConflict()
    {
        // Arrange
        var contact = ExistingContact();
        var other = new ContactBuilder("Maria Souza").Build();
        _repository.GetByCpfAsync(OtherValidCpf, Arg.Any<CancellationToken>()).Returns(other);
        var command = new UpdateContactCommand(contact.Id, new ContactDataDto("Ana", OtherValidCpf, null));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        var error = await Assert.ThrowsAsync<ConflictException>(act);
        Assert.Contains("CPF já cadastrado para a entidade Maria Souza.", error.Errors);
        await _unitOfWork.DidNotReceive().CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_OwnCpf_UpdatesNameAndCpf()
    {
        // Arrange
        var contact = ExistingContact();
        _repository.GetByCpfAsync(TestData.ValidCpf, Arg.Any<CancellationToken>()).Returns(contact);
        var command = new UpdateContactCommand(contact.Id, new ContactDataDto("Novo Nome", "529.982.247-25", null));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Equal("Novo Nome", contact.Name);
        Assert.Equal(TestData.ValidCpf, contact.Cpf);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ContactWithoutAddress_CreatesAddress()
    {
        // Arrange
        var contact = ExistingContact();
        var command = new UpdateContactCommand(contact.Id, new ContactDataDto("Ana", TestData.ValidCpf, AddressDto()));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.NotNull(contact.Address);
        Assert.Equal("01310100", contact.Address.ZipCode);
        Assert.Equal("Av. Paulista", contact.Address.Street);
    }

    [Fact]
    public async Task Handle_ContactWithAddress_UpdatesSameAddress()
    {
        // Arrange
        var current = new Address { ZipCode = "01310100", Street = "Rua Antiga" };
        var contact = ExistingContact(current);
        var command = new UpdateContactCommand(contact.Id, new ContactDataDto("Ana", TestData.ValidCpf, AddressDto("Rua Nova")));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Same(current, contact.Address);
        Assert.Equal("Rua Nova", current.Street);
    }

    [Fact]
    public async Task Handle_NullAddress_KeepsCurrentAddress()
    {
        // Arrange
        var current = new Address { ZipCode = "01310100", Street = "Av. Paulista" };
        var contact = ExistingContact(current);
        var command = new UpdateContactCommand(contact.Id, new ContactDataDto("Ana", TestData.ValidCpf, null));

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        Assert.Same(current, contact.Address);
        Assert.Equal("Av. Paulista", current.Street);
    }
}
