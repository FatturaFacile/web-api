// <copyright file="SessionRevocationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SessionRevocationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Profile = "/api/v1/auth/profile";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var list = await client.GetAtAsync(AuthFlowSupport.Sessions);
        using var others = await client.PostAsJsonAsync(AuthFlowSupport.Sessions + "/revoke-others", new { current_password = TestData.Password });
        using var destroy = await client.DeleteAtAsync($"{AuthFlowSupport.Sessions}/token/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, list.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, others.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, destroy.StatusCode);
    }

    [Fact]
    public async Task Login_RegistersASession_MarkedAsCurrent()
    {
        var world = await factory.SeedIamWorldAsync("ses-list");
        using var client = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-a");

        var sessions = await client.GetDataAsync(AuthFlowSupport.Sessions);
        var alias = await client.GetDataAsync("/api/v1/profile/sessions");

        Assert.Equal(1, sessions.GetArrayLength());
        Assert.Equal("token", sessions[0].GetProperty("kind").GetString());
        Assert.True(sessions[0].GetProperty("current").GetBoolean());
        Assert.Equal("agent-a", sessions[0].GetProperty("user_agent").GetString());
        Assert.Equal(1, alias.GetArrayLength());
    }

    [Fact]
    public async Task DeletingASession_MakesItsTokenAnswerSessionRevoked()
    {
        var world = await factory.SeedIamWorldAsync("ses-delete");
        using var first = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-a");
        using var second = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-b");
        var other = OtherSession(await first.GetDataAsync(AuthFlowSupport.Sessions));

        using var wrongKind = await first.DeleteAtAsync($"{AuthFlowSupport.Sessions}/session/{other}");
        using var revoked = await first.DeleteAtAsync($"{AuthFlowSupport.Sessions}/token/{other}");
        using var again = await first.DeleteAtAsync($"{AuthFlowSupport.Sessions}/token/{other}");
        using var secondProfile = await second.GetAtAsync(Profile);
        using var firstProfile = await first.GetAtAsync(Profile);

        Assert.Equal(HttpStatusCode.NotFound, wrongKind.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, secondProfile.StatusCode);
        Assert.Equal("session_revoked", (await secondProfile.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, firstProfile.StatusCode);
    }

    [Fact]
    public async Task ProfileAlias_RevokesAnySessionKind()
    {
        var world = await factory.SeedIamWorldAsync("ses-alias");
        using var first = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-a");
        using var second = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-b");
        var other = OtherSession(await first.GetDataAsync(AuthFlowSupport.Sessions));

        using var revoked = await first.DeleteAtAsync($"/api/v1/profile/sessions/{other}");
        using var secondProfile = await second.GetAtAsync(Profile);

        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, secondProfile.StatusCode);
    }

    [Fact]
    public async Task Sessions_CannotBeRevokedByAnotherUser_OrWhenUnknown()
    {
        var world = await factory.SeedIamWorldAsync("ses-foreign");
        using var owner = await factory.CreateAgentClientAsync(world.OwnerEmail, "agent-a");
        using var stranger = await factory.CreateAgentClientAsync(world.StrangerEmail, "agent-s");
        var ownerSession = (await owner.GetDataAsync(AuthFlowSupport.Sessions))[0].GetProperty("id").GetString();

        using var foreign = await stranger.DeleteAtAsync($"{AuthFlowSupport.Sessions}/token/{ownerSession}");
        using var aliasForeign = await stranger.DeleteAtAsync($"/api/v1/profile/sessions/{ownerSession}");
        using var unknown = await stranger.DeleteAtAsync($"{AuthFlowSupport.Sessions}/token/{Guid.NewGuid()}");
        using var stillValid = await owner.GetAtAsync(Profile);

        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, aliasForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillValid.StatusCode);
    }

    [Fact]
    public async Task RevokeOthers_RequiresThePassword_AndKeepsTheCurrentSession()
    {
        var world = await factory.SeedIamWorldAsync("ses-others");
        using var first = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-a");
        using var second = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-b");
        using var third = await factory.CreateAgentClientAsync(world.MemberEmail, "agent-c");

        using var wrong = await first.PostAsJsonAsync(AuthFlowSupport.Sessions + "/revoke-others", new { current_password = "wrong" });
        using var missing = await first.PostAsJsonAsync(AuthFlowSupport.Sessions + "/revoke-others", new { });
        using var revoked = await first.PostAsJsonAsync(AuthFlowSupport.Sessions + "/revoke-others", new { current_password = TestData.Password });
        using var secondProfile = await second.GetAtAsync(Profile);
        using var thirdProfile = await third.GetAtAsync(Profile);
        var remaining = await first.GetDataAsync(AuthFlowSupport.Sessions);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        Assert.True((await wrong.ReadJsonAsync()).HasError("current_password"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revoked.StatusCode);
        Assert.Equal(2, (await revoked.ReadJsonAsync()).GetProperty("data").GetProperty("revoked").GetInt32());
        Assert.Equal(HttpStatusCode.Unauthorized, secondProfile.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, thirdProfile.StatusCode);
        Assert.Equal(1, remaining.GetArrayLength());
    }

    [Fact]
    public async Task RevokeOthers_DoesNotTouchTheSessionsOfOtherUsers()
    {
        var world = await factory.SeedIamWorldAsync("ses-isolation");
        using var owner = await factory.CreateAgentClientAsync(world.OwnerEmail, "agent-a");
        using var stranger = await factory.CreateAgentClientAsync(world.StrangerEmail, "agent-s");

        using var revoked = await owner.PostAsJsonAsync(AuthFlowSupport.Sessions + "/revoke-others", new { current_password = TestData.Password });
        using var strangerProfile = await stranger.GetAtAsync(Profile);

        Assert.Equal(0, (await revoked.ReadJsonAsync()).GetProperty("data").GetProperty("revoked").GetInt32());
        Assert.Equal(HttpStatusCode.OK, strangerProfile.StatusCode);
    }

    private static string OtherSession(JsonElement sessions) =>
        sessions.EnumerateArray().Single(s => !s.GetProperty("current").GetBoolean()).GetProperty("id").GetString()!;
}
