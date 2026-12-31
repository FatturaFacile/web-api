// <copyright file="OutboxTransactionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>An event and the change it describes are committed together, and a committed event is never lost.</summary>
public sealed class OutboxTransactionTests
{
    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Save_WritesTheEventWithItsMetadata(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var sent = host.Invoice();

        _ = await host.SaveEventsAsync(sent);

        var message = Assert.Single(await host.MessagesAsync());
        Assert.Equal(
            (sent.EventId, host.Tenant, sent.AggregateId, InvoiceIssued.Name, 1, OutboxMessageStatus.Pending),
            (message.Id, message.TenantId!.Value, message.AggregateId, message.EventType, message.EventVersion, message.Status));
        Assert.Contains("\"invoice_number\":\"2026-0001\"", message.Payload, StringComparison.Ordinal);
        Assert.True(message.Sequence > 0);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Save_NumbersTheEventsOfAnAggregateInTheOrderTheyWereRaised(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var aggregate = Guid.CreateVersion7();
        var first = host.Invoice(aggregate);
        var second = host.Invoice(aggregate);
        var third = host.Invoice(aggregate);

        _ = await host.SaveEventsAsync(first, second);
        _ = await host.SaveEventsAsync(third);

        var messages = await host.MessagesAsync();
        Assert.Equal([first.EventId, second.EventId, third.EventId], messages.Select(m => m.Id));
        Assert.Equal(3, messages.Select(m => m.Sequence).Distinct().Count());
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task FailedSave_WritesNeitherTheChangeNorTheEvent(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var eventId = Guid.CreateVersion7();
        _ = await host.InTenantAsync(host.Tenant, async (context, _) =>
        {
            await context.InboxMessages.AddAsync(new InboxMessage { Id = Guid.CreateVersion7(), EventId = eventId, ConsumerName = "taken" });
            return await context.SaveChangesAsync();
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => host.InTenantAsync(host.Tenant, (context, services) =>
        {
            services.GetRequiredService<IDomainEventCollector>().Collect(host.Invoice());
            _ = context.InboxMessages.Add(new InboxMessage { Id = Guid.CreateVersion7(), EventId = eventId, ConsumerName = "taken" });
            return context.SaveChangesAsync();
        }));

        Assert.Empty(await host.MessagesAsync());
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task RolledBackTransaction_LeavesNoEvent(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);

        _ = await host.InTenantAsync(host.Tenant, async (context, services) =>
        {
            await using var transaction = await services.GetRequiredService<IUnitOfWork>().BeginTransactionAsync();
            services.GetRequiredService<IDomainEventCollector>().Collect(host.Invoice());
            _ = await context.SaveChangesAsync();
            return true;
        });

        Assert.Empty(await host.MessagesAsync());
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task CrashAfterTheCommit_LosesNoEvent(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        _ = await host.SaveEventsAsync(host.Invoice());

        // The relay claimed the message and died before it stored an outcome.
        _ = await host.InTenantAsync(host.Tenant, async (_, services) =>
        {
            var store = services.GetRequiredService<IOutboxStore>();
            var now = host.Clock.GetUtcNow().UtcDateTime;
            var candidate = Assert.Single(await store.ListDueAsync(now, 10, deadLetterBlocks: true));
            Assert.True(await store.TryClaimAsync(candidate, Guid.CreateVersion7(), now + host.Options.LeaseDuration, now));
            return true;
        });
        var publisher = new InMemoryEventPublisher();

        Assert.Equal(0, (await host.Relay(publisher).RunAsync()).Dispatched);
        host.Clock.Advance(host.Options.LeaseDuration);
        Assert.Equal(1, (await host.Relay(publisher).RunAsync()).Dispatched);

        var message = Assert.Single(await host.MessagesAsync());
        Assert.Equal(OutboxMessageStatus.Dispatched, message.Status);
        Assert.Null(message.ClaimToken);
        Assert.Equal(message.Id, Assert.Single(publisher.Published).EventId);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task EventsOfAnotherTenant_CannotBeWritten(string provider)
    {
        await using var host = await OutboxTestHost.CreateAsync(provider: provider);
        var other = await host.AddTenantAsync("Other");

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => host.InTenantAsync(host.Tenant, (context, services) =>
        {
            services.GetRequiredService<IDomainEventCollector>().Collect(host.Invoice(tenant: other));
            return context.SaveChangesAsync();
        }));

        Assert.Empty(await host.MessagesAsync());
    }
}
