using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddMembersTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Members",
                columns: table => new
                {
                    MemberID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Birthdate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CollegeProgram = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    YearInProgram = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Members", x => x.MemberID);
                });

            migrationBuilder.InsertData(
                table: "Members",
                columns: new[] { "MemberID", "Birthdate", "CollegeProgram", "FullName", "YearInProgram" },
                values: new object[,]
                {
                    { 1, new DateTime(2007, 7, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "Information technology software dev", "Mohamed Njie", "2nd" },
                    { 2, new DateTime(2007, 5, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "BS Software Application Development, BSIT: Data Technologies", "Nadia Cowins", "2nd" },
                    { 3, new DateTime(2007, 7, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Software Application Development", "Hudson DeGrace", "Junior" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Members");
        }
    }
}
