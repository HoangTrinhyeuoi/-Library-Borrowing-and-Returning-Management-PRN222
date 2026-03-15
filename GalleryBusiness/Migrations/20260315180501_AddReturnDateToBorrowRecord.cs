using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GalleryBusiness.Migrations
{
    /// <inheritdoc />
    public partial class AddReturnDateToBorrowRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "ReturnDate",
                table: "BorrowRecords",
                type: "TEXT",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReturnDate",
                table: "BorrowRecords");
        }
    }
}
