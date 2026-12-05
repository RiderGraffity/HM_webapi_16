using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HM_webapi_7.Migrations
{
    public partial class AddEmailConfirmation : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "EmailConfirmationCodeExpiresAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "EmailConfirmationCodeHash",
                table: "Users",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "EmailConfirmationFailedAttempts",
                table: "Users",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "EmailConfirmationLastSentAt",
                table: "Users",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsEmailConfirmed",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(name: "Email", table: "Users");
            migrationBuilder.DropColumn(name: "EmailConfirmationCodeExpiresAt", table: "Users");
            migrationBuilder.DropColumn(name: "EmailConfirmationCodeHash", table: "Users");
            migrationBuilder.DropColumn(name: "EmailConfirmationFailedAttempts", table: "Users");
            migrationBuilder.DropColumn(name: "EmailConfirmationLastSentAt", table: "Users");
            migrationBuilder.DropColumn(name: "IsEmailConfirmed", table: "Users");
        }
    }
}
