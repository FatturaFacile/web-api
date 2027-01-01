// <copyright file="TenantMemberAdministrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Members, invitations, access options and plan limits over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class TenantMemberAdministrationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Users = "/api/v1/settings/users";
    private const string Invitations = "/api/v1/settings/invitations";

    /// <summary>A registered account is added, changed, suspended, reactivated, unlocked and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Member_FollowsItsLifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("Members");
        var (_, outsider) = await factory.AddMemberAsync(world.Foreign, "members-outsider", TenantRoles.Member);
        var (_, clerk) = await factory.AddMemberAsync(world.Tenant, "members-clerk", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(clerk);

        using var added = await owner.PostJsonAsync(Users, new { email = outsider, role = "accountant", modules = new { crm = "read" } });
        var id = (await added.DataAsync(HttpStatusCode.Created)).Id();
        var path = $"{Users}/{id}";
        using var again = await owner.PostJsonAsync(Users, new { email = outsider });
        using var unknown = await owner.PostJsonAsync(Users, new { email = "nobody@example.test" });
        using var forbidden = await member.PostJsonAsync(Users, new { email = outsider });
        using var badModule = await owner.PutJsonAsync(path, new { modules = new { nope = "read" } });
        using var updated = await owner.PutJsonAsync(path, new { role = "secretary" });
        using var suspended = await owner.PostJsonAsync(path + "/suspend", new { });
        using var reactivated = await owner.PostJsonAsync(path + "/reactivate", new { });
        using var unlocked = await owner.PostJsonAsync(path + "/unlock", new { });
        using var removed = await owner.DeleteAsync(new Uri(path, UriKind.Relative));
        using var gone = await owner.PostJsonAsync(path + "/suspend", new { });

        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badModule.StatusCode);
        Assert.Equal("secretary", (await updated.DataAsync()).GetProperty("role").GetString());
        Assert.Equal(HttpStatusCode.OK, suspended.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reactivated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, unlocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    /// <summary>An invitation is listed, sent again and revoked; the choices and limits are readable.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Invitation_FollowsItsLifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("Invites");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var options = await owner.GetAtAsync("/api/v1/settings/access-options");
        using var limits = await owner.GetAtAsync("/api/v1/settings/access/limits");
        using var created = await owner.PostJsonAsync(Invitations, new { email = "Invitee@example.test", role = "member" });
        var id = (await created.DataAsync(HttpStatusCode.Created)).Id();
        using var asOwner = await owner.PostJsonAsync(Invitations, new { email = "boss@example.test", role = "owner" });
        using var resent = await owner.PostJsonAsync($"{Invitations}/{id}/resend", new { });
        using var listed = await owner.GetAtAsync(Invitations);
        using var revoked = await owner.DeleteAsync(new Uri($"{Invitations}/{id}", UriKind.Relative));
        using var closed = await owner.PostJsonAsync($"{Invitations}/{id}/resend", new { });

        Assert.Contains("owner", (await options.DataAsync()).GetProperty("roles").EnumerateArray().Select(r => r.GetString()));
        Assert.True((await limits.DataAsync()).GetProperty("active_users").GetInt32() > 0);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, asOwner.StatusCode);
        Assert.Equal(HttpStatusCode.OK, resent.StatusCode);
        Assert.Equal("invitee@example.test", (await listed.DataAsync())[0].GetProperty("email").GetString());
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, closed.StatusCode);
    }
}
