using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DbOperationsWithEfCore.Migrations
{
    /// <inheritdoc />
    public partial class amr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Currency",
                table: "CurrencyTypes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Currency",
                table: "CurrencyTypes",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "CurrencyTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Currency",
                value: 0);

            migrationBuilder.UpdateData(
                table: "CurrencyTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Currency",
                value: 0);

            migrationBuilder.UpdateData(
                table: "CurrencyTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Currency",
                value: 0);

            migrationBuilder.UpdateData(
                table: "CurrencyTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "Currency",
                value: 0);
        }
    }
}
