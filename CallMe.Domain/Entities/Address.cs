namespace CallMe.Domain.Entities;

public class Address
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public string? ZipCode { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? Neighborhood { get; set; }
    public string? Street { get; set; }
    public int? Number { get; set; }

    public Guid ContactId { get; set; }
    public Contact? Contact { get; set; }

    /// <summary>Copia os campos do endereço (mantém Id e dono).</summary>
    public void CopyFrom(Address other)
    {
        ZipCode = other.ZipCode;
        Country = other.Country;
        City = other.City;
        Neighborhood = other.Neighborhood;
        Street = other.Street;
        Number = other.Number;
    }
}
