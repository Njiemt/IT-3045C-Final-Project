using System.ComponentModel.DataAnnotations;

namespace FinalProject.Api.Models
{
    public class ITProject
    {
        [Key]
        public int ITProjectId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(1000)]
        public string LearningObjectives { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Technologies { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime? CompletionDate { get; set; }
    }
}
