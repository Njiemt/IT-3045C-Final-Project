using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddITProjectsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ITProjects",
                columns: table => new
                {
                    ITProjectId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LearningObjectives = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Technologies = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IsCompleted = table.Column<bool>(type: "bit", nullable: false),
                    CompletionDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ITProjects", x => x.ITProjectId);
                });

            migrationBuilder.InsertData(
                table: "ITProjects",
                columns: new[] { "ITProjectId", "CompletionDate", "Description", "IsCompleted", "LearningObjectives", "Name", "Technologies" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "A personal website to showcase technical projects and experience.", true, "Practice responsive design, version control, and web deployment.", "Student Portfolio Website", "HTML, CSS, JavaScript" },
                    { 2, null, "A dashboard that monitors devices and network availability.", false, "Learn REST APIs, database integration, and application monitoring.", "Home Network Monitor", "C#, ASP.NET Core, SQL Server" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ITProjects");
        }
    }
}
