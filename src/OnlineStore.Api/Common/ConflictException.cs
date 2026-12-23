namespace OnlineStore.Api.Common;

/// <summary>
/// Доменна помилка конфлікту стану. HTTP-шар перетворює її на 409 ProblemDetails.
/// </summary>
public sealed class ConflictException(string message) : Exception(message);
