using System.ComponentModel.DataAnnotations;

namespace FinalProject.Api.Models
{
    public class Members
    {
        [Key]
        public int MemberID { get; set; }

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public DateTime Birthdate { get; set; }

        [Required]
        public string CollegeProgram { get; set; } = string.Empty;

        [Required]
        public string YearInProgram { get; set; } = string.Empty;
    }
}
