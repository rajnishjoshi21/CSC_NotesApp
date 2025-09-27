using System;
using System.ComponentModel.DataAnnotations;

namespace CSC_Notes_App.Models
{
    public enum PriorityLevel { Low, Medium, High }

    public class Note
    {
        public int Id { get; set; }

        [Required, StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public PriorityLevel Priority { get; set; } = PriorityLevel.Low;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
