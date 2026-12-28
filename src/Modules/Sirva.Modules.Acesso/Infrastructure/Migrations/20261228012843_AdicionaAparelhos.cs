using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sirva.Modules.Acesso.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaAparelhos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aparelhos",
                schema: "acesso",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TokenHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RegistradoEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aparelhos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aparelhos_Unidades_UnidadeId",
                        column: x => x.UnidadeId,
                        principalSchema: "acesso",
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ConvitesAparelho",
                schema: "acesso",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UnidadeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NomeAparelho = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CodigoHash = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    ExpiraEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    UsadoEm = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ConvitesAparelho", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ConvitesAparelho_Unidades_UnidadeId",
                        column: x => x.UnidadeId,
                        principalSchema: "acesso",
                        principalTable: "Unidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aparelhos_TokenHash",
                schema: "acesso",
                table: "Aparelhos",
                column: "TokenHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Aparelhos_UnidadeId",
                schema: "acesso",
                table: "Aparelhos",
                column: "UnidadeId");

            migrationBuilder.CreateIndex(
                name: "IX_ConvitesAparelho_CodigoHash",
                schema: "acesso",
                table: "ConvitesAparelho",
                column: "CodigoHash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ConvitesAparelho_UnidadeId",
                schema: "acesso",
                table: "ConvitesAparelho",
                column: "UnidadeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aparelhos",
                schema: "acesso");

            migrationBuilder.DropTable(
                name: "ConvitesAparelho",
                schema: "acesso");
        }
    }
}
