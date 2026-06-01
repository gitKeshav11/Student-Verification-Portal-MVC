using System.ComponentModel.DataAnnotations;

namespace StudentPortalMVC.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Role { get; set; } = "Student"; // 'Admin' ya 'Student'

        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(15)]
        public string? Mobile { get; set; }

        [StringLength(50)]
        public string? State { get; set; }

        [StringLength(50)]
        public string? City { get; set; }

        [StringLength(10)]
        public string? PinCode { get; set; }

        public string? Address { get; set; }

        [StringLength(255)]
        public string? DocumentPath { get; set; }

        public bool IsApproved { get; set; } = false; // Default 'Not Verified' rahega
    }
}