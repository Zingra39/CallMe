namespace CallMe.Application.Contacts.Dtos;

public record AddressResponse(Guid Id, string? ZipCode, string? Country, string? City, string? Neighborhood, string? Street, int? Number);
public record EmailResponse(Guid Id, string Address, bool IsPrimary, string Type);
public record PhoneResponse(Guid Id, string Number, bool IsPrimary, string Type);


public record ContactResponse (
    Guid Id,
    string Cpf,
    string Name,
    AddressResponse? Address,
    IReadOnlyList<EmailResponse> Emails,
    IReadOnlyList<PhoneResponse> Phones
);
