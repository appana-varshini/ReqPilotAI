using ReqPilotAI.Application.Features.Authentication.DTOs;

namespace ReqPilotAI.Application.Features.Authentication.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request);

    Task<AuthResponseDto> LoginAsync(LoginRequestDto request);
}