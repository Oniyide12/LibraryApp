namespace LibraryApp.Models
{
    public class Member
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public double PhoneNo { get; set; }
        public string? Email { get; set; }
        public string? Address { get; set; }
        public string? CardType { get; set; }
        public string? MemberNo { get; set; }
        public List<BorrowedBook>? BorrowedBook { get; set; }
    }
}
