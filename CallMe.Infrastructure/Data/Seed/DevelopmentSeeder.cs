using System.Globalization;
using System.Text;
using CallMe.Domain.Entities;
using CallMe.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CallMe.Infrastructure.Data.Seed;

/// <summary>
/// Dados fictícios para o ambiente de desenvolvimento (para o avaliador abrir o sistema já com contatos).
/// - Ligado por "Seed:Enabled" no appsettings.Development.json.
/// - Pode rodar várias vezes: contatos cujo CPF, e-mail ou telefone já existem no banco são pulados.
/// - Os dados são gerados sempre iguais (Random com semente fixa).
/// - E-mails fictícios usam domínios reservados para exemplo (example.com / example.org).
/// </summary>
public static class DevelopmentSeeder
{
    private sealed record Place(string ZipCode, string City, string Neighborhood, string Street, string AreaCode);

    private static readonly Place[] Places =
    [
        new("01310100", "São Paulo", "Bela Vista", "Av. Paulista", "11"),
        new("04538133", "São Paulo", "Itaim Bibi", "Av. Brigadeiro Faria Lima", "11"),
        new("13015100", "Campinas", "Centro", "Rua Barão de Jaguara", "19"),
        new("20040002", "Rio de Janeiro", "Centro", "Av. Rio Branco", "21"),
        new("22071000", "Rio de Janeiro", "Copacabana", "Av. Atlântica", "21"),
        new("30130010", "Belo Horizonte", "Centro", "Av. Afonso Pena", "31"),
        new("80020010", "Curitiba", "Centro", "Rua XV de Novembro", "41"),
        new("90010150", "Porto Alegre", "Centro Histórico", "Rua dos Andradas", "51"),
        new("40020000", "Salvador", "Comércio", "Av. Estados Unidos", "71"),
        new("50030230", "Recife", "Boa Vista", "Rua da Aurora", "81"),
        new("60060440", "Fortaleza", "Aldeota", "Av. Santos Dumont", "85"),
        new("70040010", "Brasília", "Asa Norte", "Setor Bancário Norte", "61"),
        new("88010400", "Florianópolis", "Centro", "Rua Felipe Schmidt", "48"),
        new("69005070", "Manaus", "Centro", "Av. Eduardo Ribeiro", "92"),
    ];

    // Vários "Souza" de propósito (caso "Buscar Nome por palavra chave" da planilha)
    private static readonly string[] Names =
    [
        "Ana Clara Souza", "Bruno Henrique Almeida", "Carla Fernanda Lima", "Daniel Souza Ribeiro",
        "Eduarda Martins Rocha", "Felipe Augusto Carvalho", "Gabriela Nunes Ferreira", "Henrique Souza Barbosa",
        "Isabela Cristina Gomes", "João Pedro Araújo", "Karina Lopes Mendes", "Lucas Gabriel Souza",
        "Mariana Teixeira Castro", "Nicolas Pereira Duarte", "Olívia Santos Moreira", "Paulo Roberto Cardoso",
        "Queila Azevedo Pinto", "Rafael Souza Monteiro", "Sabrina Freitas Correia", "Thiago Vieira Campos",
        "Ursula Machado Dias", "Vinícius Ramos Batista", "Wesley Cavalcanti Melo", "Xavier Antunes Prado",
        "Yasmin Rezende Farias", "Zeca Moura Tavares", "Beatriz Souza Fontes", "Caio Bezerra Leite",
        "Débora Siqueira Pires", "Enzo Matos Brandão", "Fernanda Rios Valente", "Gustavo Lima Peixoto",
        "Helena Borges Sampaio", "Igor Fonseca Queiroz", "Júlia Marques Toledo", "Leonardo Souza Viana",
        "Marina Coelho Andrade", "Otávio Neves Guimarães", "Patrícia Rangel Lacerda",
    ];

    private static readonly string[] Companies = ["acme", "globex", "initech", "umbrella", "stark"];

