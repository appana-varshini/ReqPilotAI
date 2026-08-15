using System;
using System.Collections.Generic;
using System.Text;

namespace ReqPilotAI.Application.Features.Projects.DTOs;

public class CreateProjectRequestDto
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
}
