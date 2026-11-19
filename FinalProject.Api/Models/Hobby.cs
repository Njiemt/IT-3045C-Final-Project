using System.ComponentModel.DataAnnotations;

namespace FinalProject.Api.Models
{
    public class Hobby
    {
        [Key]
        public int HobbyId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = string.Empty;

        public int HoursPerWeek { get; set; }

        public int YearsPracticing { get; set; }

        public bool IsIndoor { get; set; }
    }
}
