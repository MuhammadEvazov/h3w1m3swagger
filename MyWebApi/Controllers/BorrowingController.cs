using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;


[ApiController]
[Route("api/borrowings")]
public class BorrowingController
{
    private readonly IBorrowingServices _borrowingServices = new BorrowingServices();

    [HttpPost]
    public async Task<string> CreateBorrowing(Borrowing borrowing)
    {
        return await _borrowingServices.BorrowBookAsync(borrowing);
    }

    [HttpGet]
    public async Task<List<Borrowing>> GetAllBorrowingssAsync()
    {
        return await _borrowingServices.GetAllBorrowingsAsync();
    }

    [HttpGet("id:int")]
    public async Task<List<Borrowing>> GetBorrowingyMemberIdAsync(int id)
    {
        return await _borrowingServices.GetAllBorrowingsByMember(id);
    }

    [HttpPut("return/{id}")]
    public async Task<string> ReturnBookAsync(int id, DateTime returnDate)
    {
        return await _borrowingServices.ReturnBookAsync(id, returnDate);
    }
}
