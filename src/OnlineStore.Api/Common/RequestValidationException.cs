namespace OnlineStore.Api.Common;

/// <summary>
/// Помилка бізнес-валідації з ім'ям поля. HTTP-шар перетворює її на 400 ValidationProblem.
/// </summary>
public sealed class RequestValidationException(string field, string message) : Exception(message)
{
    public string Field { get; } = field;
}
