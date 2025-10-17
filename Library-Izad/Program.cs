using Library_Izad.Contexts;
using Library_Izad.Models;
using Microsoft.EntityFrameworkCore;


bool exit = false;
using var context = new LibraryDbContext();
context.Database.EnsureCreated();

while (!exit)
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=========================================");
    Console.WriteLine("        Library Management System");
    Console.WriteLine("=========================================");
    Console.ResetColor();

    Console.WriteLine("1. Add Author");
    Console.WriteLine("2. Add Book");
    Console.WriteLine("3. Add Member");
    Console.WriteLine("4. Borrow Book");
    Console.WriteLine("5. Show All Books");
    Console.WriteLine("6. Show All Members");
    Console.WriteLine("7. Delete Book");
    Console.WriteLine("0. Exit");
    Console.WriteLine("-----------------------------------------");
    Console.Write("Select an option: ");

    var choice = Console.ReadLine();
    Console.Clear();

    switch (choice)
    {
        case "1":
            AddAuthor(context);
            break;
        case "2":
            AddBook(context);
            break;
        case "3":
            AddMember(context);
            break;
        case "4":
            BorrowBook(context);
            break;
        case "5":
            ShowAllBooks(context);
            break;
        case "6":
            ShowAllMembers(context);
            break;
        case "7":
            DeleteBook(context);
            break;
        case "0":
            exit = true;
            break;
        default:
            PrintError("Invalid option. Try again.");
            break;
    }
}

static void AddAuthor(LibraryDbContext context)
{
    Console.Write("Enter Author Name: ");
    var name = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(name))
    {
        PrintError("Name cannot be empty.");
        return;
    }

    context.Authors.Add(new Author { Name = name });
    context.SaveChanges();
    PrintSuccess("Author added successfully!");
}

static void AddBook(LibraryDbContext context)
{
    var authors = context.Authors.ToList();
    if (!authors.Any())
    {
        PrintError("No authors found. Add one first.");
        return;
    }

    Console.Write("Enter Book Title: ");
    var title = Console.ReadLine();

    Console.WriteLine("\nSelect Author:");
    for (int i = 0; i < authors.Count; i++)
        Console.WriteLine($"{i + 1}. {authors[i].Name}");

    if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= authors.Count)
    {
        var book = new Book { Title = title, AuthorId = authors[choice - 1].Id };
        context.Books.Add(book);
        context.SaveChanges();
        PrintSuccess("Book added successfully!");
    }
    else
    {
        PrintError("Invalid author selection.");
    }
}

static void AddMember(LibraryDbContext context)
{
    Console.Write("Enter Full Name: ");
    var name = Console.ReadLine();
    Console.Write("Enter Email: ");
    var email = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
    {
        PrintError("Fields cannot be empty.");
        return;
    }

    context.Members.Add(new Member { FullName = name, Email = email });
    context.SaveChanges();
    PrintSuccess("Member added successfully!");
}

static void BorrowBook(LibraryDbContext context)
{
    var members = context.Members.ToList();
    var books = context.Books.ToList();

    if (!members.Any() || !books.Any())
    {
        PrintError("You need at least one member and one book to borrow.");
        return;
    }

    Console.WriteLine("Select Member:");
    for (int i = 0; i < members.Count; i++)
        Console.WriteLine($"{i + 1}. {members[i].FullName}");

    if (!int.TryParse(Console.ReadLine(), out int memberChoice) || memberChoice < 1 || memberChoice > members.Count)
    {
        PrintError("Invalid member selection.");
        return;
    }

    Console.WriteLine("Select Book:");
    for (int i = 0; i < books.Count; i++)
        Console.WriteLine($"{i + 1}. {books[i].Title}");

    if (!int.TryParse(Console.ReadLine(), out int bookChoice) || bookChoice < 1 || bookChoice > books.Count)
    {
        PrintError("Invalid book selection.");
        return;
    }

    context.BorrowedBooks.Add(new BorrowedBooks
    {
        MemberId = members[memberChoice - 1].Id,
        BookId = books[bookChoice - 1].Id,
        BorrowedDate = DateTime.Now,
        DueDate = DateTime.Now.AddDays(14)
    });
    context.SaveChanges();
    PrintSuccess("Book borrowed successfully!");
}

static void ShowAllBooks(LibraryDbContext context)
{
    var books = context.Books.Include(b => b.Author).ToList();
    if (!books.Any())
    {
        PrintWarning("No books found.");
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Books List:\n");
    Console.ResetColor();

    foreach (var b in books)
    {
        Console.WriteLine($"[{b.Id}] {b.Title}  —  Author: {b.Author?.Name}");
    }

    Pause();
}

static void ShowAllMembers(LibraryDbContext context)
{
    var members = context.Members.Include(m => m.BorrowedBooks).ThenInclude(bb => bb.Book).ToList();
    if (!members.Any())
    {
        PrintWarning("No members found.");
        return;
    }

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Members List:\n");
    Console.ResetColor();

    foreach (var m in members)
    {
        Console.WriteLine($"[{m.Id}] {m.FullName}  ({m.Email})");

        foreach (var bb in m.BorrowedBooks)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"   -> Borrowed: {bb.Book?.Title} (Due: {bb.DueDate:dd MMM yyyy})");
            Console.ResetColor();
        }
        Console.WriteLine();
    }

    Pause();
}

static void DeleteBook(LibraryDbContext context)
{
    var books = context.Books.ToList();
    if (!books.Any())
    {
        PrintWarning("No books available to delete.");
        return;
    }

    Console.WriteLine("Select a book to delete:");
    for (int i = 0; i < books.Count; i++)
        Console.WriteLine($"{i + 1}. {books[i].Title}");

    if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= books.Count)
    {
        context.Books.Remove(books[choice - 1]);
        context.SaveChanges();
        PrintSuccess("Book deleted successfully!");
    }
    else
    {
        PrintError("Invalid selection.");
    }
}

static void PrintSuccess(string message)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("\n" + message);
    Console.ResetColor();
    Pause();
}

static void PrintError(string message)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("\n" + message);
    Console.ResetColor();
    Pause();
}

static void PrintWarning(string message)
{
    Console.ForegroundColor = ConsoleColor.DarkYellow;
    Console.WriteLine("\n" + message);
    Console.ResetColor();
    Pause();
}

static void Pause()
{
    Console.WriteLine("\nPress any key to continue...");
    Console.ReadKey();
}
