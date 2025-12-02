using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace LibraryApp.Models
{
    public class BookCategory
    {
        public List<Book>? Books { get; set; }
    
        
        public SelectList? Categories { get; set; }
        public string? BookCat {  get; set; }
        public string? SearchString { get; set; }
    }
}
