// <copyright file="PasskeysTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PasskeysTests(PasskeyFactory factory) : IClassFixture<PasskeyFactory>
{
    private const string Base = "/api/v1/auth/passkeys";

    [Fact]
    public async Task ManagementEndpoints_RequireAuthentication()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var id = Guid.NewGuid();

        using var list = await client.GetAtAsync(Base);
        using var options = await client.PostAsJsonAsync(Base + "/options", new { });
        using var register = await client.PostAsJsonAsync(Base, new { });
        using var rename = await PatchAsync(client, $"{Base}/{id}", new { name = "x" });
        using var delete = await client.DeleteAtAsync($"{Base}/{id}");

        Assert.Equal(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, options.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, register.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, rename.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, delete.StatusCode);
    }

    [Fact]
    public async Task Options_ReturnsACeremonyForTheSignedInUser()
    {
        var world = await factory.SeedIamWorldAsync("pk-options");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await client.PostAsJsonAsync(Base + "/options", new { });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.NotEqual(Guid.Empty, body.GetProperty("data").GetProperty("ceremony_id").GetGuid());
        Assert.Equal(world.MemberEmail, body.GetProperty("data").GetProperty("options").GetProperty("label").GetString());
    }

    [Fact]
    public async Task Register_StoresThePasskeyAndIssuesRecoveryCodesOnlyOnce()
    {
        var world = await factory.SeedIamWorldAsync("pk-register");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var first = await RegisterAsync(client, "cred-one", "Laptop");
        var firstBody = await first.ReadJsonAsync();
        using var second = await RegisterAsync(client, "cred-two", "Phone");
        var secondBody = await second.ReadJsonAsync();
        var list = await client.GetDataAsync(Base);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(10, firstBody.GetProperty("data").GetProperty("recovery_codes").GetArrayLength());
        Assert.Equal("Laptop", firstBody.GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.True(!secondBody.GetProperty("data").TryGetProperty("recovery_codes", out var codes) || codes.ValueKind == JsonValueKind.Null);
        Assert.Equal(2, list.GetArrayLength());
    }

    [Fact]
    public async Task Register_RejectsInvalidPayloadsUnverifiedCeremoniesAndDuplicates()
    {
        var world = await factory.SeedIamWorldAsync("pk-422");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PostAsJsonAsync(Base, new { });
        var emptyBody = await empty.ReadJsonAsync();
        using var unknownCeremony = await client.PostAsJsonAsync(Base, new { ceremony_id = Guid.NewGuid(), name = "Key", credential = new { id = "cred-x", response = new { } } });
        using var unverified = await RegisterAsync(client, "bad", "Key");
        using var ok = await RegisterAsync(client, "cred-dup", "Key");
        using var duplicate = await RegisterAsync(client, "cred-dup", "Again");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("ceremony_id"));
        Assert.True(emptyBody.HasError("name"));
        Assert.True(emptyBody.HasError("credential"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCeremony.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unverified.StatusCode);
        Assert.Equal(HttpStatusCode.Created, ok.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
    }

    [Fact]
    public async Task Register_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("pk-idem");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var options = await client.PostAsJsonAsync(Base + "/options", new { });
        var ceremony = (await options.ReadJsonAsync()).GetProperty("data").GetProperty("ceremony_id").GetGuid();
        var key = Guid.NewGuid().ToString("N");
        var body = new { ceremony_id = ceremony, name = "Key", credential = new { id = "cred-idem", response = new { } } };

        using var first = await client.PostIdempotentAsync(Base, body, key);
        using var replay = await client.PostIdempotentAsync(Base, body, key);
        var list = await client.GetDataAsync(Base);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("pk-419");
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(world.MemberEmail);

        using var response = await client.PostAsJsonAsync(Base + "/options", new { });

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Fact]
    public async Task Rename_ChangesTheNameAndValidatesIt()
    {
        var world = await factory.SeedIamWorldAsync("pk-rename");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(client, "cred-rename", "Old");
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var renamed = await PatchAsync(client, $"{Base}/{id}", new { name = "  New name  " });
        using var empty = await PatchAsync(client, $"{Base}/{id}", new { name = " " });
        using var tooLong = await PatchAsync(client, $"{Base}/{id}", new { name = new string('x', 121) });
        using var unknown = await PatchAsync(client, $"{Base}/{Guid.NewGuid()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal("New name", (await renamed.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Passkeys_AreIsolatedPerUser()
    {
        var world = await factory.SeedIamWorldAsync("pk-iso");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await RegisterAsync(member, "cred-iso", "Mine");
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        var ownersList = await owner.GetDataAsync(Base);
        using var rename = await PatchAsync(owner, $"{Base}/{id}", new { name = "stolen" });
        using var delete = await owner.DeleteAtAsync($"{Base}/{id}");
        var membersList = await member.GetDataAsync(Base);

        Assert.Equal(0, ownersList.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, rename.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("Mine", membersList[0].GetProperty("name").GetString());
    }

    [Fact]
    public async Task Delete_RevokesThePasskeyOnce()
    {
        var world = await factory.SeedIamWorldAsync("pk-delete");
        using var client = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(client, "cred-delete", "Key");
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var first = await client.DeleteAtAsync($"{Base}/{id}");
        using var second = await client.DeleteAtAsync($"{Base}/{id}");
        var list = await client.GetDataAsync(Base);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task Login_SignsTheOwnerInWithBearerTokens()
    {
        var world = await factory.SeedIamWorldAsync("pk-login");
        using var registered = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(registered, "cred-login", "Key");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var tokens = await LoginAsync(anonymous, "cred-login");
        anonymous.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var profile = await anonymous.GetAtAsync("/api/v1/auth/profile");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Bearer", tokens.GetProperty("tokenType").GetString());
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(world.MemberEmail, (await profile.ReadJsonAsync()).GetProperty("data").GetProperty("email").GetString());
    }

    [Fact]
    public async Task Login_RejectsUnknownCredentialsReplayedCeremoniesAndInvalidPayloads()
    {
        var world = await factory.SeedIamWorldAsync("pk-login-422");
        using var registered = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(registered, "cred-known", "Key");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var ceremony = await BeginLoginAsync(anonymous);

        using var unknown = await anonymous.PostAsJsonAsync(Base + "/login", new { ceremony_id = ceremony, credential = new { id = "cred-unknown", response = new { } } });
        using var replay = await anonymous.PostAsJsonAsync(Base + "/login", new { ceremony_id = ceremony, credential = new { id = "cred-known", response = new { } } });
        using var invalid = await anonymous.PostAsJsonAsync(Base + "/login", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replay.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Login_IsForbiddenForInactiveAccountsAndRevokedPasskeysAreIgnored()
    {
        var world = await factory.SeedIamWorldAsync("pk-login-403");
        using var registered = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(registered, "cred-inactive", "Key");
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var revoked = await RegisterAsync(registered, "cred-revoked", "Old");
        var revokedId = (await revoked.ReadJsonAsync()).GetProperty("data").Id();
        using var revoke = await registered.DeleteAtAsync($"{Base}/{revokedId}");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var user = ctx.Users.Single(u => u.Email == world.MemberEmail);
            user.IsActive = false;
            return await ctx.SaveChangesAsync();
        });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var denied = await TryLoginAsync(anonymous, "cred-inactive");
        var ignored = await TryLoginAsync(anonymous, "cred-revoked");

        Assert.False(string.IsNullOrEmpty(id));
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, ignored);
    }

    [Fact]
    public async Task Login_WithCookiesRequiresTheCsrfToken()
    {
        var world = await factory.SeedIamWorldAsync("pk-login-cookie");
        using var registered = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var created = await RegisterAsync(registered, "cred-cookie", "Key");
        using var client = factory.CreateHttpsClient();
        var ceremony = await BeginLoginAsync(client);
        var body = new { ceremony_id = ceremony, credential = new { id = "cred-cookie", response = new { } } };

        using var withoutToken = await client.PostAsJsonAsync(Base + "/login?useCookies=true", body);
        var token = await client.FetchXsrfTokenAsync();
        using var request = new HttpRequestMessage(HttpMethod.Post, Base + "/login?useCookies=true") { Content = JsonContent.Create(new { ceremony_id = await BeginLoginAsync(client), credential = new { id = "cred-cookie", response = new { } } }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var accepted = await client.SendAsync(request);
        using var profile = await client.GetAtAsync("/api/v1/auth/profile");

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
    }

    private static Task<HttpResponseMessage> PatchAsync(HttpClient client, string path, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Patch, path) { Content = JsonContent.Create(body) };
        return client.SendAsync(request);
    }

    private static async Task<Guid> BeginLoginAsync(HttpClient client)
    {
        using var response = await client.PostAsJsonAsync(Base + "/login/options", new { });
        response.EnsureSuccessStatusCode();
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("ceremony_id").GetGuid();
    }

    private static async Task<JsonElement> LoginAsync(HttpClient client, string credentialId)
    {
        var ceremony = await BeginLoginAsync(client);
        using var response = await client.PostAsJsonAsync(Base + "/login", new { ceremony_id = ceremony, credential = new { id = credentialId, response = new { } } });
        response.EnsureSuccessStatusCode();
        return await response.ReadJsonAsync();
    }

    private static async Task<HttpStatusCode> TryLoginAsync(HttpClient client, string credentialId)
    {
        var ceremony = await BeginLoginAsync(client);
        using var response = await client.PostAsJsonAsync(Base + "/login", new { ceremony_id = ceremony, credential = new { id = credentialId, response = new { } } });
        return response.StatusCode;
    }

    private static async Task<HttpResponseMessage> RegisterAsync(HttpClient client, string credentialId, string name)
    {
        using var options = await client.PostAsJsonAsync(Base + "/options", new { });
        var ceremony = (await options.ReadJsonAsync()).GetProperty("data").GetProperty("ceremony_id").GetGuid();
        return await client.PostAsJsonAsync(Base, new { ceremony_id = ceremony, name, credential = new { id = credentialId, response = new { } } });
    }
}
