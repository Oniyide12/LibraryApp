using LibraryApp.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<BorrowedBook> BorrowedBooks { get; set; }
        public DbSet<ApplicationUser> User { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Category>().HasData(
               new Category { Id = 1, CategoryName = "Engineering" },
               new Category { Id = 2, CategoryName = "Medicine" },
               new Category { Id = 3, CategoryName = "Politics" },
               new Category { Id = 4, CategoryName = "Economics" },
               new Category { Id = 5, CategoryName = "Agriculture" }

               );
            modelBuilder.Entity<Member>().HasData(
                new Member {Id=1,Name="George Badmus",
                            PhoneNo=08137334352,Email="BadGeo@gmail.com",
                            Address="Brighton Avenue",CardType="Gold",MemberNo="EL001"},
                new Member
                {
                    Id = 2,
                    Name = "Boniface Bowale",
                    PhoneNo = 08133424232,
                    Email = "Bowbon@gmail.com.com",
                    Address = "Hilton Town",
                    CardType = "Silver",
                    MemberNo = "EL002"
                },
                new Member
                {
                    Id = 3,
                    Name = "Adekunle Michael",
                    PhoneNo = 09087655678,
                    Email = "MicAde@gmail.com",
                    Address = "Bode Thomas",
                    CardType = "Gold",
                    MemberNo = "EL003"
                },
                new Member
                {
                    Id = 4,
                    Name = "Friday Newton",
                    PhoneNo =07062324295,
                    Email = "Newfri@gmail.com",
                    Address = "Calabar Close",
                    CardType = "Diamond",
                    MemberNo = "EL004"
                }
                );
        }
    }
}
