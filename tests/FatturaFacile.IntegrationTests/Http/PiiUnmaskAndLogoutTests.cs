// <copyright file="PiiUnmaskAndLogoutTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PiiUnmaskAndLogoutTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    [Fact]
    public async Task Unmask_RequiresAuthenticationAndTheAuditModule()
    {
        var world = await factory.SeedIamWorldAsync("pii-403");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var asAnonymous = await anonymous.PostAsJsonAsync(IamAccessSupport.Unmask, Body());
        using var asMember = await member.PostAsJsonAsync(IamAccessSupport.Unmask, Body());

        Assert.Equal(HttpStatusCode.Unauthorized, asAnonymous.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
    }

    [Fact]
    public async Task Unmask_RevealsTheValueAndAuditsTheDisclosureWithoutIt()
    {
        var world = await factory.SeedIamWorldAsync("pii-200");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await owner.PostAsJsonAsync(IamAccessSupport.Unmask, Body());
        var audit = await owner.GetDataAsync("/api/v1/settings/security/audit?per_page=100&event_type=security.pii.unmasked");
        var entry = audit.GetProperty("items")[0];

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("secret-42", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("value").GetString());
        Assert.Equal("security.pii.unmasked", entry.GetProperty("event_type").GetString());
        Assert.Contains("Customer asked for a copy", entry.GetProperty("reason").GetString(), StringComparison.Ordinal);
        Assert.DoesNotContain("secret-42", entry.GetProperty("reason").GetString(), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Unmask_ValidatesTheRequestAndReportsUnknownFields()
    {
        var world = await factory.SeedIamWorldAsync("pii-422");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknownType = await owner.PostAsJsonAsync(IamAccessSupport.Unmask, Body(entityType: "invoice"));
        using var shortReason = await owner.PostAsJsonAsync(IamAccessSupport.Unmask, Body(justification: "too short"));
        using var unknownField = await owner.PostAsJsonAsync(IamAccessSupport.Unmask, Body(field: "nickname"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        Assert.True((await unknownType.ReadJsonAsync()).HasError("entity_type"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.True((await shortReason.ReadJsonAsync()).HasError("justification"));
        Assert.Equal(HttpStatusCode.NotFound, unknownField.StatusCode);
    }

    [Fact]
    public async Task Unmask_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("pii-idem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await owner.PostIdempotentAsync(IamAccessSupport.Unmask, Body(), key);
        using var second = await owner.PostIdempotentAsync(IamAccessSupport.Unmask, Body(), key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.True(second.Headers.Contains("Idempotent-Replayed"));
    }

    [Fact]
    public async Task Logout_RevokesTheServerSideSessionOfABearerToken()
    {
        var world = await factory.SeedIamWorldAsync("logout");
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var tokens = await client.LoginBearerAsync(world.OwnerEmail);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var before = await client.GetAtAsync("/api/v1/auth/profile");

        using var logout = await client.PostAsync(new Uri("/api/v1/auth/logout", UriKind.Relative), content: null);
        using var after = await client.GetAtAsync("/api/v1/auth/profile");
        using var sessions = await client.GetAtAsync("/api/v1/auth/sessions");

        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
        Assert.Equal("session_revoked", (await after.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, sessions.StatusCode);
    }

    private static object Body(string entityType = "contact", string field = "tax_id", string justification = "Customer asked for a copy of the record") =>
        new { entity_type = entityType, entity_id = "42", field, justification };
}
