using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Library_Izad.Models;
using Microsoft.EntityFrameworkCore;

namespace Library_Izad.Contexts;
public class LibraryDbContext : DbContext
{
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<BorrowedBooks> BorrowedBooks { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Library.db");
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Author>()
            .HasMany(a => a.Books)
            .WithOne(b => b.Author)
            .HasForeignKey(b => b.AuthorId);

        modelBuilder.Entity<Member>()
            .HasMany(m => m.BorrowedBooks)
            .WithOne(bb => bb.Member)
            .HasForeignKey(bb => bb.MemberId);

        modelBuilder.Entity<Book>()
            .HasMany(b => b.BorrowedBooks)
            .WithOne(bb => bb.Book)
            .HasForeignKey(bb => bb.BookId);

        base.OnModelCreating(modelBuilder);
    }

}
