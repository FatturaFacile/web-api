// <copyright file="SignalRRealtimePublisherTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Realtime;
using FatturaFacile.Application.Realtime;
using Microsoft.AspNetCore.SignalR;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class SignalRRealtimePublisherTests
{
    private static readonly Guid Id = Guid.NewGuid();

    [Fact]
    public async Task Notifications_GoToTheUserGroupOnly()
    {
        var (publisher, sent) = Create();
        var payload = new NotificationsChangedEvent(3, null);

        await publisher.PublishNotificationsChangedAsync(Id, payload, CancellationToken.None);

        var (group, method, args) = Assert.Single(sent);
        Assert.Equal(("user:" + Id.ToString("D"), "NotificationsChanged"), (group, method));
        Assert.Same(payload, Assert.Single(args));
    }

    [Fact]
    public async Task TenantEvents_GoToTheTenantGroup()
    {
        var (publisher, sent) = Create();

        await publisher.PublishTranslationsUpdatedAsync(Id, new TranslationsUpdatedEvent(["it"], ["a.b"]), CancellationToken.None);
        await publisher.PublishSalesPipelineChangedAsync(Id, new SalesPipelineChangedEvent(Id, "moved", null, null, null), CancellationToken.None);
        await publisher.PublishOcrInboxChangedAsync(Id, new OcrInboxChangedEvent("job", "ready", "invoice", 0.9), CancellationToken.None);

        Assert.Equal(["TranslationsUpdated", "SalesPipelineChanged", "OcrInboxChanged"], sent.Select(s => s.Method));
        Assert.All(sent, s => Assert.Equal("tenant:" + Id.ToString("D"), s.Group));
    }

    [Fact]
    public async Task NullPayload_Throws()
    {
        var (publisher, _) = Create();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => publisher.PublishOcrInboxChangedAsync(Id, null!, CancellationToken.None));
    }

    [Fact]
    public void Payloads_SerializeAsCamelCase()
    {
        var options = new JsonSerializerOptions(JsonSerializerDefaults.Web) { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        var json = JsonSerializer.Serialize(new SalesPipelineChangedEvent(Id, "won", Id, null, null), options);

        Assert.Contains("\"opportunityId\"", json, StringComparison.Ordinal);
        Assert.Contains("\"actorUserId\":null", json, StringComparison.Ordinal);
    }

    private static (SignalRRealtimePublisher Publisher, List<(string Group, string Method, object?[] Args)> Sent) Create()
    {
        var sent = new List<(string, string, object?[])>();
        var proxy = new Mock<IClientProxy>();
        _ = proxy.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        var clients = new Mock<IHubClients>();
        var hub = new Mock<IHubContext<RealtimeHub>>();
        _ = hub.SetupGet(h => h.Clients).Returns(clients.Object);
        _ = clients.Setup(c => c.Group(It.IsAny<string>())).Returns<string>(group =>
        {
            var groupProxy = new Mock<IClientProxy>();
            _ = groupProxy.Setup(p => p.SendCoreAsync(It.IsAny<string>(), It.IsAny<object?[]>(), It.IsAny<CancellationToken>()))
                .Callback<string, object?[], CancellationToken>((method, args, _) => sent.Add((group, method, args)))
                .Returns(Task.CompletedTask);
            return groupProxy.Object;
        });
        return (new SignalRRealtimePublisher(hub.Object), sent);
    }
}
