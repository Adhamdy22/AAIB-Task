using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class new4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "707d67a1-bac5-4d66-977d-422a39353c83");

            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "BankCustomers",
                type: "nvarchar(14)",
                maxLength: 14,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(8)",
                oldMaxLength: 8);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "f7da99fb-6227-4434-923b-4ff25204cd6d", "a1fcd5e7-9729-4f87-a277-fad38e0232ae", "Admin", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "f7da99fb-6227-4434-923b-4ff25204cd6d");

            migrationBuilder.AlterColumn<string>(
                name: "NationalId",
                table: "BankCustomers",
                type: "nvarchar(8)",
                maxLength: 8,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(14)",
                oldMaxLength: 14);

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "707d67a1-bac5-4d66-977d-422a39353c83", "abf523bb-8ed2-44b1-a954-5b0fcb028041", "Admin", "admin" });
        }
    }
}
