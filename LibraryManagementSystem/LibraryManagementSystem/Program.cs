using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

class Program
{
    static void Main()
    {
        var manager = new LibraryManager();

        while (true)
        {
            Console.WriteLine("\nLibrary Management System");
            Console.WriteLine("1. Register Member");
            Console.WriteLine("2. Add Book");
            Console.WriteLine("3. Lend Book");
            Console.WriteLine("4. Return Book");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Member ID: ");
                    var memberId = Console.ReadLine();
                    Console.Write("Member Name: ");
                    var memberName = Console.ReadLine();
                    manager.RegisterMember(new Member { Id = memberId, Name = memberName });
                    break;

                case "2":
                    Console.Write("Book ID: ");
                    var bookId = Console.ReadLine();
                    Console.Write("Title: ");
                    var title = Console.ReadLine();
                    Console.Write("Author: ");
                    var author = Console.ReadLine();
                    manager.AddBook(new Book { Id = bookId, Title = title, Author = author, IsLent = false });
                    break;

                case "3":
                    Console.Write("Book ID to lend: ");
                    var lendBookId = Console.ReadLine();
                    Console.Write("Member ID: ");
                    var lendMemberId = Console.ReadLine();
                    manager.LendBook(lendBookId, lendMemberId);
                    break;

                case "4":
                    Console.Write("Book ID to return: ");
                    var returnBookId = Console.ReadLine();
                    manager.ReturnBook(returnBookId);
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }
}