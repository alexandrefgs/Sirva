using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sirva.Modules.Acesso.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AdicionaBloqueioLogin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "BloqueadoAte",
                schema: "acesso",
                table: "Usuarios",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TentativasFalhas",
                schema: "acesso",
                table: "Usuarios",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BloqueadoAte",
                schema: "acesso",
                table: "Usuarios");

            migrationBuilder.DropColumn(
                name: "TentativasFalhas",
                schema: "acesso",
                table: "Usuarios");
        }
    }
}
