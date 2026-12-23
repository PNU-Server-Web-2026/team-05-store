using Microsoft.AspNetCore.Identity;
using OnlineStore.Api.Common;

namespace OnlineStore.Api.Features.Auth;

public sealed class AuthService(UserManager<User> users) : IAuthService
{
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var email = request.Email.Trim();
        var user = new User
        {
            UserName = email,
            Email = email
        };

        var result = await users.CreateAsync(user, request.Password);
        if (result.Succeeded)
        {
            return new RegisterResponse(user.Id, user.Email!);
        }

        if (result.Errors.Any(error =>
                error.Code is "DuplicateEmail" or "DuplicateUserName"))
        {
            throw new ConflictException("User with this email already exists.");
        }

        var passwordErrors = result.Errors
            .Where(error => error.Code.StartsWith("Password", StringComparison.Ordinal))
            .Select(error => error.Description)
            .ToArray();
        if (passwordErrors.Length > 0)
        {
            throw new RequestValidationException("password", string.Join(" ", passwordErrors));
        }

        var first = result.Errors.First();
        throw new RequestValidationException("email", first.Description);
    }
}
