using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.AddAddress;
using CallMe.Application.Contacts.Dtos;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

public class AddAddressCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly AddAddressCommandHandler _handler;

    public AddAddressCommandHandlerTests() =>
        _handler = new AddAddressCommandHandler(_repository, _unitOfWork, MapperFactory.Create());

    private static AddressDto Dto(string street) => new("01310-100", "Brasil", "São Paulo", "Bela Vista", street, 1000);

    [Fact]
    public async Task Handle_ContactWithoutAddress_SetsNewAddress()
    {
        // Arrange
        var contact = new ContactBuilder().Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new AddAddressCommand(contact.Id, Dto("Av. Paulista")), CancellationToken.None);

        // Assert
        Assert.NotNull(contact.Address);
        Assert.Equal("01310100", contact.Address.ZipCode);
        Assert.Equal(contact.Id, contact.Address.ContactId);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ContactWithAddress_UpdatesSameAddress()
    {
        // Arrange
        var contact = new ContactBuilder().Build();
        var current = new Address { Street = "Rua Antiga", ContactId = contact.Id };
        contact.Address = current;
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new AddAddressCommand(contact.Id, Dto("Rua Nova")), CancellationToken.None);

        // Assert
        Assert.Same(current, contact.Address);
        Assert.Equal("Rua Nova", current.Street);
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFound()
    {
        // Arrange
        var command = new AddAddressCommand(Guid.NewGuid(), Dto("Av. Paulista"));

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
