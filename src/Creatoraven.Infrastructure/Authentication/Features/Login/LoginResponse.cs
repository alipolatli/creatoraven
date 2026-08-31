namespace Creatoraven.Infrastructure.Authentication.Features.Login;

public sealed record LoginResponse(string AccessToken, DateTime ExpiresAtUtc);
