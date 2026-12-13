using CallMe.Application.Common.Exceptions;
using CallMe.Application.Contacts.Commands.DeleteContact;
using CallMe.Domain.Entities;
using CallMe.Domain.Interfaces;
using CallMe.Tests.Support;

namespace CallMe.Tests.Application.Commands;

/// <summary>
/// O handler só pede a exclusão do contato. Quem apaga e-mails, telefones e endereço junto
/// é o banco, pelo delete em cascata, verificado em <c>ContactConfigurationTests</c>.
/// </summary>
public class DeleteContactCommandHandlerTests
{
    private readonly IContactRepository _repository = Substitute.For<IContactRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly DeleteContactCommandHandler _handler;

    public DeleteContactCommandHandlerTests() => _handler = new DeleteContactCommandHandler(_repository, _unitOfWork);

    [Fact]
    [Trait("TestCase", "Deletar Entidade")]
    public async Task Handle_ExistingContact_DeletesAndSaves()
    {
        // Arrange
        var contact = new ContactBuilder()
            .WithEmail(TestData.ExistingEmail, isPrimary: true)
            .WithPhone(TestData.ExistingPhone, isPrimary: true)
            .Build();
        _repository.GetByIdAsync(contact.Id, Arg.Any<CancellationToken>()).Returns(contact);

        // Act
        await _handler.Handle(new DeleteContactCommand(contact.Id), CancellationToken.None);

        // Assert
        _repository.Received(1).Delete(contact);
        await _unitOfWork.Received(1).CommitAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_MissingContact_ThrowsNotFoundAndDeletesNothing()
    {
        // Arrange
        var command = new DeleteContactCommand(Guid.NewGuid());

        // Act
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
        _repository.DidNotReceive().Delete(Arg.Any<Contact>());
    }
}
