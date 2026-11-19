using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddHobbiesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hobbies",
                columns: table => new
                {
                    HobbyId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    HoursPerWeek = table.Column<int>(type: "int", nullable: false),
                    YearsPracticing = table.Column<int>(type: "int", nullable: false),
                    IsIndoor = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hobbies", x => x.HobbyId);
                });

            migrationBuilder.InsertData(
                table: "Hobbies",
                columns: new[] { "HobbyId", "Category", "HoursPerWeek", "IsIndoor", "Name", "YearsPracticing" },
                values: new object[,]
                {
                    { 1, "Sports", 4, false, "Airsoft", 5 },
                    { 2, "Tech", 6, true, "3D Printing", 3 },
                    { 3, "Tech", 5, true, "Homelab", 2 },
                    { 4, "Entertainment", 8, true, "Gaming", 12 },
                    { 5, "Outdoors", 3, false, "Hiking", 4 },
                    { 6, "Food", 2, true, "Cooking", 6 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Hobbies");
        }
    }
}
