using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KandyKaffe.Services.CartAPI.Migrations
{
    /// <inheritdoc />
    public partial class addCartHeadercolumnCreatedOnandModifiedOn : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CreatedBy",
                table: "CartHeaders",
                newName: "ModifiedOn");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedOn",
                table: "CartHeaders",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedOn",
                table: "CartHeaders");

            migrationBuilder.RenameColumn(
                name: "ModifiedOn",
                table: "CartHeaders",
                newName: "CreatedBy");
        }
    }
}
