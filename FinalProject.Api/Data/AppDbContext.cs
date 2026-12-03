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
        public DbSet<FavoriteMovie> FavoriteMovies { get; set; }
        public DbSet<Members> Members { get; set; }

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

            modelBuilder.Entity<FavoriteMovie>().HasData(
                new FavoriteMovie
                {
                    MovieId = 1,
                    MovieName = "Hunger Games: Sunrise On the Reaping",
                    ReleaseDate = new DateTime(2026, 11, 20),
                    WatchDate = new DateTime(2026, 11, 24),
                    Description = "16-year-old Haymitch Abernathy lives in the impoverished District 12 with his family and girlfriend, Lenore Dove Baird. When the annual reaping falls on his birthday, Haymitch is selected to compete in the 50th Hunger Games.",
                    PersonalRating = 9.5
                },

                new FavoriteMovie
                {
                    MovieId = 2,
                    MovieName = "The Truman Show",
                    ReleaseDate = new DateTime(1998, 6, 5),
                    WatchDate = new DateTime(2016, 4, 1),
                    Description = "An insurance salesman unaware that his entire life is a 24/7 reality television show set inside a massive dome slowly uncovers the truth and fights to escape.",
                    PersonalRating = 10.0
                }
            );

            modelBuilder.Entity<Members>().HasData(
                new Members
                {
                    MemberID = 1,
                    FullName = "Mohamed Njie",
                    Birthdate = new DateTime(2007, 7, 2),
                    CollegeProgram = "Information technology software dev",
                    YearInProgram = "2nd"
                },

                new Members
                {
                    MemberID = 2,
                    FullName = "Nadia Cowins",
                    Birthdate = new DateTime(2007, 5, 6),
                    CollegeProgram = "BS Software Application Development, BSIT: Data Technologies",
                    YearInProgram = "2nd"
                },

                new Members
                {
                    MemberID = 3,
                    FullName = "Hudson DeGrace",
                    Birthdate = new DateTime(2007, 7, 5),
                    CollegeProgram = "Software Application Development",
                    YearInProgram = "Junior"
                },

                new Members
                {
                    MemberID = 4,
                    FullName = "Alex Eisenmann",
                    Birthdate = new DateTime(2006, 7, 28),
                    CollegeProgram = "BSIT: Software Application Development",
                    YearInProgram = "3rd"
                }
            );
        }
    }
}
