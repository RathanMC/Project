using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Services
{
    public class LibraryManager
    {
        private readonly string connectionString = "Server=(localdb)\\ProjectModels;Database=LibraryDB;Trusted_Connection=True;";

        public void RegisterMember(Member member)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Members (Id, Name) VALUES (@Id, @Name)", conn);
            cmd.Parameters.AddWithValue("@Id", member.Id);
            cmd.Parameters.AddWithValue("@Name", member.Name);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Member registered.");
        }

        public void AddBook(Book book)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Books (Id, Title, Author, IsLent) VALUES (@Id, @Title, @Author, @IsLent)", conn);
            cmd.Parameters.AddWithValue("@Id", book.Id);
            cmd.Parameters.AddWithValue("@Title", book.Title);
            cmd.Parameters.AddWithValue("@Author", book.Author);
            cmd.Parameters.AddWithValue("@IsLent", book.IsLent);
            cmd.ExecuteNonQuery();
            Console.WriteLine("Book added.");
        }

        public void LendBook(string bookId, string memberId)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            var checkCmd = new SqlCommand("SELECT IsLent FROM Books WHERE Id = @Id", conn);
            checkCmd.Parameters.AddWithValue("@Id", bookId);
            var isLent = (bool)checkCmd.ExecuteScalar();

            if (isLent)
            {
                Console.WriteLine("Book is already lent.");
                return;
            }

            var updateCmd = new SqlCommand("UPDATE Books SET IsLent = 1 WHERE Id = @Id", conn);
            updateCmd.Parameters.AddWithValue("@Id", bookId);
            updateCmd.ExecuteNonQuery();

            var transCmd = new SqlCommand("INSERT INTO Transactions (Date, Type, BookId, MemberId) VALUES (@Date, 'Lend', @BookId, @MemberId)", conn);
            transCmd.Parameters.AddWithValue("@Date", DateTime.Now);
            transCmd.Parameters.AddWithValue("@BookId", bookId);
            transCmd.Parameters.AddWithValue("@MemberId", memberId);
            transCmd.ExecuteNonQuery();

            Console.WriteLine("Book lent.");
        }

        public void ReturnBook(string bookId)
        {
            using var conn = new SqlConnection(connectionString);
            conn.Open();

            var updateCmd = new SqlCommand("UPDATE Books SET IsLent = 0 WHERE Id = @Id", conn);
            updateCmd.Parameters.AddWithValue("@Id", bookId);
            updateCmd.ExecuteNonQuery();

            var transCmd = new SqlCommand("INSERT INTO Transactions (Date, Type, BookId, MemberId) VALUES (@Date, 'Return', @BookId, NULL)", conn);
            transCmd.Parameters.AddWithValue("@Date", DateTime.Now);
            transCmd.Parameters.AddWithValue("@BookId", bookId);
            transCmd.ExecuteNonQuery();

            Console.WriteLine("Book returned.");
        }
    }
}
