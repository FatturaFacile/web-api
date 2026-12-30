// <copyright file="DomainEventConsumerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;

namespace FatturaFacile.UnitTests.Outbox;

public sealed class DomainEventConsumerTests
{
    [Fact]
    public async Task Consume_ReadsASupportedVersionFromANewerPublisher()
    {
        var consumer = new Consumer();
        var sent = OutboxSamples.Invoice();
        var payload = EventSerialization.Serialize(sent)[..^1] + ",\"added_later\":1}";

        await consumer.ConsumeAsync(Envelope(1, payload), CancellationToken.None);

        Assert.Equal(sent, consumer.Received);
        Assert.True(consumer.Handles(InvoiceIssued.Name));
        Assert.False(consumer.Handles("other"));
    }

    [Fact]
    public async Task Consume_RefusesAVersionItDoesNotSupport()
    {
        var consumer = new Consumer();

        await Assert.ThrowsAsync<UnsupportedEventVersionException>(() => consumer.ConsumeAsync(Envelope(2, "{}"), CancellationToken.None));

        Assert.Null(consumer.Received);
    }

    [Theory]
    [InlineData("null")]
    [InlineData("{}")]
    public async Task Consume_FailsOnAnUnreadableBody(string payload) =>
        await Assert.ThrowsAsync<JsonException>(() => new Consumer().ConsumeAsync(Envelope(1, payload), CancellationToken.None));

    private static EventEnvelope Envelope(int version, string payload) =>
        new(Guid.CreateVersion7(), Guid.CreateVersion7(), Guid.CreateVersion7(), InvoiceIssued.Name, version, DateTimeOffset.UtcNow, null, payload);

    private sealed class Consumer() : DomainEventConsumer<InvoiceIssued>(InvoiceIssued.Name, 1)
    {
        public InvoiceIssued? Received { get; private set; }

        public override string Name => "test";

        protected override Task HandleAsync(InvoiceIssued domainEvent, CancellationToken cancellationToken)
        {
            Received = domainEvent;
            return Task.CompletedTask;
        }
    }
}
