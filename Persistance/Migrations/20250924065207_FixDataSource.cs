using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Persistance.Migrations
{
    /// <inheritdoc />
    public partial class FixDataSource : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_DataSources_DataSourceSourceID",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_DataSources_SourceID",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_DataSources_DataSourceSourceID",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_DataSources_SourceID",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DataSources",
                table: "DataSources");

            migrationBuilder.RenameTable(
                name: "DataSources",
                newName: "data_sources");

            migrationBuilder.AddPrimaryKey(
                name: "PK_data_sources",
                table: "data_sources",
                column: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_data_sources_DataSourceSourceID",
                table: "Customers",
                column: "DataSourceSourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_data_sources_SourceID",
                table: "Customers",
                column: "SourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_data_sources_DataSourceSourceID",
                table: "Products",
                column: "DataSourceSourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_data_sources_SourceID",
                table: "Products",
                column: "SourceID",
                principalTable: "data_sources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Customers_data_sources_DataSourceSourceID",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Customers_data_sources_SourceID",
                table: "Customers");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_data_sources_DataSourceSourceID",
                table: "Products");

            migrationBuilder.DropForeignKey(
                name: "FK_Products_data_sources_SourceID",
                table: "Products");

            migrationBuilder.DropPrimaryKey(
                name: "PK_data_sources",
                table: "data_sources");

            migrationBuilder.RenameTable(
                name: "data_sources",
                newName: "DataSources");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DataSources",
                table: "DataSources",
                column: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_DataSources_DataSourceSourceID",
                table: "Customers",
                column: "DataSourceSourceID",
                principalTable: "DataSources",
                principalColumn: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Customers_DataSources_SourceID",
                table: "Customers",
                column: "SourceID",
                principalTable: "DataSources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Products_DataSources_DataSourceSourceID",
                table: "Products",
                column: "DataSourceSourceID",
                principalTable: "DataSources",
                principalColumn: "SourceID");

            migrationBuilder.AddForeignKey(
                name: "FK_Products_DataSources_SourceID",
                table: "Products",
                column: "SourceID",
                principalTable: "DataSources",
                principalColumn: "SourceID",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
