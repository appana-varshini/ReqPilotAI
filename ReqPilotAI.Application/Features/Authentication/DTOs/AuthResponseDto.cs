using System;
using System.Collections.Generic;
using System.Text;

namespace ReqPilotAI.Application.Features.Authentication.DTOs;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
}