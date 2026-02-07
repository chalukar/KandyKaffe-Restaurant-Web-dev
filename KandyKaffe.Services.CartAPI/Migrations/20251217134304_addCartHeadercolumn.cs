using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KandyKaffe.Services.CartAPI.Migrations
{
    /// <inheritdoc />
    public partial class addCartHeadercolumn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "CartHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChkDbSave",
                table: "CartHeaders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "ChkSameBillingAddress",
                table: "CartHeaders",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "CartHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedBy",
                table: "CartHeaders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "CartHeaders",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ZipCode",
                table: "CartHeaders",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Address",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "ChkDbSave",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "ChkSameBillingAddress",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "City",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "CartHeaders");

            migrationBuilder.DropColumn(
                name: "ZipCode",
                table: "CartHeaders");
        }
    }
}
