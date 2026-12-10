using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.Models
{
    public class StudentModel
    {
        [Required(ErrorMessage ="Please enter a student ID")]
        public int StudentId { get; set; }

        [Required(ErrorMessage ="Please enter full name")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage ="Please enter course")]
        public string Course { get; set; } = "";
        
        [Required(ErrorMessage = "Please enter year level")]
        [Range(1, 4, ErrorMessage = "Year level must be between 1 and 4")]
        public int YearLevel { get; set; }
        
        [Required(ErrorMessage = "Please enter email")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        public string Email { get; set; } = "";
    }
}