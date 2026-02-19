namespace TrainingManagement.Application.Models;

public sealed record LoginRequest(string UserName, string Password);

public sealed record LoginResponse(string Token, string UserName, string Role);

