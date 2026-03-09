using System;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueryController
{
    private readonly QueryService _queryService = new QueryService();

    [HttpGet("populest book")]
    public async Task<ThePopulestBook?> GetThePopulestBookAsync()
    {
        return await _queryService.GetThePopulestBook();
    }

    [HttpGet("populest member")]
    public async Task<ThePopulestMember?> GetThePopulestMemberAsync()
    {
        return await _queryService.GetThePopulestMember();
    }

    [HttpGet("total borrowings")]
    public async Task<int> GetTotalBorrowingsAsync()
    {
        return await _queryService.GetTotalBorrowings();
    }

    [HttpGet("average fine")]
    public async Task<decimal> GetAvgFine()
    {
        return await _queryService.GetAvgFine();
    }

    [HttpGet("books that not returnes")]
    public async Task<List<BooksThatNotReturned?>> GetBooksThatNotReturneds()
    {
        return await _queryService.GetBooksThatNotReturned();
    }

    [HttpGet("books without available copies")]
    public async Task<List<Book?>> GetBooksWithoutAvailableCopies()
    {
        return await _queryService.GetBooksWithoutAvailableCopies();
    }

    [HttpGet("books that haven't borrow")]
    public async Task<int> GetBooksThatHaventBorrow()
    {
        return await _queryService.GetBooksThatHaventBorrow();
    }

    [HttpGet("members that borrow at least 1 book")]
    public async Task<int> GetMembersThatBorrowedBooks()
    {
        return await _queryService.GetMembersThatBorrowedBooks();
    }

    [HttpGet("the populest genre")]
    public async Task<string?> GetThePopulestGenre()
    {
        return await _queryService.GetThePopulestGenre();
    }

    [HttpGet("get first member with overdue")]
    public async Task<Member?> GetFirstMemberWithOverdue()
    {
        return await _queryService.GetFirstMemberWithOverdue();
    }
}

