// <copyright file="RealtimeRegistrationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Realtime;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Application.Realtime;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RealtimeRegistrationTests
{
    [Fact]
    public void HubRoute_IsTreatedAsReadOnlySafe()
    {
        var hub = new Endpoint(_ => Task.CompletedTask, new EndpointMetadataCollection(new EndpointNameMetadata(RealtimeHubSettings.EndpointName)), "hub");

        Assert.True(TenantContextMiddleware.IsReadOnlySafeRoute(hub, new TenancyOptions()));
    }

    [Fact]
    public void CorsAllowsTheSignalRClientHeader() => Assert.Contains("X-SignalR-User-Agent", CorsSettings.AllowedHeaders);

    [Fact]
    public void HubIsMappedUnderApiAndGroupsAreStable()
    {
        Assert.StartsWith("/api/", RealtimeHubSettings.Path, StringComparison.Ordinal);
        Assert.Equal("NotificationsChanged", RealtimeEventNames.NotificationsChanged);
        Assert.Equal("TranslationsUpdated", RealtimeEventNames.TranslationsUpdated);
        Assert.Equal("SalesPipelineChanged", RealtimeEventNames.SalesPipelineChanged);
        Assert.Equal("OcrInboxChanged", RealtimeEventNames.OcrInboxChanged);
        var id = Guid.NewGuid();
        Assert.Equal("tenant:" + id.ToString("D"), RealtimeGroups.Tenant(id));
        Assert.Equal("user:" + id.ToString("D"), RealtimeGroups.User(id));
    }
}
