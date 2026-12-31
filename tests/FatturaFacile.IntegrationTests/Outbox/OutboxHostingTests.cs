// <copyright file="OutboxHostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Outbox;
using FatturaFacile.Application.Outbox;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>The background relay of the API host and the correlation id of its requests.</summary>
public sealed class OutboxHostingTests
{
    [Fact]
    public async Task HostedService_DeliversTheDueMessages()
    {
        await using var host = await OutboxTestHost.CreateAsync();
        _ = await host.SaveEventsAsync(host.Invoice());
        var delivered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var publisher = new InMemoryEventPublisher
        {
            OnPublish = (_, _) =>
            {
                delivered.TrySetResult();
                return Task.CompletedTask;
            },
        };
        using var service = Service(host.Relay(publisher), enabled: true);

        await service.StartAsync(CancellationToken.None);
        await delivered.Task.WaitAsync(TimeSpan.FromSeconds(30), TimeProvider.System);
        await service.StopAsync(CancellationToken.None);

        Assert.Single(publisher.Published);
    }

    [Fact]
    public async Task HostedService_DoesNothingWhenTheRelayIsDisabled()
    {
        await using var host = await OutboxTestHost.CreateAsync();
        using var service = Service(host.Relay(new InMemoryEventPublisher()), enabled: false);

        await service.StartAsync(CancellationToken.None);

        await service.ExecuteTask!.WaitAsync(TimeSpan.FromSeconds(30), TimeProvider.System);

        Assert.True(service.ExecuteTask.IsCompletedSuccessfully);
    }

    [Fact]
    public void CorrelationId_IsTheIdentifierOfTheRequest()
    {
        var accessor = new HttpContextAccessor { HttpContext = new DefaultHttpContext { TraceIdentifier = "request-1" } };

        Assert.Equal("request-1", new HttpCorrelationIdProvider(accessor).CorrelationId);
    }

    private static OutboxRelayHostedService Service(OutboxRelay relay, bool enabled) => new(
        relay,
        Options.Create(new OutboxOptions { RelayEnabled = enabled, PollingInterval = TimeSpan.FromMilliseconds(20) }),
        NullLogger<OutboxRelayHostedService>.Instance);
}
