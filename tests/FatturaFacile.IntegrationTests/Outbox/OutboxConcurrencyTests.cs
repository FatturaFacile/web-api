// <copyright file="OutboxConcurrencyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>Two relays on the same outbox never skip a message and keep the order of each aggregate.</summary>
public sealed class OutboxConcurrencyTests
{
    private const int Aggregates = 6;

    private const int EventsPerAggregate = 4;

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task TwoRelays_DeliverEveryEventInTheOrderOfItsAggregate(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var raised = new List<(Guid Aggregate, Guid Event)>();
        foreach (var aggregate in Enumerable.Range(0, Aggregates).Select(_ => Guid.CreateVersion7()))
        {
            var events = Enumerable.Range(0, EventsPerAggregate).Select(_ => host.Invoice(aggregate)).ToArray();
            _ = await host.SaveEventsAsync(events);
            raised.AddRange(events.Select(e => (aggregate, e.EventId)));
        }

        var delivered = new ConcurrentQueue<EventEnvelope>();
        var publisher = new InMemoryEventPublisher
        {
            OnPublish = async (envelope, token) =>
            {
                await Task.Delay(2, token);
                delivered.Enqueue(envelope);
            },
        };

        for (var round = 0; round < EventsPerAggregate * 2 && delivered.Count < raised.Count; round++)
        {
            _ = await Task.WhenAll(Task.Run(() => host.Relay(publisher).RunAsync()), Task.Run(() => host.Relay(publisher).RunAsync()));
        }

        Assert.All(await host.MessagesAsync(), m => Assert.Equal(OutboxMessageStatus.Dispatched, m.Status));
        Assert.Equal(raised.Select(r => r.Event).Order(), delivered.Select(e => e.EventId).Order());
        foreach (var stream in raised.GroupBy(r => r.Aggregate, r => r.Event))
        {
            Assert.Equal(stream, delivered.Where(e => e.AggregateId == stream.Key).Select(e => e.EventId));
        }
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task OnlyOneOfTwoRelaysCanClaimAMessage(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        _ = await host.SaveEventsAsync(host.Invoice());

        var claims = await host.InTenantAsync(host.Tenant, async (_, services) =>
        {
            var store = services.GetRequiredService<IOutboxStore>();
            var now = host.Clock.GetUtcNow().UtcDateTime;
            var first = Assert.Single(await store.ListDueAsync(now, 10, deadLetterBlocks: true));
            var second = Assert.Single(await store.ListDueAsync(now, 10, deadLetterBlocks: true));
            return new[]
            {
                await store.TryClaimAsync(first, Guid.CreateVersion7(), now.AddMinutes(1), now),
                await store.TryClaimAsync(second, Guid.CreateVersion7(), now.AddMinutes(1), now),
                await store.TrySaveOutcomeAsync(second, Guid.CreateVersion7()),
            };
        });

        Assert.Equal([true, false, false], claims);
    }
}
