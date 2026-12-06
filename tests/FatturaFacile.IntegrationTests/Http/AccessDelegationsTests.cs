// <copyright file="AccessDelegationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AccessDelegationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_ListsAndRevokesADelegation()
    {
        var world = await factory.SeedIamWorldAsync("deleg-flow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var created = await client.CreateAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.MemberId, ["crm"]));
        var listed = await client.GetDataAsync(IamTestSupport.Delegations);
        using var revoke = await client.DeleteAtAsync($"{IamTestSupport.Delegations}/{created.Id()}");
        var afterwards = await client.GetDataAsync(IamTestSupport.Delegations);

        Assert.Equal("active", created.GetProperty("status").GetString());
        Assert.Equal("crm", created.GetProperty("modules")[0].GetString());
        Assert.Equal(world.OwnerId.ToString(), created.GetProperty("delegator").GetProperty("id").GetString());
        Assert.Single(listed.EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal("revoked", afterwards[0].GetProperty("status").GetString());
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedIamWorldAsync("deleg-idem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = IamTestSupport.DelegationBody(world.MemberId);

        using var first = await client.PostIdempotentAsync(IamTestSupport.Delegations, body, "deleg-1");
        using var replay = await client.PostIdempotentAsync(IamTestSupport.Delegations, body, "deleg-1");
        var listed = await client.GetDataAsync(IamTestSupport.Delegations);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Single(listed.EnumerateArray());
    }

    [Fact]
    public async Task Store_WithInvalidInput_ReturnsEveryError()
    {
        var world = await factory.SeedIamWorldAsync("deleg-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(IamTestSupport.Delegations, new { });
        using var foreignDelegate = await client.PostAsJsonAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.StrangerId));
        using var unknownModule = await client.PostAsJsonAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.MemberId, ["nope"]));
        using var reversed = await client.PostAsJsonAsync(IamTestSupport.Delegations, new { delegate_id = world.MemberId, starts_at = DateTime.UtcNow, ends_at = DateTime.UtcNow.AddDays(-1) });
        using var self = await client.PostAsJsonAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.OwnerId));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var key in new[] { "delegate_id", "starts_at", "ends_at" })
        {
            Assert.True((await empty.ReadJsonAsync()).HasError(key), key);
        }

        Assert.True((await foreignDelegate.ReadJsonAsync()).HasError("delegate_id"));
        Assert.True((await unknownModule.ReadJsonAsync()).HasError("modules.0"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("ends_at"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, self.StatusCode);
    }

    [Fact]
    public async Task Destroy_OfAnotherTenantsDelegation_IsNotFound()
    {
        var world = await factory.SeedIamWorldAsync("deleg-iso");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);
        var created = await owner.CreateAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.MemberId));

        using var response = await stranger.DeleteAtAsync($"{IamTestSupport.Delegations}/{created.Id()}");
        var foreign = await stranger.GetDataAsync(IamTestSupport.Delegations);
        using var unknown = await owner.DeleteAtAsync($"{IamTestSupport.Delegations}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Empty(foreign.EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Writes_AreForbiddenForMembers()
    {
        var world = await factory.SeedIamWorldAsync("deleg-403");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var store = await member.PostAsJsonAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.OwnerId));
        using var destroy = await member.DeleteAtAsync($"{IamTestSupport.Delegations}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, store.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, destroy.StatusCode);
    }

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var store = await client.PostAsJsonAsync(IamTestSupport.Delegations, new { });
        using var destroy = await client.DeleteAtAsync($"{IamTestSupport.Delegations}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Unauthorized, store.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, destroy.StatusCode);
    }

    [Fact]
    public async Task ADelegation_LendsTheAccessOfTheDelegatorUntilRevoked()
    {
        var world = await factory.SeedIamWorldAsync("deleg-gate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var before = await member.GetAtAsync(IamTestSupport.Policy);
        var created = await owner.CreateAsync(IamTestSupport.Delegations, IamTestSupport.DelegationBody(world.MemberId, ["system"]));
        using var during = await member.GetAtAsync(IamTestSupport.Policy);
        using var otherModule = await member.GetAtAsync("/api/v1/settings/security/posture");
        using var revoke = await owner.DeleteAtAsync($"{IamTestSupport.Delegations}/{created.Id()}");
        using var after = await member.GetAtAsync(IamTestSupport.Policy);

        Assert.Equal(HttpStatusCode.Forbidden, before.StatusCode);
        Assert.Equal(HttpStatusCode.OK, during.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherModule.StatusCode);
        Assert.Equal(HttpStatusCode.OK, revoke.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, after.StatusCode);
    }
}
