using CallMe.Application.Contacts.Commands.AddAddress;
using CallMe.Application.Contacts.Commands.AddEmail;
using CallMe.Application.Contacts.Commands.AddPhone;
using CallMe.Application.Contacts.Commands.BulkDeleteContacts;
using CallMe.Application.Contacts.Commands.CreateContact;
using CallMe.Application.Contacts.Commands.DeleteContact;
using CallMe.Application.Contacts.Commands.DeleteEmail;
using CallMe.Application.Contacts.Commands.DeletePhone;
using CallMe.Application.Contacts.Commands.UpdateContact;
using CallMe.Application.Contacts.Commands.UpdateEmail;
using CallMe.Application.Contacts.Commands.UpdatePhone;
using CallMe.Application.Contacts.Dtos;
using CallMe.Application.Contacts.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CallMe.API.Controllers;

[ApiController]
[Route("api/contacts")]
public class ContactsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(CreateContactCommand command, CancellationToken ct)
    {
        var id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpGet]
    [ProducesResponseType<IReadOnlyList<ContactResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(
        [FromQuery] int page = 1, [FromQuery] int length = 20, CancellationToken ct = default)
        => Ok(await sender.Send(new ListContactsQuery(page, length), ct));

    [HttpGet("GetByName")]
    [ProducesResponseType<IReadOnlyList<ContactResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByName(
        [FromQuery] string name, [FromQuery] int page = 1, [FromQuery] int length = 20, CancellationToken ct = default)
        => Ok(await sender.Send(new SearchByNameQuery(name, page, length), ct));

    [HttpGet("GetByContact")]
    [ProducesResponseType<IReadOnlyList<ContactResponse>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByContact(
        [FromQuery] string value, [FromQuery] int page = 1, [FromQuery] int length = 20, CancellationToken ct = default)
        => Ok(await sender.Send(new SearchByContactQuery(value, page, length), ct));

    [HttpGet("{id:guid}")]
    [ProducesResponseType<ContactResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
        => Ok(await sender.Send(new GetContactByIdQuery(id), ct));

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, ContactDataDto data, CancellationToken ct)
    {
        await sender.Send(new UpdateContactCommand(id, data), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteContactCommand(id), ct);
        return NoContent();
    }

    [HttpDelete]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BulkDelete(BulkDeleteContactsCommand command, CancellationToken ct)
    {
        var deleted = await sender.Send(command, ct);
        return Ok(new { deleted });
    }

    [HttpPut("{id:guid}/address")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SetAddress(Guid id, AddressDto data, CancellationToken ct)
    {
        await sender.Send(new AddAddressCommand(id, data), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/emails")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddEmail(Guid id, EmailDto data, CancellationToken ct)
    {
        var emailId = await sender.Send(new AddEmailCommand(id, data), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id = emailId });
    }

    [HttpPut("{id:guid}/emails/{emailId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdateEmail(Guid id, Guid emailId, EmailDto data, CancellationToken ct)
    {
        await sender.Send(new UpdateEmailCommand(id, emailId, data), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}/emails/{emailId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteEmail(Guid id, Guid emailId, CancellationToken ct)
    {
        await sender.Send(new DeleteEmailCommand(id, emailId), ct);
        return NoContent();
    }

    [HttpPost("{id:guid}/phones")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> AddPhone(Guid id, PhoneDto data, CancellationToken ct)
    {
        var phoneId = await sender.Send(new AddPhoneCommand(id, data), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id = phoneId });
    }

    [HttpPut("{id:guid}/phones/{phoneId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> UpdatePhone(Guid id, Guid phoneId, PhoneDto data, CancellationToken ct)
    {
        await sender.Send(new UpdatePhoneCommand(id, phoneId, data), ct);
        return NoContent();
    }

    [HttpDelete("{id:guid}/phones/{phoneId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletePhone(Guid id, Guid phoneId, CancellationToken ct)
    {
        await sender.Send(new DeletePhoneCommand(id, phoneId), ct);
        return NoContent();
    }
}
