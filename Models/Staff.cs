using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Staff
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string StaffNo { get; set; }
        public double PhoneNumber { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        public List<BorrowedBook>? borrowedBooks { get; set; }
    }
}