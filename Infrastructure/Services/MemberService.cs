using System;
using Dapper;
using Domain.Entities;
using Infrastructure.Context;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class MemberService : IMemberService
{
    private readonly DataContext _context = new();
    public async Task<string> CreateMemberAsync(Member member)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"insert into members (fullname, phone, email, memberShipDate)
                    values (@fullname, @phone, @email, @memberShipDate)";

            var result = await connection.ExecuteAsync(sql, member);
            return result == 0
            ? "Failed to add member"
            : "Member added succesfully";
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<string> DeleteMemberAsync(int id)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"delete from members
                    where memberId = @id";

            var result = await connection.ExecuteAsync(sql, new { id });
            return result == 0
            ? "Failed to delete member"
            : "Member deleted succesfully";
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<List<Member>> GetAllMembersAsync()
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from members 
                    order by memberId";

            var result = await connection.QueryAsync<Member>(sql);

            return result.ToList();
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<Member?> GetMemberByIdAsync(int id)
    {
        try
        {
            var connection = _context.GetDbConnection();

            var sql = @"select * from members
                    where memberId = @id";

            var result = await connection.QuerySingleOrDefaultAsync<Member>(sql, new { id });

            return result;
        }
        catch (Exception ex)
        {

            throw new Exception(ex.Message);
        }
    }

    public async Task<string> UpdateMemberAsync(int id, Member member)
    {

        try
        {
            var connection = _context.GetDbConnection();

            var sql1 = "SELECT 1 FROM members WHERE memberId = @Id";

            var exists = await connection.QuerySingleOrDefaultAsync<int>(sql1, new { id });
            if (exists != 1)
            {
                return "Member not found.";
            }

            var sql = @"Update members
                    set fullname = @fullname,
                    phone = @phone,
                    email = @email,
                    memberShipDate = @memberShipDate
                    where memberId = @id";

            var result = await connection.ExecuteAsync(sql, new
            {
                member.FullName,
                member.Phone,
                member.Email,
                member.MembershipDate,
                id
            });
            return result == 0
            ? "Failed to update member"
            : "Member updated succesfully";
        }
        catch (Exception ex)
        {
            throw new Exception(ex.Message);
        }
    }
}
