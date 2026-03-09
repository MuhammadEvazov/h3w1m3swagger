using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/books")]
public class BookController
{
    private readonly IBookService _bookService = new BookService();

    [HttpGet]
    public async Task<List<Book>> GetAllBooksAsync()
    {
        return await _bookService.GetAllBooksAsync();
    }

    [HttpGet("id:int")]
    public async Task<Book?> GetBookByIdAsync(int id)
    {
        return await _bookService.GetBookByIdAsync(id);
    }

    [HttpPost]
    public async Task<string> CreateBookAsync(Book book)
    {
        return await _bookService.CreateBookAsync(book);
    }

    [HttpDelete("id:int")]
    public async Task<string> DeleteBookAsync(int id)
    {
        return await _bookService.DeleteBookAsync(id);
    }

    [HttpPut("id:int")]
    public async Task<string> UpdateBookAsync(int id, Book book)
    {
        return await _bookService.UpdateBookAsync(id, book);
    }
}


