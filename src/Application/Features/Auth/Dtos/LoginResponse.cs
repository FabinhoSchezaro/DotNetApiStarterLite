namespace Application.Features.Auth.Dtos;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAt);
