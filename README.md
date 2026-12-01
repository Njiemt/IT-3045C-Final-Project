# IT-3045C Final Project – ASP.NET Web API

.NET 10 Web API · Entity Framework Core (Code First) · SQL Server LocalDB · Swagger

## Run it
1. Open `FinalProject.slnx` in Visual Studio 2022 17.13+ / 2026 (or `cd FinalProject.Api` and `dotnet run`).
2. Create the database: Package Manager Console -> `Update-Database`
   (CLI: `dotnet tool install -g dotnet-ef --version 10.0.15` then `dotnet ef database update`).
3. Swagger opens at `/swagger`.

## Tables / Controllers
| Table   | Controller          | Owner |
|---------|---------------------|-------|
| Hobbies | `HobbiesController` | Eisenmann |
| _(team member info – required table)_ | | |
| FavoriteMovies | `FavoriteMoviesController` | Cowins |
| ITProjects | `ITProjectsController` | Njie |

## Adding your table
1. Add your model in `Models/` (at least 5 columns, with a `[Key]` primary key).
2. Add a `DbSet<YourModel>` to `Data/AppDbContext.cs` (optionally seed data with `HasData`).
3. Add `Controllers/YourController.cs` with Create, Read, Update, Delete.
   Read takes a nullable `int? id` – if null or 0, return the first five rows (see `HobbiesController`).
4. Add a migration: `Add-Migration AddYourTable` then `Update-Database`.
5. Commit and push your own work so you have a commit on the repo.
