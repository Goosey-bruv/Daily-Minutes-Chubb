using System.ComponentModel.DataAnnotations;

namespace WebApp2.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(40)]
        public string Course { get; set; } = string.Empty;

        [Range(0, 100)]
        public int Marks { get; set; }
    }
}
