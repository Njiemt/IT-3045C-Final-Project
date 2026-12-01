using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalProject.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddFavoriteMoviesAndSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "FavoriteMovies",
                columns: new[] { "MovieId", "Description", "MovieName", "PersonalRating", "ReleaseDate", "WatchDate" },
                values: new object[] { 2, "An insurance salesman unaware that his entire life is a 24/7 reality television show set inside a massive dome slowly uncovers the truth and fights to escape.", "The Truman Show", 10.0, new DateTime(1998, 6, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2016, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "FavoriteMovies",
                keyColumn: "MovieId",
                keyValue: 2);
        }
    }
}
