using System.ComponentModel.DataAnnotations;

namespace OnlineStore.Api.Features.Auth;

public sealed record RegisterRequest
{
    [Required(AllowEmptyStrings = false)]
    [EmailAddress]
    public string Email { get; init; } = default!;

    [Required(AllowEmptyStrings = false)]
    public string Password { get; init; } = default!;
}

public sealed record RegisterResponse(Guid Id, string Email);
