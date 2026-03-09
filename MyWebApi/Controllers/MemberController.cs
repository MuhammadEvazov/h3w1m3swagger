using System;
using Domain.Entities;
using Infrastructure.Interfaces;
using Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;

namespace MyWebApi.Controllers;

[ApiController]
[Route("api/members")]
public class MemberController
{
    private readonly IMemberService _memberService = new MemberService();

    [HttpGet]
    public async Task<List<Member>> GetAllMembersAsync()
    {
        return await _memberService.GetAllMembersAsync();
    }

    [HttpGet("id:int")]
    public async Task<Member?> GetMemberByIdAsync(int id)
    {
        return await _memberService.GetMemberByIdAsync(id);
    }

    [HttpPost]
    public async Task<string> CreateMemberAsync(Member member)
    {
        return await _memberService.CreateMemberAsync(member);
    }

    [HttpDelete("id:int")]
    public async Task<string> DeleteMemberAsync(int id)
    {
        return await _memberService.DeleteMemberAsync(id);
    }

    [HttpPut("id:int")]
    public async Task<string> UpdateMemberAsync(int id, Member member)
    {
        return await _memberService.UpdateMemberAsync(id, member);
    }
}
