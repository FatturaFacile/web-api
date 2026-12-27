// <copyright file="IdentityRolesApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Roles, rules, field policies, assignments, access review and session revocation over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class IdentityRolesApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Roles = "/api/v1/settings/roles";
    private const string Catalog = "/api/v1/settings/permissions/catalog";
    private const string Profile = "/api/v1/profile/permissions";
    private const string Review = "/api/v1/settings/access-review";

    /// <summary>A custom role is created, guarded by its entity tag, cloned with its parts and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CustomRole_FollowsItsLifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("IamRoles");
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "roles-member", TenantRoles.Member);
        var (_, foreignEmail) = await factory.AddMemberAsync(world.Foreign, "roles-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        using var foreign = await factory.CreateBearerClientAsync(foreignEmail);
        using var anonymous = factory.CreateClient();
        var body = new { name = "Cash desk", description = "Cash", permissions = new[] { "crm.contacts.view" } };

        using var catalog = await owner.GetAtAsync(Catalog);
        using var created = await owner.PostIdempotentAsync(Roles, body, "iam-role-0001");
        var id = (await created.DataAsync(HttpStatusCode.Created)).Id();
        var path = $"{Roles}/{id}";
        using var unknown = await owner.PostJsonAsync(Roles, new { name = "X", permissions = new[] { "nope.nope.view" } });
        using var invalid = await owner.PostJsonAsync(Roles, new { name = string.Empty });
        using var forbidden = await member.GetAtAsync(Roles);
        using var unauthenticated = await anonymous.GetAsync(new Uri(Roles, UriKind.Relative));
        using var hidden = await foreign.GetAtAsync(path);
        using var shown = await owner.GetAtAsync(path);
        var tag = shown.Headers.ETag!.Tag;
        using var updated = await owner.PutJsonAsync(path, new { name = "Cash desk 2" });
        using var stale = new HttpRequestMessage(HttpMethod.Put, path) { Content = JsonContent.Create(new { name = "Late" }) };
        _ = stale.Headers.TryAddWithoutValidation("If-Match", tag);
        using var refused = await owner.SendAsync(stale);
        using var rules = await owner.PutJsonAsync(path + "/abac-rules", new { rules = new[] { new { permission = "crm.contacts.view", effect = "deny", conditions = new[] { new { attribute = "context.hour", @operator = ">=", value = 23 } } } } });
        using var badRules = await owner.PutJsonAsync(path + "/abac-rules", new { rules = new[] { new { permission = "crm.contacts.view", effect = "maybe", conditions = Array.Empty<object>() } } });
        using var policies = await owner.PutJsonAsync(path + "/field-policies", new { policies = new[] { new { resource = "contacts", field = "iban", visibility = "masked", kind = "iban" } } });
        using var badPolicies = await owner.PutJsonAsync(path + "/field-policies", new { policies = new[] { new { resource = "contacts", field = "iban", visibility = "blurred" } } });
        using var readRules = await owner.GetAtAsync(path + "/abac-rules");
        using var readPolicies = await owner.GetAtAsync(path + "/field-policies");
        using var cloned = await owner.PostJsonAsync(path + "/clone", new { name = "Cash desk 2" });
        var copy = await cloned.DataAsync(HttpStatusCode.Created);
        using var listed = await owner.GetAtAsync(Roles);
        var system = (await listed.DataAsync()).EnumerateArray().First(r => string.Equals(r.GetProperty("key").GetString(), TenantRoles.Admin, StringComparison.Ordinal));
        using var readOnly = await owner.PutJsonAsync($"{Roles}/{system.Id()}", new { name = "Nope" });
        using var deleted = await owner.DeleteAsync(new Uri(path, UriKind.Relative));
        using var gone = await owner.GetAtAsync(path);

        Assert.True((await catalog.DataAsync()).GetProperty("catalog").TryGetProperty("settings", out _));
        Assert.Equal(HttpStatusCode.Conflict, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal("Cash desk 2", (await updated.DataAsync()).GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.PreconditionFailed, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, rules.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRules.StatusCode);
        Assert.Equal(HttpStatusCode.OK, policies.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPolicies.StatusCode);
        Assert.Equal(1, (await readRules.DataAsync()).GetArrayLength());
        Assert.Equal(1, (await readPolicies.DataAsync()).GetArrayLength());
        Assert.Equal("cash_desk_2", copy.GetProperty("key").GetString());
        Assert.Equal(1, copy.GetProperty("abac_rules").GetArrayLength());
        Assert.Equal(1, copy.GetProperty("field_policies").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>Assignments respect the escalation rules; access review and revocation act on members of the company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assignments_ReviewAndRevocation_AreGuarded()
    {
        var world = await factory.SeedCatalogWorldAsync("IamAssign");
        var (memberId, memberEmail) = await factory.AddMemberAsync(world.Tenant, "assign-member", TenantRoles.Member);
        var (strangerId, _) = await factory.AddMemberAsync(world.Foreign, "assign-foreign", TenantRoles.Owner);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var created = await owner.PostJsonAsync(Roles, new { name = "Reader", permissions = new[] { "settings.users.view" } });
        var roleId = (await created.DataAsync(HttpStatusCode.Created)).Id();
        var assignPath = $"/api/v1/settings/users/{memberId}/roles";
        using var before = await member.GetAtAsync(Review);
        using var assigned = await owner.PutJsonAsync(assignPath, new { role_ids = new[] { roleId } });
        using var after = await member.GetAtAsync(Review);
        using var profile = await member.GetAtAsync(Profile);
        using var inUse = await owner.DeleteAsync(new Uri($"{Roles}/{roleId}", UriKind.Relative));
        using var self = await owner.PutJsonAsync($"/api/v1/settings/users/{world.Owner}/roles", new { role_ids = new[] { roleId } });
        using var empty = await owner.PutJsonAsync(assignPath, new { role_ids = Array.Empty<Guid>() });
        using var unknownRole = await owner.PutJsonAsync(assignPath, new { role_ids = new[] { Guid.NewGuid() } });
        using var unknownCompany = await owner.PutJsonAsync(assignPath, new { role_ids = new[] { roleId }, company_id = Guid.NewGuid() });
        using var stranger = await owner.PutJsonAsync($"/api/v1/settings/users/{strangerId}/roles", new { role_ids = new[] { roleId } });
        using var forbidden = await member.PutJsonAsync($"/api/v1/settings/users/{world.Owner}/roles", new { role_ids = new[] { roleId } });
        using var ownSessions = await owner.PostJsonAsync($"/api/v1/settings/users/{world.Owner}/revoke-sessions", new { });
        using var foreignSessions = await owner.PostJsonAsync($"/api/v1/settings/users/{strangerId}/revoke-sessions", new { });
        using var revoked = await owner.PostJsonAsync($"/api/v1/settings/users/{memberId}/revoke-sessions", new { });
        using var signedOut = await member.GetAtAsync(Profile);

        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        Assert.Equal(HttpStatusCode.OK, assigned.StatusCode);
        Assert.True((await after.DataAsync()).GetArrayLength() >= 2);
        Assert.Contains("settings.users.view", (await profile.DataAsync()).GetProperty("permissions").EnumerateArray().Select(p => p.GetString()));
        Assert.Equal(HttpStatusCode.Conflict, inUse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, unknownRole.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCompany.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, ownSessions.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignSessions.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, signedOut.StatusCode);
    }
}
