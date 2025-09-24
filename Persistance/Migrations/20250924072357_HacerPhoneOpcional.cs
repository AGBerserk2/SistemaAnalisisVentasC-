using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class HacerPhoneOpcional : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_data_sources_SourceID",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_data_sources_SourceID",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Products_SourceID",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Customers_SourceID",
                table: "Customers");

            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Phone",
                table: "Customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_SourceID",
                table: "Products",
                column: "SourceID");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_SourceID",
                table: "Customers",
                column: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_data_sources_SourceID",
                table: "Customers",
                column: "SourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_data_sources_SourceID",
                table: "Products",
                column: "SourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
