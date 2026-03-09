using System;
using Domain.Entities;

namespace Infrastructure.Interfaces;

public interface IMemberService
{
    Task<string> CreateMemberAsync(Member member);
    Task<List<Member>> GetAllMembersAsync();
    Task<Member?> GetMemberByIdAsync(int id);
    Task<string> UpdateMemberAsync(int id, Member member);
    Task<string> DeleteMemberAsync(int id);
}
