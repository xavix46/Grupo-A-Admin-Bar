using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarAPI.Migrations
{
    /// <inheritdoc />
    public partial class AgregarOperacionAuditoria : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Operacion",
                table: "CambiosStock",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Operacion",
                table: "CambiosStock");
        }
    }
}
