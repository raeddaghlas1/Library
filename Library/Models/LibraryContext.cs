using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Library.Models
{
    public class LibraryContext: DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options):
            base(options){ }

        public DbSet<User> Users { get; set; }
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }

       protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasData
            (
                new User
                {
                    UserId=1,
                    userName = "Admin",
                    userPass = "1234",
                    userBirthDate=new(2003,10,11),
                    userGender=false,
                    userEmail = "mohammad@gmail.com",
                    isAdmin = true
                }
            );
        }
    } 
}