    public static async Task SeedDevelopmentDataAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DevelopmentSeeder));

        var pending = await context.Database.GetPendingMigrationsAsync(ct);
        if (pending.Any())
        {
            logger.LogWarning("Seed ignorado: há migrations pendentes ({Migrations}). Rode 'dotnet ef database update'.",
                string.Join(", ", pending));
            return;
        }

        var usedCpfs = (await context.Contacts.Select(c => c.Cpf).ToListAsync(ct)).ToHashSet();
        var usedEmails = (await context.Emails.Select(e => e.Address).ToListAsync(ct)).ToHashSet();
        var usedPhones = (await context.Phones.Select(p => p.Number).ToListAsync(ct)).ToHashSet();

        var added = 0;
        foreach (var contact in BuildContacts())
        {
            var conflict = usedCpfs.Contains(contact.Cpf)
                || contact.Emails.Any(e => usedEmails.Contains(e.Address))
                || contact.Phones.Any(p => usedPhones.Contains(p.Number));
            if (conflict)
                continue;

            usedCpfs.Add(contact.Cpf);
            usedEmails.UnionWith(contact.Emails.Select(e => e.Address));
            usedPhones.UnionWith(contact.Phones.Select(p => p.Number));

            context.Contacts.Add(contact);
            added++;
        }

        await context.SaveChangesAsync(ct);
        logger.LogInformation("Seed de desenvolvimento: {Added} contato(s) fictício(s) incluído(s).", added);
    }

    /// <summary>Monta os contatos em memória, usando os métodos do domínio (mesmas regras da API).</summary>
    public static List<Contact> BuildContacts()
    {
        var random = new Random(2026);
        var baseDate = new DateTime(2026, 1, 5, 9, 0, 0, DateTimeKind.Utc);
        var contacts = new List<Contact>();

        for (var i = 0; i < Names.Length; i++)
        {
            var name = Names[i];
            var place = Places[i % Places.Length];
            var slug = Slug(name);
            var created = baseDate.AddDays(i * 7);

            var contact = new Contact { Name = name, Cpf = GenerateCpf(random) };

            // Endereço: alguns contatos ficam sem, para mostrar que é opcional
            if (i % 7 != 3)
            {
                contact.SetAddress(new Address
                {
                    ZipCode = place.ZipCode,
                    Country = "Brasil",
                    City = place.City,
                    Neighborhood = place.Neighborhood,
                    Street = place.Street,
                    Number = random.Next(10, 3000),
                });
            }

            // E-mails: sempre um pessoal; alguns têm também o corporativo e/ou um terceiro
            var emails = new List<(string Address, ContactType Type)> { ($"{slug}@example.com", ContactType.Personal) };
            if (i % 3 == 0)
                emails.Add(($"{slug}@{Companies[i % Companies.Length]}.example.org", ContactType.Corporate));
            if (i % 8 == 2)
                emails.Add(($"{slug}.contato@example.net", ContactType.Other));

            // O principal nem sempre é o primeiro, para dar sentido ao teste "Deletar email principal"
            var primaryEmail = emails.Count > 1 && i % 2 == 0 ? 1 : 0;
            for (var e = 0; e < emails.Count; e++)
            {
                contact.AddEmail(new Email
                {
                    Address = emails[e].Address,
                    Type = emails[e].Type,
                    IsPrimary = e == primaryEmail,
                    CreatedAt = created.AddHours(e),
                });
            }

            // Telefones: alguns sem nenhum; outros com celular e fixo comercial
            if (i % 6 != 5)
            {
                contact.AddPhone(new Phone
                {
                    Number = $"{place.AreaCode}9{random.Next(10_000_000, 99_999_999)}",
                    Type = ContactType.Personal,
                    IsPrimary = true,
                    CreatedAt = created,
                });

                if (i % 4 == 1)
                {
                    contact.AddPhone(new Phone
                    {
                        Number = $"{place.AreaCode}3{random.Next(1_000_000, 9_999_999)}",
                        Type = ContactType.Corporate,
                        CreatedAt = created.AddHours(1),
                    });
                }
            }

            contacts.Add(contact);
        }

        contacts.Add(SpreadsheetContact(random, baseDate));
        return contacts;
    }

    /// <summary>
    /// Contato usado nos casos "Buscar por nome existente", "Buscar email existente" e "Buscar contato por
    /// palavra chave" (@gmail) do TestCases.xlsx, com os dados que a planilha informa.
    /// </summary>
    private static Contact SpreadsheetContact(Random random, DateTime baseDate)
    {
        var contact = new Contact { Name = "Gustavo Prevideli Zingra", Cpf = GenerateCpf(random) };
        contact.SetAddress(new Address
        {
            ZipCode = "01310100", Country = "Brasil", City = "São Paulo",
            Neighborhood = "Bela Vista", Street = "Av. Paulista", Number = 1000,
        });
        contact.AddEmail(new Email
        {
            Address = "contato.ficticio.callme@gmail.com", Type = ContactType.Personal, IsPrimary = true, CreatedAt = baseDate,
        });
        contact.AddPhone(new Phone
        {
            Number = "11987650000", Type = ContactType.Personal, IsPrimary = true, CreatedAt = baseDate,
        });
        return contact;
    }

    /// <summary>CPF válido (com dígitos verificadores corretos), gerado a partir do Random.</summary>
    public static string GenerateCpf(Random random)
    {
        int[] digits;
        do
        {
            digits = [.. Enumerable.Range(0, 9).Select(_ => random.Next(0, 10))];
        } while (digits.Distinct().Count() == 1);

        var first = CheckDigit(digits, 10);
        var second = CheckDigit([.. digits, first], 11);
        return string.Concat(digits) + first + second;

        static int CheckDigit(int[] numbers, int weight)
        {
            var sum = numbers.Select((n, index) => n * (weight - index)).Sum();
            var rest = sum % 11;
            return rest < 2 ? 0 : 11 - rest;
        }
    }

    /// <summary>"João Pedro Araújo" → "joao.araujo" (primeiro e último nome, sem acento).</summary>
    private static string Slug(string name)
    {
        var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var text = $"{parts[0]}.{parts[^1]}".ToLowerInvariant().Normalize(NormalizationForm.FormD);
        return string.Concat(text.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark));
    }
}
