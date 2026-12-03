using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddEisenmannMember : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberID", "Birthdate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[] { 4, new DateTime(2006, 7, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), "BSIT: Software Application Development", "Alex Eisenmann", "3rd" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Members",
                keyColumn: "MemberID",
                keyValue: 4);
        }
    }
}
