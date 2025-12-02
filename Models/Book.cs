using System.ComponentModel.DataAnnotations;

namespace LibraryApp.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]

        public string Title { get; set; }
        [Display(Name = "Book Number")]
        public string? BookNo { get; set; }
        [Required]

        public string Author { get; set; }
        [Required]
        [Display(Name = "Category Name")]

        public string CategoryName { get; set; }
        [Display(Name = "Date Added")]
        [DataType(DataType.Date)]
        public DateTime AddedDate { get; set; } = DateTime.Now;
        [Required]

        public string Form { get; set; }
       
    }    
       
}
