using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CallMe.Infrastructure.Data.Migrations
{
    /// <summary>
    /// Renomeia tabelas, colunas, índices e constraints para inglês, preservando os dados.
    /// Também converte os valores do enum ContactType gravados como texto (Pessoal -> Personal etc.).
    /// </summary>
    public partial class RenameSchemaToEnglish : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Tabelas
            migrationBuilder.RenameTable(name: "entidades", newName: "contacts");
            migrationBuilder.RenameTable(name: "telefones", newName: "phones");
            migrationBuilder.RenameTable(name: "enderecos", newName: "addresses");

            // contacts
            migrationBuilder.RenameColumn(name: "Nome", table: "contacts", newName: "Name");

            // emails
            migrationBuilder.RenameColumn(name: "Contato", table: "emails", newName: "Address");
            migrationBuilder.RenameColumn(name: "Principal", table: "emails", newName: "IsPrimary");
            migrationBuilder.RenameColumn(name: "Tipo", table: "emails", newName: "Type");
            migrationBuilder.RenameColumn(name: "EntidadeId", table: "emails", newName: "ContactId");
            migrationBuilder.RenameColumn(name: "CriadoEm", table: "emails", newName: "CreatedAt");

            // phones
            migrationBuilder.RenameColumn(name: "Numero", table: "phones", newName: "Number");
            migrationBuilder.RenameColumn(name: "Principal", table: "phones", newName: "IsPrimary");
            migrationBuilder.RenameColumn(name: "Tipo", table: "phones", newName: "Type");
            migrationBuilder.RenameColumn(name: "EntidadeId", table: "phones", newName: "ContactId");
            migrationBuilder.RenameColumn(name: "CriadoEm", table: "phones", newName: "CreatedAt");

            // addresses
            migrationBuilder.RenameColumn(name: "Cep", table: "addresses", newName: "ZipCode");
            migrationBuilder.RenameColumn(name: "Pais", table: "addresses", newName: "Country");
            migrationBuilder.RenameColumn(name: "Cidade", table: "addresses", newName: "City");
            migrationBuilder.RenameColumn(name: "Bairro", table: "addresses", newName: "Neighborhood");
            migrationBuilder.RenameColumn(name: "Rua", table: "addresses", newName: "Street");
            migrationBuilder.RenameColumn(name: "Numero", table: "addresses", newName: "Number");
            migrationBuilder.RenameColumn(name: "EntidadeId", table: "addresses", newName: "ContactId");

            // Índices
            migrationBuilder.RenameIndex(name: "IX_entidades_Cpf", table: "contacts", newName: "IX_contacts_Cpf");
            migrationBuilder.RenameIndex(name: "IX_emails_Contato", table: "emails", newName: "IX_emails_Address");
            migrationBuilder.RenameIndex(name: "IX_emails_EntidadeId", table: "emails", newName: "IX_emails_ContactId");
            migrationBuilder.RenameIndex(name: "IX_telefones_Numero", table: "phones", newName: "IX_phones_Number");
            migrationBuilder.RenameIndex(name: "IX_telefones_EntidadeId", table: "phones", newName: "IX_phones_ContactId");
            migrationBuilder.RenameIndex(name: "IX_enderecos_EntidadeId", table: "addresses", newName: "IX_addresses_ContactId");

            // Chaves primárias e estrangeiras (o RenameTable não renomeia constraints)
            RenameConstraints(migrationBuilder, toEnglish: true);

            // Valores do enum gravados como texto
            ConvertContactType(migrationBuilder, "emails", toEnglish: true);
            ConvertContactType(migrationBuilder, "phones", toEnglish: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            ConvertContactType(migrationBuilder, "emails", toEnglish: false);
            ConvertContactType(migrationBuilder, "phones", toEnglish: false);

            RenameConstraints(migrationBuilder, toEnglish: false);

            migrationBuilder.RenameIndex(name: "IX_contacts_Cpf", table: "contacts", newName: "IX_entidades_Cpf");
            migrationBuilder.RenameIndex(name: "IX_emails_Address", table: "emails", newName: "IX_emails_Contato");
            migrationBuilder.RenameIndex(name: "IX_emails_ContactId", table: "emails", newName: "IX_emails_EntidadeId");
            migrationBuilder.RenameIndex(name: "IX_phones_Number", table: "phones", newName: "IX_telefones_Numero");
            migrationBuilder.RenameIndex(name: "IX_phones_ContactId", table: "phones", newName: "IX_telefones_EntidadeId");
            migrationBuilder.RenameIndex(name: "IX_addresses_ContactId", table: "addresses", newName: "IX_enderecos_EntidadeId");

            migrationBuilder.RenameColumn(name: "Name", table: "contacts", newName: "Nome");

            migrationBuilder.RenameColumn(name: "Address", table: "emails", newName: "Contato");
            migrationBuilder.RenameColumn(name: "IsPrimary", table: "emails", newName: "Principal");
            migrationBuilder.RenameColumn(name: "Type", table: "emails", newName: "Tipo");
            migrationBuilder.RenameColumn(name: "ContactId", table: "emails", newName: "EntidadeId");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "emails", newName: "CriadoEm");

            migrationBuilder.RenameColumn(name: "Number", table: "phones", newName: "Numero");
            migrationBuilder.RenameColumn(name: "IsPrimary", table: "phones", newName: "Principal");
            migrationBuilder.RenameColumn(name: "Type", table: "phones", newName: "Tipo");
            migrationBuilder.RenameColumn(name: "ContactId", table: "phones", newName: "EntidadeId");
            migrationBuilder.RenameColumn(name: "CreatedAt", table: "phones", newName: "CriadoEm");

            migrationBuilder.RenameColumn(name: "ZipCode", table: "addresses", newName: "Cep");
            migrationBuilder.RenameColumn(name: "Country", table: "addresses", newName: "Pais");
            migrationBuilder.RenameColumn(name: "City", table: "addresses", newName: "Cidade");
            migrationBuilder.RenameColumn(name: "Neighborhood", table: "addresses", newName: "Bairro");
            migrationBuilder.RenameColumn(name: "Street", table: "addresses", newName: "Rua");
            migrationBuilder.RenameColumn(name: "Number", table: "addresses", newName: "Numero");
            migrationBuilder.RenameColumn(name: "ContactId", table: "addresses", newName: "EntidadeId");

            migrationBuilder.RenameTable(name: "contacts", newName: "entidades");
            migrationBuilder.RenameTable(name: "phones", newName: "telefones");
            migrationBuilder.RenameTable(name: "addresses", newName: "enderecos");
        }

        // (tabela atual, nome em português, nome em inglês)
        private static readonly (string Table, string Portuguese, string English)[] Constraints =
        [
            ("contacts", "PK_entidades", "PK_contacts"),
            ("phones", "PK_telefones", "PK_phones"),
            ("addresses", "PK_enderecos", "PK_addresses"),
            ("emails", "FK_emails_entidades_EntidadeId", "FK_emails_contacts_ContactId"),
            ("phones", "FK_telefones_entidades_EntidadeId", "FK_phones_contacts_ContactId"),
            ("addresses", "FK_enderecos_entidades_EntidadeId", "FK_addresses_contacts_ContactId"),
        ];

        private static void RenameConstraints(MigrationBuilder migrationBuilder, bool toEnglish)
        {
            foreach (var (table, portuguese, english) in Constraints)
            {
                var (from, to) = toEnglish ? (portuguese, english) : (english, portuguese);
                migrationBuilder.Sql($"""ALTER TABLE "{table}" RENAME CONSTRAINT "{from}" TO "{to}";""");
            }
        }

        private static void ConvertContactType(MigrationBuilder migrationBuilder, string table, bool toEnglish)
        {
            const string column = "Type"; // nos dois sentidos roda enquanto a coluna se chama "Type"
            var pairs = new[] { ("Pessoal", "Personal"), ("Corporativo", "Corporate"), ("Outro", "Other") };

            foreach (var (portuguese, english) in pairs)
            {
                var (from, to) = toEnglish ? (portuguese, english) : (english, portuguese);
                migrationBuilder.Sql($"""UPDATE "{table}" SET "{column}" = '{to}' WHERE "{column}" = '{from}';""");
            }
        }
    }
}
