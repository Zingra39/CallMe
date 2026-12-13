using CallMe.Domain.Enums;

namespace CallMe.Application.Contacts.Dtos;

public record AddressDto(string? ZipCode, string? Country, string? City, string? Neighborhood, string? Street, int? Number);
public record EmailDto(string Address, bool IsPrimary, ContactType Type);
public record PhoneDto(string Number, bool IsPrimary, ContactType Type);
public record ContactDataDto(string Name, string Cpf, AddressDto? Address);