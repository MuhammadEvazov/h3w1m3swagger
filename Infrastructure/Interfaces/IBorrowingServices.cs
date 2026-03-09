using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IBorrowingServices
{
    Task<string> BorrowBookAsync(Borrowing borrowing);
    Task<List<Borrowing>> GetAllBorrowingsAsync();
    Task<List<Borrowing>> GetAllBorrowingsByMember(int memberId);
    Task<string> ReturnBookAsync(int borrowingId, DateTime returnDate);
}
