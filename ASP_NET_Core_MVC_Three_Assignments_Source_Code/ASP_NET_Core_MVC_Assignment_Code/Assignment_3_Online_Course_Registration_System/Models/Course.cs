using System.ComponentModel.DataAnnotations;

namespace Assignment_3_Online_Course_Registration_System.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        [Required]
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        [Range(typeof(decimal), "0.01", "999999999")]
        public decimal Fees { get; set; }
    }
}
