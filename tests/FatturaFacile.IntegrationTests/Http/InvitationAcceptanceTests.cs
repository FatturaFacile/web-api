// <copyright file="InvitationAcceptanceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvitationAcceptanceTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    [Fact]
    public async Task Preview_ShowsAPendingInvitationToAnAnonymousInvitee()
    {
        var world = await factory.SeedIamWorldAsync("inv-show");
        var email = $"new-{Guid.NewGuid():N}@api.test";
        var token = await factory.SeedInvitationAsync(world.TenantId, email);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync($"{IamAccessSupport.Invitations}/{token}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(email, data.GetProperty("email").GetString());
        Assert.Equal("member", data.GetProperty("role").GetString());
        Assert.Equal(world.TenantId.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.False(data.GetProperty("has_account").GetBoolean());
    }

    [Fact]
    public async Task Preview_ReportsAnExistingAccount()
    {
        var world = await factory.SeedIamWorldAsync("inv-has");
        var token = await factory.SeedInvitationAsync(world.TenantId, world.StrangerEmail);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var data = (await (await client.GetAtAsync($"{IamAccessSupport.Invitations}/{token}")).ReadJsonAsync()).GetProperty("data");

        Assert.True(data.GetProperty("has_account").GetBoolean());
    }

    [Fact]
    public async Task Preview_AnswersNotFoundForUnknownExpiredAndRevokedInvitations()
    {
        var world = await factory.SeedIamWorldAsync("inv-404");
        var expired = await factory.SeedInvitationAsync(world.TenantId, "expired@api.test", DateTime.UtcNow.AddMinutes(-5));
        var revoked = await factory.SeedInvitationAsync(world.TenantId, "revoked@api.test", revoked: true);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var unknown = await client.GetAtAsync($"{IamAccessSupport.Invitations}/{new string('a', 64)}");
        using var late = await client.GetAtAsync($"{IamAccessSupport.Invitations}/{expired}");
        using var gone = await client.GetAtAsync($"{IamAccessSupport.Invitations}/{revoked}");

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, late.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    [Fact]
    public async Task Accept_CreatesTheAccountJoinsTheTenantAndConsumesTheInvitation()
    {
        var world = await factory.SeedIamWorldAsync("inv-new");
        var email = $"joiner-{Guid.NewGuid():N}@api.test";
        var token = await factory.SeedInvitationAsync(world.TenantId, email);
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var accepted = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", IamAccessSupport.AcceptBody("Grace Hopper", TestData.Password));
        var data = (await accepted.ReadJsonAsync()).GetProperty("data");
        using var replay = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", IamAccessSupport.AcceptBody("Grace Hopper", TestData.Password));
        using var member = await factory.CreateBearerClientAsync(email);
        using var profile = await member.GetAtAsync("/api/v1/auth/profile");
        var tenant = (await profile.ReadJsonAsync()).GetProperty("data").GetProperty("active_tenant");

        Assert.Equal(HttpStatusCode.OK, accepted.StatusCode);
        Assert.True(data.GetProperty("account_created").GetBoolean());
        Assert.Equal(world.TenantId.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, replay.StatusCode);
        Assert.Equal(world.TenantId.ToString(), tenant.GetProperty("id").GetString());
        Assert.Equal("member", tenant.GetProperty("role").GetString());
    }

    [Fact]
    public async Task Accept_RequiresTheAccountDataAndAStrongPasswordFromANewInvitee()
    {
        var world = await factory.SeedIamWorldAsync("inv-422");
        var token = await factory.SeedInvitationAsync(world.TenantId, $"weak-{Guid.NewGuid():N}@api.test");
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", new { });
        using var weak = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", IamAccessSupport.AcceptBody("Grace", "weak"));
        using var mismatch = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", new { name = "Grace", password = TestData.Password, password_confirmation = "other" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("name"));
        Assert.True(emptyBody.HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, weak.StatusCode);
        Assert.True((await weak.ReadJsonAsync()).HasError("password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
    }

    [Fact]
    public async Task Accept_ForAnExistingAccountRequiresThatAccountToBeSignedIn()
    {
        var world = await factory.SeedIamWorldAsync("inv-403");
        var token = await factory.SeedInvitationAsync(world.TenantId, world.StrangerEmail);
        var path = $"{IamAccessSupport.Invitations}/{token}/accept";
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var other = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var invitee = await factory.CreateBearerClientAsync(world.StrangerEmail);

        using var asAnonymous = await anonymous.PostAsJsonAsync(path, new { });
        using var asOther = await other.PostAsJsonAsync(path, new { });
        using var asInvitee = await invitee.PostAsJsonAsync(path, new { });
        var data = (await asInvitee.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Forbidden, asAnonymous.StatusCode);
        Assert.Equal("invitation_sign_in_required", (await asAnonymous.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, asOther.StatusCode);
        Assert.Equal(HttpStatusCode.OK, asInvitee.StatusCode);
        Assert.False(data.GetProperty("account_created").GetBoolean());
        Assert.Equal(world.StrangerId.ToString(), data.GetProperty("user_id").GetString());
    }

    [Fact]
    public async Task Accept_RefusesAnInviteeWhoAlreadyBelongsToTheTenant()
    {
        var world = await factory.SeedIamWorldAsync("inv-member");
        var token = await factory.SeedInvitationAsync(world.TenantId, world.MemberEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var response = await member.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("invitation_already_member", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Accept_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("inv-idem");
        var token = await factory.SeedInvitationAsync(world.TenantId, world.StrangerEmail);

        // Stored responses belong to a user, so the invitee signs in first
        using var client = await factory.CreateBearerClientAsync(world.StrangerEmail);
        var key = Guid.NewGuid().ToString("N");
        var body = new { };

        using var first = await client.PostIdempotentAsync($"{IamAccessSupport.Invitations}/{token}/accept", body, key);
        using var second = await client.PostIdempotentAsync($"{IamAccessSupport.Invitations}/{token}/accept", body, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.True(second.Headers.Contains("Idempotent-Replayed"));
    }

    [Fact]
    public async Task Accept_WithACookieSessionWithoutCsrfTokenIsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("inv-419");
        var token = await factory.SeedInvitationAsync(world.TenantId, world.StrangerEmail);
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(world.StrangerEmail);

        using var response = await client.PostAsJsonAsync($"{IamAccessSupport.Invitations}/{token}/accept", new { });

        Assert.Equal(419, (int)response.StatusCode);
    }
}
