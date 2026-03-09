using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class BookService : IBookService
{
    private readonly DataContext _context = new();
    public async Task<string> CreateBookAsync(Book book)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"insert into books (title, genre, publicationYear, totalCopies, availableCopies)
                    values (@title, @genre, @publicationYear, @totalCopies, @availableCopies)";

            var result = await connection.ExecuteAsync(sql, book);
            return result == 0
            ? "Failed to add book"
            : "Book added succesfully";
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<string> DeleteBookAsync(int id)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"delete from books
                    where bookId = @id";

            var result = await connection.ExecuteAsync(sql, new { id });
            return result == 0
            ? "Failed to delete book"
            : "Book deleted succesfully";
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<List<Book>> GetAllBooksAsync()
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from books 
                    order by bookId";

            var result = await connection.QueryAsync<Book>(sql);

            return result.ToList();
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<Book?> GetBookByIdAsync(int id)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from books
                    where bookId = @id";

            var result = await connection.QuerySingleOrDefaultAsync<Book>(sql, new { id });

            return result;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<string> UpdateBookAsync(int id, Book book)
    {

        try
        {
            var connection = _context.GetDbConnection();

            var sql1 = "SELECT 1 FROM books WHERE bookId = @Id";

            var exists = await connection.QuerySingleOrDefaultAsync<int>(sql1, new { id });
            if (exists != 1)
            {
                return "Book not found.";
            }

            var sql = @"Update books
                    set title = @title,
                    genre = @genre,
                    publicationYear = @publicationYear,
                    totalCopies = @totalCopies,
                    availableCopies = @availableCopies
                    where bookId = @id";

            var result = await connection.ExecuteAsync(sql, new
            {
                book.Title,
                book.Genre,
                book.PublicationYear,
                book.TotalCopies,
                book.AvailableCopies,
                id
            });
            return result == 0
            ? "Failed to update book"
            : "Book updated succesfully";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
