using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBookService
{
    Task<string> CreateBookAsync(Book book);
    Task<List<Book>> GetAllBooksAsync();
    Task<Book?> GetBookByIdAsync(int id);
    Task<string> UpdateBookAsync(int id, Book book);
    Task<string> DeleteBookAsync(int id);
}
