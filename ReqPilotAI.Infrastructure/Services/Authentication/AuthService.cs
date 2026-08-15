using Microsoft.EntityFrameworkCore;
using ReqPilotAI.Application.Features.Authentication.DTOs;
using ReqPilotAI.Application.Features.Authentication.Interfaces;
using ReqPilotAI.Application.Interfaces;
using ReqPilotAI.Domain.Entities;
using ReqPilotAI.Infrastructure.Data;

namespace ReqPilotAI.Infrastructure.Services.Authentication;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        ApplicationDbContext context,
        IJwtTokenService jwtTokenService)
    {
        _context = context;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        var existingUser = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (existingUser != null)
        {
            throw new Exception("User already exists");
        }

        var user = new User
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            Token = _jwtTokenService.GenerateToken(user),
            FullName = user.FullName,
            Email = user.Email
        };
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == request.Email);

        if (user == null)
        {
            throw new Exception("Invalid credentials");
        }

        var passwordValid = BCrypt.Net.BCrypt.Verify(
            request.Password,
            user.PasswordHash);

        if (!passwordValid)
        {
            throw new Exception("Invalid credentials");
        }

        return new AuthResponseDto
        {
            Token = _jwtTokenService.GenerateToken(user),
            FullName = user.FullName,
            Email = user.Email
        };
    }
}