using CallMe.Application.Common;
using CallMe.Application.Contacts.Dtos;
using CallMe.Application.Contacts.Queries;
using Dapper;
using Npgsql;

namespace CallMe.Infrastructure.Queries;

public class ContactQueries(NpgsqlDataSource dataSource) : IContactQueries
{
    public async Task<ContactResponse?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);
        var result = await LoadAsync(conn, [id], ct);
        return result.FirstOrDefault();
    }

    public Task<IReadOnlyList<ContactResponse>> ListAsync(int page, int length, CancellationToken ct)
    {
        const string sql = """
            SELECT "Id" FROM contacts
            ORDER BY "Name", "Id"
            LIMIT @length OFFSET @offset
            """;

        return SearchAsync(sql, new { length, offset = (page - 1) * length }, ct);
    }

    public Task<IReadOnlyList<ContactResponse>> SearchByNameAsync(string name, int page, int length, CancellationToken ct)
    {
        const string sql = """
            SELECT "Id" FROM contacts
            WHERE "Name" ILIKE @term
            ORDER BY "Name", "Id"
            LIMIT @length OFFSET @offset
            """;

        return SearchAsync(sql, new { term = LikeTerm(name), length, offset = (page - 1) * length }, ct);
    }

    public Task<IReadOnlyList<ContactResponse>> SearchByContactAsync(string value, int page, int length, CancellationToken ct)
    {
        var digits = Normalization.OnlyNumbers(value);

        // Só busca em telefones se o termo tiver dígitos; senão '%%' traria todo mundo
        var phoneClause = digits.Length > 0
            ? """ OR EXISTS (SELECT 1 FROM phones p WHERE p."ContactId" = e."Id" AND p."Number" LIKE @digits)"""
            : string.Empty;

        var sql = $"""
            SELECT e."Id" FROM contacts e
            WHERE EXISTS (SELECT 1 FROM emails m WHERE m."ContactId" = e."Id" AND m."Address" ILIKE @term)
            {phoneClause}
            ORDER BY e."Name", e."Id"
            LIMIT @length OFFSET @offset
            """;

        return SearchAsync(sql, new
        {
            term = LikeTerm(value),
            digits = $"%{digits}%",
            length,
            offset = (page - 1) * length
        }, ct);
    }

    private async Task<IReadOnlyList<ContactResponse>> SearchAsync(string sqlIds, object parameters, CancellationToken ct)
    {
        await using var conn = await dataSource.OpenConnectionAsync(ct);

        var ids = (await conn.QueryAsync<Guid>(new CommandDefinition(sqlIds, parameters, cancellationToken: ct)))
            .ToArray();

        return await LoadAsync(conn, ids, ct);
    }

    private static async Task<IReadOnlyList<ContactResponse>> LoadAsync(
        NpgsqlConnection conn, Guid[] ids, CancellationToken ct)
    {
        if (ids.Length == 0)
            return [];

        const string sql = """
            SELECT "Id", "Cpf", "Name" FROM contacts WHERE "Id" = ANY(@ids) ORDER BY "Name", "Id";
            SELECT "Id", "ContactId", "Address", "IsPrimary", "Type", "CreatedAt" FROM emails WHERE "ContactId" = ANY(@ids);
            SELECT "Id", "ContactId", "Number", "IsPrimary", "Type", "CreatedAt" FROM phones WHERE "ContactId" = ANY(@ids);
            SELECT "Id", "ContactId", "ZipCode", "Country", "City", "Neighborhood", "Street", "Number" FROM addresses WHERE "ContactId" = ANY(@ids);
        """;

        using var multi = await conn.QueryMultipleAsync(new CommandDefinition(sql, new { ids }, cancellationToken: ct));

        var contacts = (await multi.ReadAsync<ContactRow>()).ToList();
        var emails = (await multi.ReadAsync<EmailRow>()).ToLookup(x => x.ContactId);
        var phones = (await multi.ReadAsync<PhoneRow>()).ToLookup(x => x.ContactId);
        var addresses = (await multi.ReadAsync<AddressRow>()).ToDictionary(x => x.ContactId);

        return contacts.Select(e => new ContactResponse(
            e.Id,
            e.Cpf,
            e.Name,
            addresses.TryGetValue(e.Id, out var end)
                ? new AddressResponse(end.Id, end.ZipCode, end.Country, end.City, end.Neighborhood, end.Street, end.Number)
                : null,
            emails[e.Id].OrderByDescending(x => x.IsPrimary).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id)
                .Select(x => new EmailResponse(x.Id, x.Address, x.IsPrimary, x.Type)).ToList(),
            phones[e.Id].OrderByDescending(x => x.IsPrimary).ThenBy(x => x.CreatedAt).ThenBy(x => x.Id)
                .Select(x => new PhoneResponse(x.Id, x.Number, x.IsPrimary, x.Type)).ToList()))
            .ToList();
    }

    // Escapa os curingas do LIKE: sem isso, o "_" de joao_silva@... casaria com qualquer caractere
    private static string LikeTerm(string value)
        => "%" + value.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_") + "%";

    private sealed class ContactRow
    {
        public Guid Id { get; set; }
        public string Cpf { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }

    private sealed class EmailRow
    {
        public Guid Id { get; set; }
        public Guid ContactId { get; set; }
        public string Address { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    private sealed class PhoneRow
    {
        public Guid Id { get; set; }
        public Guid ContactId { get; set; }
        public string Number { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public string Type { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }

    private sealed class AddressRow
    {
        public Guid Id { get; set; }
        public Guid ContactId { get; set; }
        public string? ZipCode { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public string? Neighborhood { get; set; }
        public string? Street { get; set; }
        public int? Number { get; set; }
    }
}