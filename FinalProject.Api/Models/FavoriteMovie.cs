using System.ComponentModel.DataAnnotations;

namespace FinalProject.Api.Models
{
    public class FavoriteMovie
    {
        [Key]
        public int MovieId { get; set; }

        [Required]
        public string MovieName { get; set; } = string.Empty;

        public DateTime ReleaseDate { get; set; }

        [Required]
        public DateTime WatchDate { get; set; }

        public string Description { get; set; } = string.Empty;

        [Required]
        public double PersonalRating { get; set; } = 0.0;
    }
}
