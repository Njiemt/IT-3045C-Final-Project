using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteMoviesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "FavoriteMovies",
                columns: table => new
                {
                    MovieId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MovieName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReleaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WatchDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PersonalRating = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteMovies", x => x.MovieId);
                });

            migrationBuilder.InsertData(
                table: "FavoriteMovies",
                columns: new[] { "MovieId", "Description", "MovieName", "PersonalRating", "ReleaseDate", "WatchDate" },
                values: new object[] { 1, "16-year-old Haymitch Abernathy lives in the impoverished District 12 with his family and girlfriend, Lenore Dove Baird. When the annual reaping falls on his birthday, Haymitch is selected to compete in the 50th Hunger Games.", "Hunger Games: Sunrise On the Reaping", 9.5, new DateTime(2026, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 11, 24, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteMovies");
        }
    }
}
