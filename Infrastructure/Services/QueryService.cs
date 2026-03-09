using System;
using Dapper;
using Domain.DTOs;
using Domain.Entities;
using Infrastructure.Context;

namespace Infrastructure.Services;

public class QueryService
{
    private readonly DataContext _context = new();

    public async Task<ThePopulestBook?> GetThePopulestBook()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select b.bookId, b.title, b.genre, b.publicationYear, b.totalCopies, count(br.borrowingId) as totalBorrowing
                    from books b
                    join borrowings br on b.bookId = br.bookId
                    group by b.bookId, b.title, b.genre, b.publicationYear, b.totalCopies
                    order by totalBorrowing desc
                    limit 1";

        return await connection.QuerySingleOrDefaultAsync<ThePopulestBook>(sql);
    }

    public async Task<ThePopulestMember?> GetThePopulestMember()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select m.memberId, m.fullname, m.email, m.phone, count(br.borrowingId) as totalBorrows
                    from members m
                    join borrowings br on m.memberId = br.memberId
                    group by m.memberId, m.fullname, m.email, m.phone
                    order by totalBorrows desc
                    limit 1";

        return await connection.QuerySingleOrDefaultAsync<ThePopulestMember>(sql);
    }

    public async Task<int> GetTotalBorrowings()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select count(borrowingId) as totalBorrowing
                    from borrowings";

        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<decimal> GetAvgFine()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select avg(fine) as avgFine
                    from borrowings";

        return await connection.ExecuteScalarAsync<decimal>(sql);
    }

    public async Task<List<BooksThatNotReturned?>> GetBooksThatNotReturned()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select b.bookId, b.title, b.genre, b.publicationYear, b.totalCopies, br.dueDate
                    from books b
                    join borrowings br on b.bookId = br.bookId
                    where dueDate > now()
                    group by b.bookId, b.title, b.genre, b.publicationYear, b.totalCopies, br.dueDate";

        var result = await connection.QueryAsync<BooksThatNotReturned>(sql);
        return result.ToList()!;
    }

    public async Task<List<Book?>> GetBooksWithoutAvailableCopies()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select *
                    from books 
                    where availableCopies <= 0";

        var result = await connection.QueryAsync<Book>(sql);
        return result.ToList()!;
    }

    public async Task<int> GetBooksThatHaventBorrow()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select count(*)
                    from books
                    where bookid not in (
                    select bookid
                    from borrowings);";

        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<int> GetMembersThatBorrowedBooks()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select count(*)
                    from members
                    where memberId in (
                    select memberId
                    from borrowings);";

        return await connection.ExecuteScalarAsync<int>(sql);
    }

    public async Task<string?> GetThePopulestGenre()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select b.genre
                    from books b
                    join borrowings br on b.bookid = br.bookid
                    group by b.genre
                    order by count(*) desc
                    limit 1;";

        return await connection.ExecuteScalarAsync<string>(sql);
    }


    public async Task<Member?> GetFirstMemberWithOverdue()
    {
        var connection = _context.GetDbConnection();

        var sql = @"select m.*
                from members m
                join borrowings br on m.memberid = br.memberid
                where br.returndate > br.duedate
                or (br.returndate is null and br.duedate < current_date)
                limit 1";

        var result = await connection.QueryFirstOrDefaultAsync<Member>(sql);

        return result;
    }



}
