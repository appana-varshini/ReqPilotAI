using ReqPilotAI.Domain.Entities;

namespace ReqPilotAI.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
}