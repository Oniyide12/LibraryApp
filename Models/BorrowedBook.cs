using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class BorrowedBook
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string? MemberNo { get; set; }
        [DataType(DataType.Date)]
        public DateTime BorrowedDate { get; set; }=DateTime.Now;
        [DataType(DataType.Date)]
        
        public DateTime ExpectedDate { get; set; }
        [DataType(DataType.Date)]
        public DateTime? ReturnedDate { get; set; }


    }
}