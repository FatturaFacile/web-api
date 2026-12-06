// <copyright file="ScimSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ScimSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    public static TheoryData<string> ReadPaths =>
    [
        ScimTestSupport.Settings,
        ScimTestSupport.Settings + "/group-mappings",
        ScimTestSupport.Settings + "/logs",
    ];

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task Anonymous_IsUnauthorized(string path)
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [MemberData(nameof(ReadPaths))]
    public async Task MemberAndAccountant_AreForbidden(string path)
    {
        var world = await factory.SeedIamWorldAsync("scim-403");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var asMember = await member.GetAtAsync(path);
        using var asReader = await reader.GetAtAsync(path);
        using var rotate = await member.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { });
        using var readerRotate = await reader.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { });

        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rotate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerRotate.StatusCode);
    }

    [Fact]
    public async Task Token_IsShownOnceAndOnlyItsHintIsReadBack()
    {
        var world = await factory.SeedIamWorldAsync("scim-token");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var before = await owner.GetDataAsync(ScimTestSupport.Settings);
        using var rotate = await owner.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { expires_in_days = 30 });
        var issued = (await rotate.ReadJsonAsync()).GetProperty("data");
        var after = await owner.GetDataAsync(ScimTestSupport.Settings);

        Assert.False(before.GetProperty("configured").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, rotate.StatusCode);
        Assert.Equal(64, issued.GetProperty("token").GetString()!.Length);
        Assert.True(after.GetProperty("configured").GetBoolean());
        Assert.Equal(issued.GetProperty("token_hint").GetString(), after.GetProperty("token_hint").GetString());
        Assert.False(after.TryGetProperty("token", out _));
        Assert.NotEqual(JsonValueKind.Null, after.GetProperty("expires_at").ValueKind);
    }

    [Fact]
    public async Task Rotation_InvalidatesThePreviousTokenAndRevocationStopsTheNewOne()
    {
        var world = await factory.SeedIamWorldAsync("scim-rotate");
        var first = await factory.IssueScimTokenAsync(world.OwnerEmail);
        var second = await factory.IssueScimTokenAsync(world.OwnerEmail);
        using var withFirst = factory.CreateScimClient(first);
        using var withSecond = factory.CreateScimClient(second);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var oldToken = await withFirst.GetAtAsync(ScimTestSupport.Root + "/Users");
        using var newToken = await withSecond.GetAtAsync(ScimTestSupport.Root + "/Users");
        using var revoke = await owner.DeleteAtAsync(ScimTestSupport.Settings + "/token");
        using var afterRevoke = await withSecond.GetAtAsync(ScimTestSupport.Root + "/Users");
        var status = await owner.GetDataAsync(ScimTestSupport.Settings);

        Assert.Equal(HttpStatusCode.Unauthorized, oldToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, afterRevoke.StatusCode);
        Assert.False(status.GetProperty("configured").GetBoolean());
    }

    [Fact]
    public async Task Rotation_WithAnInvalidLifetime_ReturnsValidationErrors()
    {
        var world = await factory.SeedIamWorldAsync("scim-422");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { expires_in_days = 0 });
        using var tooLong = await owner.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { expires_in_days = 731 });
        using var wrongType = await owner.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { expires_in_days = "soon" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("expires_in_days"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Rotation_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("scim-idem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await owner.PostIdempotentAsync(ScimTestSupport.Settings + "/token", new { }, key);
        using var second = await owner.PostIdempotentAsync(ScimTestSupport.Settings + "/token", new { }, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.True(second.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("token").GetString(),
            (await second.ReadJsonAsync()).GetProperty("data").GetProperty("token").GetString());
    }

    [Fact]
    public async Task GroupMappings_AreCreatedUpdatedListedAndRemoved()
    {
        var world = await factory.SeedIamWorldAsync("scim-map");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string path = ScimTestSupport.Settings + "/group-mappings";

        using var created = await owner.PutAsJsonAsync(path, new { group_name = "Finance", role = "accountant" });
        using var updated = await owner.PutAsJsonAsync(path, new { group_name = "finance", role = "admin" });
        var rows = await owner.GetDataAsync(path);
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var removed = await owner.DeleteAtAsync($"{path}/{id}");
        using var again = await owner.DeleteAtAsync($"{path}/{id}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Equal("admin", rows[0].GetProperty("role").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task GroupMappings_RejectInvalidPayloads()
    {
        var world = await factory.SeedIamWorldAsync("scim-map-422");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        const string path = ScimTestSupport.Settings + "/group-mappings";

        using var empty = await owner.PutAsJsonAsync(path, new { });
        using var badRole = await owner.PutAsJsonAsync(path, new { group_name = "Everyone", role = "owner" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("group_name"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRole.StatusCode);
        Assert.True((await badRole.ReadJsonAsync()).HasError("role"));
    }

    [Fact]
    public async Task GroupMappings_AreIsolatedPerTenant()
    {
        var world = await factory.SeedIamWorldAsync("scim-map-iso");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        const string path = ScimTestSupport.Settings + "/group-mappings";
        using var created = await owner.PutAsJsonAsync(path, new { group_name = "Finance", role = "accountant" });
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();

        var foreign = await stranger.GetDataAsync(path);
        using var foreignDelete = await stranger.DeleteAtAsync($"{path}/{id}");
        var own = await owner.GetDataAsync(path);

        Assert.Equal(0, foreign.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(1, own.GetArrayLength());
    }

    [Fact]
    public async Task Logs_ListTheProvisioningActivityAndValidateTheFilters()
    {
        var world = await factory.SeedIamWorldAsync("scim-logs");
        var token = await factory.IssueScimTokenAsync(world.OwnerEmail);
        using var scim = factory.CreateScimClient(token);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await scim.CreateScimUserAsync($"logged-{Guid.NewGuid():N}@api.test");

        var all = await owner.GetDataAsync(ScimTestSupport.Settings + "/logs");
        var groups = await owner.GetDataAsync(ScimTestSupport.Settings + "/logs?resource=group");
        using var invalid = await owner.GetAtAsync(ScimTestSupport.Settings + "/logs?status=maybe&per_page=1");
        var status = await owner.GetDataAsync(ScimTestSupport.Settings);

        Assert.Equal(1, all.GetProperty("total").GetInt32());
        Assert.Equal("create", all.GetProperty("items")[0].GetProperty("operation").GetString());
        Assert.Equal(0, groups.GetProperty("total").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(1, status.GetProperty("sync").GetProperty("success").GetInt32());
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("scim-419");
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(world.OwnerEmail);

        using var response = await client.PostAsJsonAsync(ScimTestSupport.Settings + "/token", new { });

        Assert.Equal(419, (int)response.StatusCode);
    }
}
