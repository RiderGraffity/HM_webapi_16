using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HM_webapi_7.Migrations
{
    /// <inheritdoc />
    public partial class UpdateProductEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ProductEntityId",
                table: "ProductImages",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ProductImages_ProductEntityId",
                table: "ProductImages",
                column: "ProductEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_ProductImages_Products_ProductEntityId",
                table: "ProductImages",
                column: "ProductEntityId",
                principalTable: "Products",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ProductImages_Products_ProductEntityId",
                table: "ProductImages");

            migrationBuilder.DropIndex(
                name: "IX_ProductImages_ProductEntityId",
                table: "ProductImages");

            migrationBuilder.DropColumn(
                name: "ProductEntityId",
                table: "ProductImages");
        }
    }
}
