using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class BorrowingServices : IBorrowingServices
{
    private readonly DataContext _context = new();
    public async Task<string> BorrowBookAsync(Borrowing borrowing)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql1 = @"select availableCopies from books
                    where BookId = @bookId";

            var availableCopies = await connection.QuerySingleOrDefaultAsync<int>(sql1, new { borrowing.BookId });

            if (availableCopies <= 0)
            {
                return "No available copies";
            }

            var sql2 = @"insert into borrowings(bookId, memberId, borrowDate, dueDate, fine)
                    values (@bookId, @memberId, @borrowDate, @dueDate, 0)";

            await connection.ExecuteAsync(sql2, borrowing);

            var sql3 = @"update books
                      set availablecopies = availablecopies - 1
                      where bookid = @BookId";

            await connection.ExecuteAsync(sql3, new { borrowing.BookId });

            return "Book borrowed successfully";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }

    public async Task<List<Borrowing>> GetAllBorrowingsAsync()
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from borrowings";

            var result = await connection.QueryAsync<Borrowing>(sql);

            return result.ToList();
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<List<Borrowing>> GetAllBorrowingsByMember(int memberId)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from borrowings
                    where memberId = @memberId";

            var result = await connection.QueryAsync<Borrowing>(sql, new { memberId });

            return result.ToList();
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<string> ReturnBookAsync(int borrowingId, DateTime returnDate)
    {
        var connection = _context.GetDbConnection();

        var sql1 = "select * from borrowings where borrowingid = @borrowingId";
        var borrowing = await connection.QueryFirstOrDefaultAsync<Borrowing>(sql1, new {borrowingId });

        if (borrowing == null)
            return "Borrowing not found";

        decimal fine = 0;

        if (returnDate > borrowing.DueDate)
        {
            var daysLate = (returnDate - borrowing.DueDate).Days;
            fine = daysLate * 1; 
        }

        var sql2 = @"update borrowings
                                set returndate = @ReturnDate,
                                fine = @Fine
                                where borrowingid = @Id";

        await connection.ExecuteAsync(sql2, new
        {
            ReturnDate = returnDate,
            Fine = fine,
            Id = borrowingId
        });

        var sql3 = @"update books
                    set availablecopies = availablecopies + 1
                    where bookid = @BookId";

        await connection.ExecuteAsync(sql3, new { borrowing.BookId });

        return "Book returned successfully";
    }
}
