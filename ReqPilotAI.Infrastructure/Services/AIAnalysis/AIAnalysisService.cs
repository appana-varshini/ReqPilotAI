using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using OllamaSharp.Models;
using ReqPilotAI.Application.Features.AIAnalysis.DTOs;
using ReqPilotAI.Application.Features.AIAnalysis.Interfaces;
using ReqPilotAI.Infrastructure.Data;
using System.Text.Json;

namespace ReqPilotAI.Infrastructure.Services.AIAnalysis;

public class AIAnalysisService : IAIAnalysisService
{
    private readonly ApplicationDbContext _context;
    private readonly IConfiguration _configuration;

    public AIAnalysisService(
        ApplicationDbContext context,
        IConfiguration configuration)
    {
        _context = context;
        _configuration = configuration;
    }

    public async Task<AIAnalysisResponseDto> AnalyzeRequirementAsync(
    Guid requirementId,
    Guid userId)
    {
        var requirement = await _context.Requirements
            .Include(r => r.Project)
            .FirstOrDefaultAsync(r =>
                r.Id == requirementId &&
                r.Project!.UserId == userId);

        if (requirement == null)
        {
            throw new Exception("Requirement not found or access denied.");
        }

        var baseUrl = _configuration["Ollama:BaseUrl"];
        var model = _configuration["Ollama:Model"];

        var ollama = new OllamaApiClient(new Uri(baseUrl!))
        {
            SelectedModel = model
        };

        var prompt = $$"""
You are a professional software requirements analyst.

Analyze this requirement:

Title:
{{requirement.Title}}

Description:
{{requirement.Description}}

Generate:

1. 3 user stories.
2. 5 acceptance criteria using Given, When, Then.
3. 5 functional requirements using FR-01, FR-02, etc.

Return ONLY valid JSON.
Do not use markdown.
Do not use code fences.
Do not include any text before or after the JSON.

Return exactly:

{
  "userStories": "1. As a ...\n2. As a ...\n3. As a ...",
  "acceptanceCriteria": "1. Given ... When ... Then ...\n2. Given ... When ... Then ...",
  "functionalRequirements": "FR-01: The system shall ...\nFR-02: The system shall ..."
}
""";

        string aiResponse = "";

        var request = new GenerateRequest
        {
            Prompt = prompt,
            Format = "json"
        };

        await foreach (var chunk in ollama.GenerateAsync(request))
        {
            aiResponse += chunk.Response;
        }

        var json = aiResponse.Trim();

        

        var analysis = JsonSerializer.Deserialize<AIAnalysisResponseDto>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (analysis == null)
        {
            throw new Exception("AI returned an invalid response.");
        }

        requirement.UserStories = analysis.UserStories;
        requirement.AcceptanceCriteria = analysis.AcceptanceCriteria;
        requirement.FunctionalRequirements = analysis.FunctionalRequirements;

        await _context.SaveChangesAsync();

        return new AIAnalysisResponseDto
        {
            RequirementId = requirement.Id,
            UserStories = requirement.UserStories,
            AcceptanceCriteria = requirement.AcceptanceCriteria,
            FunctionalRequirements = requirement.FunctionalRequirements
        };
    }
}