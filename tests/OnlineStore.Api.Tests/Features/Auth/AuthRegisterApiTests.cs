using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Api.Features.Auth;
using OnlineStore.Api.Tests.Common;
using OnlineStore.Api.Tests.Infrastructure;

namespace OnlineStore.Api.Tests.Features.Auth;

public sealed class AuthRegisterApiTests(ApiFactory factory) : IntegrationTestBase(factory)
{
    private const string ValidPassword = "Password1";

    [Fact]
    public async Task Register_ReturnsCreated_WhenRequestIsValid()
    {
        var email = NewEmail();

        var response = await Client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest { Email = email, Password = ValidPassword });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<RegisterResponse>();
        Assert.NotNull(body);
        Assert.NotEqual(Guid.Empty, body.Id);
        Assert.Equal(email, body.Email);
    }

    [Fact]
    public async Task Register_ReturnsValidationProblem_WhenPasswordIsWeak()
    {
        var response = await Client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest { Email = NewEmail(), Password = "password" });

        await ValidationProblemAssert.AssertHasFieldErrorAsync(response, "password");
    }

    [Fact]
    public async Task Register_ReturnsConflict_WhenEmailAlreadyExists()
    {
        var email = NewEmail();
        var first = await Client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest { Email = email, Password = ValidPassword });
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await Client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest { Email = email, Password = ValidPassword });

        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task Register_StoresPasswordOnlyAsHash()
    {
        var email = NewEmail();
        var response = await Client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest { Email = email, Password = ValidPassword });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var stored = await ExecuteDbContextAsync(async db =>
            await db.Users.AsNoTracking().SingleAsync(user => user.Email == email));

        Assert.False(string.IsNullOrWhiteSpace(stored.PasswordHash));
        Assert.NotEqual(ValidPassword, stored.PasswordHash);
        Assert.DoesNotContain(ValidPassword, stored.PasswordHash);
    }

    private static string NewEmail() => $"user-{Guid.NewGuid():N}@example.com";
}
