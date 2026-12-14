namespace Shared.Exceptions;

public sealed record ErrorResponse(int StatusCode, string Message);
