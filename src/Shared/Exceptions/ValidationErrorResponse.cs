namespace Shared.Exceptions;

public sealed record ValidationErrorResponse(int StatusCode, string Message, IDictionary<string, string[]> Errors);
