using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MadrasatyBackend.Application.Common.Interfaces;
using MadrasatyBackend.Application.Common.Models;
using MadrasatyBackend.Domain.Entities.Users;

namespace MadrasatyBackend.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<Member> _userManager;
    private readonly IUserClaimsPrincipalFactory<Member> _userClaimsPrincipalFactory;

    public IdentityService(
        UserManager<Member> userManager,
        IUserClaimsPrincipalFactory<Member> userClaimsPrincipalFactory)
    {
        _userManager = userManager;
        _userClaimsPrincipalFactory = userClaimsPrincipalFactory;
    }

    public async Task<string> GetUserNameAsync(int userId)
    {
        var user = await _userManager.Users.FirstAsync(u => u.Id == userId);

        return user.UserName;
    }

    public async Task<(Result Result, int UserId)> CreateUserAsync(string userName, string password)
    {
        var user = new Member
        {
            UserName = userName,
            Email = userName,
        };

        var result = await _userManager.CreateAsync(user, password);

        return (result.ToApplicationResult(), user.Id);
    }

    public async Task<bool> IsInRoleAsync(int userId, string role)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        return user != null && await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<bool> AuthorizeAsync(int userId, string policyName)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        if (user == null)
        {
            return false;
        }

        var principal = await _userClaimsPrincipalFactory.CreateAsync(user);
        return true; 

    }

    public async Task<Result> DeleteUserAsync(int userId)
    {
        var user = _userManager.Users.SingleOrDefault(u => u.Id == userId);

        return user != null ? await DeleteUserAsync(user) : Result.Success();
    }

    public async Task<Result> DeleteUserAsync(Member user)
    {
        var result = await _userManager.DeleteAsync(user);

        return result.ToApplicationResult();
    }
}