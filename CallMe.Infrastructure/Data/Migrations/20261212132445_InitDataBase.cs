using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CallMe.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitDataBase : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "entidades",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Cpf = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: false),
                    Nome = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_entidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "emails",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Contato = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Principal = table.Column<bool>(type: "boolean", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EntidadeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_emails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_emails_entidades_EntidadeId",
                        column: x => x.EntidadeId,
                        principalTable: "entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "enderecos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Cep = table.Column<string>(type: "character varying(8)", maxLength: 8, nullable: false),
                    Pais = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Bairro = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Rua = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Numero = table.Column<int>(type: "integer", nullable: true),
                    EntidadeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_enderecos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_enderecos_entidades_EntidadeId",
                        column: x => x.EntidadeId,
                        principalTable: "entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "telefones",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Numero = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Principal = table.Column<bool>(type: "boolean", nullable: false),
                    Tipo = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EntidadeId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_telefones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_telefones_entidades_EntidadeId",
                        column: x => x.EntidadeId,
                        principalTable: "entidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_emails_Contato",
                table: "emails",
                column: "Contato",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_emails_EntidadeId",
                table: "emails",
                column: "EntidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_enderecos_EntidadeId",
                table: "enderecos",
                column: "EntidadeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_entidades_Cpf",
                table: "entidades",
                column: "Cpf",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_telefones_EntidadeId",
                table: "telefones",
                column: "EntidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_telefones_Numero",
                table: "telefones",
                column: "Numero",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emails");

            migrationBuilder.DropTable(
                name: "enderecos");

            migrationBuilder.DropTable(
                name: "telefones");

            migrationBuilder.DropTable(
                name: "entidades");
        }
    }
}
