# ReqPilotAI

AI-powered requirements analysis platform built with **ASP.NET Core, Clean Architecture, SQL Server, and Ollama**.

ReqPilotAI helps transform business requirements into structured:

- User Stories
- Acceptance Criteria
- Functional Requirements

The project uses the local **Ollama `llama3.2` model**, so no paid AI API is required.

## Features

- JWT Authentication
- BCrypt password hashing
- Project management
- Requirement management
- AI-powered requirement analysis
- Structured JSON AI output
- SQL Server persistence
- Swagger API documentation

## Tech Stack

- ASP.NET Core Web API (.NET 10)
- C#
- Clean Architecture
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt
- Ollama + llama3.2
- Swagger / OpenAPI
- Git & GitHub

## Architecture

```text
ReqPilotAI.API
        ↓
ReqPilotAI.Application
        ↓
ReqPilotAI.Domain
        ↑
ReqPilotAI.Infrastructure
```

## AI Analysis Flow

```text
Requirement
    ↓
AIAnalysisController
    ↓
AIAnalysisService
    ↓
Ollama + llama3.2
    ↓
Structured JSON
    ↓
SQL Server
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server
- Ollama

Pull the AI model:

```bash
ollama pull llama3.2
```

Apply database migrations:

```bash
dotnet ef database update --project ReqPilotAI.Infrastructure --startup-project ReqPilotAI.API
```

Run the API:

```bash
dotnet run --project ReqPilotAI.API
```

Configure the JWT signing key using .NET User Secrets:

```bash
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY" --project ReqPilotAI.API
```

## Security

- Passwords are hashed using BCrypt.
- JWT signing keys are stored using .NET User Secrets.
- No JWT secret is committed to the repository.
- AI runs locally through Ollama.
- No paid AI API is required.

## Future Improvements

- Requirement quality scoring
- Export to PDF/DOCX
- Frontend application
- Automated tests
- Docker support

## Author

**Varshini Appana**  
