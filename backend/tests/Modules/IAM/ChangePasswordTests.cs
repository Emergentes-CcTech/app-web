using System.Net;
using System.Text.Json;
using IoBuild.Api.IAM.Domain.Model.Aggregates;
using IoBuild.Api.IAM.Infrastructure.Hashing;
using IoBuild.Api.Persistence;
using Microsoft.Extensions.DependencyInjection;
using static IoBuild.Modules.Tests.TestSupport.CoreBusinessTestSupport;

namespace IoBuild.Modules.Tests.IAM;

/// <summary>
/// Seguridad de la cuenta: el usuario cambia su propia contraseña confirmando la actual.
/// </summary>
[Trait("Context", "IAM")]
public sealed class ChangePasswordTests
{
    private const string Email = "cambio@example.test";
    private const string Current = "Actual123!";

    private static async Task<int> SeedAsync(CoreBusinessApiFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IoBuildDbContext>();
        var user = new IamUser { Email = Email, PasswordHash = new PasswordHasher().Hash(Current), Role = "PropertyManager" };
        db.IamUsers.Add(user);
        await db.SaveChangesAsync();
        return user.Id;
    }

    private static string Body(string current, string next) => JsonSerializer.Serialize(new { currentPassword = current, newPassword = next });

    private static async Task<HttpStatusCode> SignInAsync(HttpClient client, string password)
    {
        var response = await client.PostAsync("/api/v1/sessions", new StringContent(JsonSerializer.Serialize(new { email = Email, password }), System.Text.Encoding.UTF8, "application/json"));
        return response.StatusCode;
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response) =>
        JsonDocument.Parse(await response.Content.ReadAsStringAsync()).RootElement.TryGetProperty("code", out var code) ? code.GetString() : null;

    [Fact]
    public async Task Changes_the_password_and_the_new_one_signs_in()
    {
        await using var factory = new CoreBusinessApiFactory();
        using var client = factory.CreateClient();
        var id = await SeedAsync(factory);
        var token = Token(id, Email, "PropertyManager");

        var response = await SendAuthorizedAsync(client, HttpMethod.Patch, $"/api/v1/users/{id}/password", token, Body(Current, "Nueva456$"));

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, await SignInAsync(client, Current));
        Assert.Equal(HttpStatusCode.Created, await SignInAsync(client, "Nueva456$"));
    }

    [Fact]
    public async Task Rejects_a_wrong_current_password_a_weak_one_and_another_users_account()
    {
        await using var factory = new CoreBusinessApiFactory();
        using var client = factory.CreateClient();
        var id = await SeedAsync(factory);
        var token = Token(id, Email, "PropertyManager");

        var wrong = await SendAuthorizedAsync(client, HttpMethod.Patch, $"/api/v1/users/{id}/password", token, Body("Otra123!", "Nueva456$"));
        Assert.Equal(HttpStatusCode.BadRequest, wrong.StatusCode);
        Assert.Equal("wrong_current_password", await CodeAsync(wrong));

        var weak = await SendAuthorizedAsync(client, HttpMethod.Patch, $"/api/v1/users/{id}/password", token, Body(Current, "debil"));
        Assert.Equal("weak_password", await CodeAsync(weak));

        var same = await SendAuthorizedAsync(client, HttpMethod.Patch, $"/api/v1/users/{id}/password", token, Body(Current, Current));
        Assert.Equal("same_as_current", await CodeAsync(same));

        var stranger = Token(id + 1, "otro@example.test", "PropertyManager");
        Assert.Equal(HttpStatusCode.Forbidden, (await SendAuthorizedAsync(client, HttpMethod.Patch, $"/api/v1/users/{id}/password", stranger, Body(Current, "Nueva456$"))).StatusCode);

        // La contraseña sigue siendo la original
        Assert.Equal(HttpStatusCode.Created, await SignInAsync(client, Current));
    }
}
