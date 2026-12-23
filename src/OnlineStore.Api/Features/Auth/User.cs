using Microsoft.AspNetCore.Identity;

namespace OnlineStore.Api.Features.Auth;

/// <summary>
/// Обліковий запис Identity. Id типу Guid, як і в решти сутностей API.
/// Пароль зберігається лише як PasswordHash.
/// </summary>
public class User : IdentityUser<Guid>
{
}
