using System.ComponentModel.DataAnnotations;

namespace FinalProject.Api.Models
{
    public class Members
    {
        [Key]
        public int MemberID { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateTime Birthdate { get; set; }

        [Required]
        [MaxLength(100)]
        public string CollegeProgram { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string YearInProgram { get; set; } = string.Empty;
    }
}
