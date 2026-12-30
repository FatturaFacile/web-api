// <copyright file="IntegrationsApiKeysTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>API key management over HTTP: secrets, roles, validation and tenant isolation.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntegrationsApiKeysTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Keys = IntegrationsTestSupport.Keys;

    private const string Feed = "/api/v1/reporting/feed/contacts";

    /// <summary>A key is shown once, stored hashed, works on the feed, is rotated and revoked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lifecycle_SecretIsShownOnceAndStoredHashed()
    {
        var world = await factory.SeedCatalogWorldAsync("KeyLife");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var scopes = await owner.DataOfAsync("/api/v1/integrations/api-key-scopes");
        var created = await owner.CreateKeyAsync(ApiKeyScopes.ReportingRead);
        var id = created.GetProperty("id").GetGuid();
        var token = created.GetProperty("token").GetString()!;
        using var feed = await factory.WithKeyAsync(token, Feed);
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ApiKeys.IgnoreQueryFilters().SingleAsync(k => k.Id == id));
        var listed = await owner.DataOfAsync(Keys);
        using var rotatedResponse = await owner.PostJsonAsync($"{Keys}/{id}/rotate", new { });
        var rotated = await rotatedResponse.DataAsync(HttpStatusCode.Created);
        var replacement = rotated.GetProperty("token").GetString()!;
        using var oldToken = await factory.WithKeyAsync(token, Feed);
        using var newToken = await factory.WithKeyAsync(replacement, Feed);
        using var rotateRevoked = await owner.PostJsonAsync($"{Keys}/{id}/rotate", new { });
        var newId = rotated.GetProperty("id").GetGuid();
        using var revokedResponse = await owner.DeleteAtAsync($"{Keys}/{newId}");
        var revoked = await revokedResponse.DataAsync();
        using var afterRevoke = await factory.WithKeyAsync(replacement, Feed);
        var active = await owner.DataOfAsync($"{Keys}?filter[status][]=active");

        Assert.Contains(scopes.GetProperty("scopes").EnumerateArray(), s => string.Equals(s.GetString(), ApiKeyScopes.InvoicesWrite, StringComparison.Ordinal));
        Assert.StartsWith(ApiKeyTokens.Prefix, token, StringComparison.Ordinal);
        Assert.Equal(ApiKeyTokens.Hash(token), stored.KeyHash);
        Assert.Equal(world.Tenant, stored.TenantId);
        Assert.NotNull(stored.LastUsedAt);
        Assert.Equal(token[..ApiKeyTokens.DisplayLength], stored.Prefix);
        Assert.Equal(HttpStatusCode.OK, feed.StatusCode);
        Assert.False(listed[0].TryGetProperty("token", out _));
        Assert.False(listed[0].TryGetProperty("key_hash", out _));
        Assert.Equal(id, rotated.GetProperty("replaces").GetGuid());
        Assert.Equal(HttpStatusCode.Unauthorized, oldToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, newToken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rotateRevoked.StatusCode);
        Assert.Equal("revoked", revoked.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Unauthorized, afterRevoke.StatusCode);
        Assert.Equal(0, active.GetArrayLength());
    }

    /// <summary>A retry with the same idempotency key creates nothing and the store never holds the token.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Idempotency_ReplaysWithoutTheToken()
    {
        var world = await factory.SeedCatalogWorldAsync("KeyIdem");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { name = "Once", scopes = new[] { ApiKeyScopes.ClientsRead } };
        var idempotency = Guid.NewGuid().ToString("N");

        using var firstResponse = await owner.PostIdempotentAsync(Keys, body, idempotency);
        var first = await firstResponse.DataAsync(HttpStatusCode.Created);
        using var secondResponse = await owner.PostIdempotentAsync(Keys, body, idempotency);
        var second = await secondResponse.DataAsync(HttpStatusCode.Created);
        var token = first.GetProperty("token").GetString()!;
        var records = await factory.InGlobalScopeAsync(ctx => ctx.Set<IdempotencyRecord>().IgnoreQueryFilters().Where(r => r.Key == idempotency).ToListAsync());
        var count = await factory.InGlobalScopeAsync(ctx => ctx.ApiKeys.IgnoreQueryFilters().CountAsync(k => k.TenantId == world.Tenant));

        Assert.Equal(first.GetProperty("id").GetGuid(), second.GetProperty("id").GetGuid());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, second.GetProperty("token").ValueKind);
        Assert.DoesNotContain(token, Assert.Single(records).ResponseBody, StringComparison.Ordinal);
        Assert.Equal(1, count);
    }

    /// <summary>Only owners and admins manage keys, never of another tenant, and never beyond their own access.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Access_RolesScopesAndTenants()
    {
        var world = await factory.SeedCatalogWorldAsync("KeyRole");
        var (_, strangerEmail) = await factory.AddMemberAsync(world.Foreign, "KeyStranger", TenantRoles.Owner);
        var (_, limitedEmail) = await factory.AddMemberAsync(world.Tenant, "KeyLimited", TenantRoles.Admin, "deny:invoicing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(strangerEmail);
        using var limited = await factory.CreateBearerClientAsync(limitedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var key = await owner.CreateKeyAsync(ApiKeyScopes.InvoicesRead);
        var id = key.GetProperty("id").GetGuid();
        using var readerList = await reader.GetAtAsync(Keys);
        using var signedOut = await anonymous.GetAtAsync(Keys);
        var foreignList = await stranger.DataOfAsync(Keys);
        using var foreignRevoke = await stranger.DeleteAtAsync($"{Keys}/{id}");
        using var foreignRotate = await stranger.PostJsonAsync($"{Keys}/{id}/rotate", new { });
        using var beyondOwnAccess = await limited.PostJsonAsync(Keys, new { name = "x", scopes = new[] { ApiKeyScopes.InvoicesRead } });
        using var rotateBeyondOwnAccess = await limited.PostJsonAsync($"{Keys}/{id}/rotate", new { });
        using var unknownScope = await owner.PostJsonAsync(Keys, new { name = "x", scopes = new[] { "payroll:write" } });
        using var noName = await owner.PostJsonAsync(Keys, new { scopes = new[] { ApiKeyScopes.F24Read } });
        using var past = await owner.PostJsonAsync(Keys, new { name = "x", scopes = new[] { ApiKeyScopes.F24Read }, expires_at = "2000-01-01T00:00:00Z" });

        Assert.Equal(HttpStatusCode.Forbidden, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, signedOut.StatusCode);
        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignRevoke.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignRotate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, beyondOwnAccess.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rotateBeyondOwnAccess.StatusCode);
        Assert.True((await unknownScope.ReadJsonAsync()).HasError("scopes.0"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noName.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, past.StatusCode);
    }
}
