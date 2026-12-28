// <copyright file="RealtimeHubTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Claims;
using FatturaFacile.Api.Realtime;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Realtime;
using FatturaFacile.Domain.Platform;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Connections.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RealtimeHubTests
{
    [Fact]
    public async Task OnConnected_JoinsTheTenantAndTheUserGroups()
    {
        var userId = Guid.CreateVersion7();
        var tenant = new Tenant("Acme", "Acme Srl");
        var groups = new Mock<IGroupManager>();
        var hub = CreateHub(groups, "conn-1", userId, tenant);

        await hub.OnConnectedAsync();

        groups.Verify(g => g.AddToGroupAsync("conn-1", $"tenant:{tenant.Id:D}", It.IsAny<CancellationToken>()), Times.Once);
        groups.Verify(g => g.AddToGroupAsync("conn-1", $"user:{userId:D}", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task OnConnected_TwoTenants_NeverShareAGroup()
    {
        var tenantA = new Tenant("A", "A Srl");
        var tenantB = new Tenant("B", "B Srl");
        var joined = new List<(string Connection, string Group)>();
        var groups = new Mock<IGroupManager>();
        _ = groups.Setup(g => g.AddToGroupAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Callback<string, string, CancellationToken>((connection, group, _) => joined.Add((connection, group)))
            .Returns(Task.CompletedTask);

        await CreateHub(groups, "a", Guid.CreateVersion7(), tenantA).OnConnectedAsync();
        await CreateHub(groups, "b", Guid.CreateVersion7(), tenantB).OnConnectedAsync();

        var groupsOfA = joined.Where(j => string.Equals(j.Connection, "a", StringComparison.Ordinal)).Select(j => j.Group).ToHashSet(StringComparer.Ordinal);
        var groupsOfB = joined.Where(j => string.Equals(j.Connection, "b", StringComparison.Ordinal)).Select(j => j.Group).ToHashSet(StringComparer.Ordinal);
        Assert.Equal(2, groupsOfA.Count);
        Assert.Equal(2, groupsOfB.Count);
        Assert.Empty(groupsOfA.Intersect(groupsOfB, StringComparer.Ordinal));
        Assert.Contains(RealtimeGroups.Tenant(tenantA.Id), groupsOfA);
        Assert.DoesNotContain(RealtimeGroups.Tenant(tenantA.Id), groupsOfB);
    }

    [Fact]
    public async Task OnConnected_WithoutTenantContext_AbortsAndJoinsNothing()
    {
        var groups = new Mock<IGroupManager>();
        var context = new Mock<HubCallerContext>();
        _ = context.SetupGet(c => c.ConnectionId).Returns("conn");
        _ = context.SetupGet(c => c.User).Returns(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())], "test")));
        UseHttpContext(context, new DefaultHttpContext());
        var hub = new RealtimeHub { Context = context.Object, Groups = groups.Object };

        await hub.OnConnectedAsync();

        context.Verify(c => c.Abort(), Times.Once);
        groups.Verify(g => g.AddToGroupAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void ResolveIdentity_WithInvalidUserClaim_ReturnsNull()
    {
        var http = new DefaultHttpContext();
        http.Features.Set(new TenantContext(new Tenant("T", "T Srl"), new TenantMembership(Guid.NewGuid(), Guid.NewGuid()), null, BranchScope.Unrestricted));
        var context = new Mock<HubCallerContext>();
        _ = context.SetupGet(c => c.User).Returns(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, "not-a-guid")], "test")));
        UseHttpContext(context, http);

        Assert.Null(RealtimeHub.ResolveIdentity(context.Object));
    }

    /// <summary>Provides the HTTP context through the features: GetHttpContext() is an extension method and cannot be mocked.</summary>
    /// <param name="context">The mocked hub caller context.</param>
    /// <param name="http">The HTTP context to expose.</param>
    private static void UseHttpContext(Mock<HubCallerContext> context, HttpContext http)
    {
        var features = new FeatureCollection();
        features.Set<IHttpContextFeature>(new HttpContextFeature { HttpContext = http });
        _ = context.SetupGet(c => c.Features).Returns(features);
    }

    private static RealtimeHub CreateHub(Mock<IGroupManager> groups, string connectionId, Guid userId, Tenant tenant)
    {
        var http = new DefaultHttpContext();
        http.Features.Set(new TenantContext(tenant, new TenantMembership(tenant.Id, userId), null, BranchScope.Unrestricted));
        var context = new Mock<HubCallerContext>();
        _ = context.SetupGet(c => c.ConnectionId).Returns(connectionId);
        _ = context.SetupGet(c => c.User).Returns(new ClaimsPrincipal(new ClaimsIdentity([new Claim(ClaimTypes.NameIdentifier, userId.ToString())], "test")));
        _ = context.SetupGet(c => c.ConnectionAborted).Returns(CancellationToken.None);
        UseHttpContext(context, http);
        return new RealtimeHub
        {
            Context = context.Object,
            Groups = groups.Object,
            Clients = new Mock<IHubCallerClients>().Object,
        };
    }

    private sealed class HttpContextFeature : IHttpContextFeature
    {
        public HttpContext? HttpContext { get; set; }
    }
}
