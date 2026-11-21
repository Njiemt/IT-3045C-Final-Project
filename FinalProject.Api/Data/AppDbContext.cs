using FinalProject.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalProject.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // One DbSet per team member's table. Add yours below.
        public DbSet<Hobby> Hobbies { get; set; }
        public DbSet<ITProject> ITProjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hobby>().HasData(
                new Hobby { HobbyId = 1, Name = "Airsoft", Category = "Sports", HoursPerWeek = 4, YearsPracticing = 5, IsIndoor = false },
                new Hobby { HobbyId = 2, Name = "3D Printing", Category = "Tech", HoursPerWeek = 6, YearsPracticing = 3, IsIndoor = true },
                new Hobby { HobbyId = 3, Name = "Homelab", Category = "Tech", HoursPerWeek = 5, YearsPracticing = 2, IsIndoor = true },
                new Hobby { HobbyId = 4, Name = "Gaming", Category = "Entertainment", HoursPerWeek = 8, YearsPracticing = 12, IsIndoor = true },
                new Hobby { HobbyId = 5, Name = "Hiking", Category = "Outdoors", HoursPerWeek = 3, YearsPracticing = 4, IsIndoor = false },
                new Hobby { HobbyId = 6, Name = "Cooking", Category = "Food", HoursPerWeek = 2, YearsPracticing = 6, IsIndoor = true }
            );

            modelBuilder.Entity<ITProject>().HasData(
                new ITProject
                {
                    ITProjectId = 1,
                    Name = "Student Portfolio Website",
                    Description = "A personal website to showcase technical projects and experience.",
                    LearningObjectives = "Practice responsive design, version control, and web deployment.",
                    Technologies = "HTML, CSS, JavaScript",
                    IsCompleted = true,
                    CompletionDate = new DateTime(2026, 1, 15)
                },
                new ITProject
                {
                    ITProjectId = 2,
                    Name = "Home Network Monitor",
                    Description = "A dashboard that monitors devices and network availability.",
                    LearningObjectives = "Learn REST APIs, database integration, and application monitoring.",
                    Technologies = "C#, ASP.NET Core, SQL Server",
                    IsCompleted = false,
                    CompletionDate = null
                });
        }
    }
}
