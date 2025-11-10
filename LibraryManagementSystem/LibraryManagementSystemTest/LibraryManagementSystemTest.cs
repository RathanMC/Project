using Xunit;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Services;

public class LibraryManagerTests
{
    private readonly LibraryManager _manager;

    public LibraryManagerTests()
    {
        _manager = new LibraryManager();
    }

    [Fact]
    public void RegisterMember_ShouldAddMember()
    {
        var member = new Member { Id = "M001", Name = "Test User" };
        _manager.RegisterMember(member);
        // You can add assertions if you implement a GetMember method
    }

    [Fact]
    public void AddBook_ShouldAddBook()
    {
        var book = new Book { Id = "B001", Title = "Test Book", Author = "Author", IsLent = false };
        _manager.AddBook(book);
        // You can add assertions if you implement a GetBook method
    }

    [Fact]
    public void LendBook_ShouldMarkBookAsLent()
    {
        var bookId = "B002";
        var memberId = "M002";

        _manager.AddBook(new Book { Id = bookId, Title = "Another Book", Author = "Author", IsLent = false });
        _manager.RegisterMember(new Member { Id = memberId, Name = "Another User" });

        _manager.LendBook(bookId, memberId);
        // You can add assertions if you implement a GetBook method
    }

    [Fact]
    public void ReturnBook_ShouldMarkBookAsAvailable()
    {
        var bookId = "B003";
        var memberId = "M003";

        _manager.AddBook(new Book { Id = bookId, Title = "Returnable Book", Author = "Author", IsLent = false });
        _manager.RegisterMember(new Member { Id = memberId, Name = "Return User" });

        _manager.LendBook(bookId, memberId);
        _manager.ReturnBook(bookId);
        // You can add assertions if you implement a GetBook method
    }

    [Fact]
    public void LendBook_ShouldFailIfAlreadyLent()
    {
        var bookId = "B004";
        var memberId = "M004";

        _manager.AddBook(new Book { Id = bookId, Title = "Lent Book", Author = "Author", IsLent = false });
        _manager.RegisterMember(new Member { Id = memberId, Name = "Lender" });

        _manager.LendBook(bookId, memberId);
        _manager.LendBook(bookId, memberId); // Should print "Book is already lent."
    }
}