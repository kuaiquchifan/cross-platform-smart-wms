using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using myserver.Data;
using myserver.Dtos;

namespace myserver.Controllers;

[ApiController]
[Authorize]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly WmsDbContext _db;
    private readonly IPasswordHasher<User> _passwordHasher;

    public UsersController(
        WmsDbContext db,
        IPasswordHasher<User> passwordHasher)
    {
        _db = db;
        _passwordHasher = passwordHasher;
    }

    [HttpGet("profile")]
    public async Task<ActionResult<UserProfileResponse>> GetProfile(
        CancellationToken cancellationToken)
    {
        var user = await GetCurrentUserAsync(cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        return Ok(ToProfile(user));
    }

    [HttpPut("profile")]
    public async Task<ActionResult<UserProfileResponse>> UpdateProfile(
        UserProfileUpdateRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetCurrentUserAsync(cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        user.DisplayName = request.DisplayName.Trim();
        user.Email = request.Email?.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();

        await _db.SaveChangesAsync(cancellationToken);

        return Ok(ToProfile(user));
    }

    [HttpPut("password")]
    public async Task<IActionResult> ChangePassword(
        UserChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await GetCurrentUserAsync(cancellationToken);

        if (user is null)
        {
            return NotFound();
        }

        var result = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            request.CurrentPassword);

        if (result == PasswordVerificationResult.Failed)
        {
            return BadRequest(new
            {
                message = "当前密码不正确"
            });
        }

        user.PasswordHash = _passwordHasher.HashPassword(
            user,
            request.NewPassword);

        await _db.SaveChangesAsync(cancellationToken);

        return NoContent();
    }

    private async Task<User?> GetCurrentUserAsync(
        CancellationToken cancellationToken)
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!long.TryParse(userIdValue, out var userId))
        {
            return null;
        }

        return await _db.Users.SingleOrDefaultAsync(
            x => x.Id == userId && x.IsEnabled,
            cancellationToken);
    }

    private static UserProfileResponse ToProfile(User user) =>
        new(
            user.UserName,
            user.DisplayName ?? user.UserName,
            user.Email,
            user.PhoneNumber);
}