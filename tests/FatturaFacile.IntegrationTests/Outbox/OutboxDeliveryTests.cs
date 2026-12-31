// <copyright file="OutboxDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>Consumers get one effect per event, and poison messages end in the dead-letter queue.</summary>
public sealed class OutboxDeliveryTests
{
    private readonly RecordingEffects _effects = new();

    private readonly Mock<IPublisher> _mediator = new();

    private readonly Mock<IEventBrokerAdapter> _broker = new();

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Redelivery_HasExactlyOneEffectPerConsumer(string provider)
    {
        await using var host = await CreateAsync(provider);
        var sent = host.Invoice();
        _ = await host.SaveEventsAsync(sent);
        var envelope = EventEnvelope.From(Assert.Single(await host.MessagesAsync()));
        var publisher = host.Services.GetRequiredService<IEventPublisher>();

        await publisher.PublishAsync(envelope);
        await publisher.PublishAsync(envelope);

        Assert.Equal([("test.flaky", sent.EventId), ("test.ledger", sent.EventId)], _effects.Applied.Order());
        var inbox = await host.InTenantAsync(host.Tenant, (context, _) => context.InboxMessages.AsNoTracking().ToListAsync());
        Assert.Equal(["test.flaky", "test.ledger"], inbox.Select(m => m.ConsumerName).Order(StringComparer.Ordinal));
        _mediator.Verify(m => m.Publish(It.Is<object>(n => n is DomainEventNotification<InvoiceIssued>), It.IsAny<CancellationToken>()), Times.Exactly(2));
        _broker.Verify(b => b.SendAsync(envelope, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task FailedConsumer_IsRetriedWithoutRepeatingTheOthers(string provider)
    {
        await using var host = await CreateAsync(provider);
        _ = await host.SaveEventsAsync(host.Invoice());
        _effects.FailNext(1);

        Assert.Equal(1, (await host.Relay().RunAsync()).Failed);
        host.Clock.Advance(host.Options.BaseRetryDelay);
        Assert.Equal(1, (await host.Relay().RunAsync()).Dispatched);

        Assert.Equal(["test.ledger", "test.flaky"], _effects.Applied.Select(e => e.Consumer));
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task PoisonMessage_IsDeadLetteredAfterTheRetriesAndHoldsBackItsAggregate(string provider)
    {
        await using var host = await CreateAsync(provider);
        host.Options.MaxRetries = 2;
        var aggregate = Guid.CreateVersion7();
        var poison = host.Invoice(aggregate);
        var next = host.Invoice(aggregate);
        var unrelated = host.Invoice();
        _ = await host.SaveEventsAsync(poison, next, unrelated);
        var publisher = host.Services.GetRequiredService<IEventPublisher>();
        var relay = host.Relay(new OnlyFailing(publisher, poison.EventId));

        for (var attempt = 0; attempt < 3; attempt++)
        {
            _ = await relay.RunAsync();
            host.Clock.Advance(host.Options.MaxRetryDelay);
        }

        var messages = (await host.MessagesAsync()).ToDictionary(m => m.Id);
        Assert.Equal((OutboxMessageStatus.DeadLetter, 3), (messages[poison.EventId].Status, messages[poison.EventId].Attempts));
        Assert.Contains("unavailable", messages[poison.EventId].LastError, StringComparison.Ordinal);
        Assert.NotNull(messages[poison.EventId].DeadLetteredAt);
        Assert.Equal(OutboxMessageStatus.Pending, messages[next.EventId].Status);
        Assert.Equal(OutboxMessageStatus.Dispatched, messages[unrelated.EventId].Status);

        host.Options.DeadLetterBlocksAggregate = false;
        Assert.Equal(1, (await host.Relay().RunAsync()).Dispatched);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task NewerPublisherVersion_IsKeptInTheDeadLetterQueueUntilTheConsumerCanReadIt(string provider)
    {
        await using var host = await CreateAsync(provider);
        host.Options.MaxRetries = 0;
        _ = await host.SaveEventsAsync(host.Invoice());
        _ = await host.InTenantAsync(host.Tenant, (context, _) => context.OutboxMessages.ExecuteUpdateAsync(s => s.SetProperty(m => m.EventVersion, 2)));

        var result = await host.Relay().RunAsync();

        Assert.Equal(1, result.DeadLettered);
        var message = Assert.Single(await host.MessagesAsync());
        Assert.Contains(nameof(UnsupportedEventVersionException), message.LastError, StringComparison.Ordinal);
        Assert.Empty(_effects.Applied);
    }

    [Theory]
    [MemberData(nameof(OutboxProviders.All), MemberType = typeof(OutboxProviders))]
    public async Task Backlog_CountsTheUndeliveredMessagesOfEveryTenant(string provider)
    {
        await using var host = await CreateAsync(provider);
        var other = await host.AddTenantAsync("Other");
        _ = await host.SaveEventsAsync(host.Invoice());
        _ = await host.SaveEventsAsync(host.Invoice(tenant: other));

        var backlog = await host.InTenantAsync(host.Tenant, (_, services) => services.GetRequiredService<IOutboxStore>().GetBacklogAsync());

        Assert.Equal(new OutboxBacklog(2, 0, 0), backlog);
    }

    private Task<OutboxTestHost> CreateAsync(string provider) => OutboxTestHost.CreateAsync(
        services => services
        .AddSingleton(_effects)
        .AddSingleton(_mediator.Object)
        .AddSingleton(_broker.Object)
        .AddScoped<IDomainEventConsumer, FlakyConsumer>()
        .AddScoped<IDomainEventConsumer, LedgerConsumer>(),
        provider);

    /// <summary>Fails the delivery of one event only, so that the other aggregate is delivered.</summary>
    /// <param name="inner">The real publisher.</param>
    /// <param name="poison">The event that always fails.</param>
    private sealed class OnlyFailing(IEventPublisher inner, Guid poison) : IEventPublisher
    {
        public Task PublishAsync(EventEnvelope envelope, CancellationToken cancellationToken = default) =>
            envelope.EventId == poison
                ? Task.FromException(new InvalidOperationException("The consumer is unavailable."))
                : inner.PublishAsync(envelope, cancellationToken);
    }
}
