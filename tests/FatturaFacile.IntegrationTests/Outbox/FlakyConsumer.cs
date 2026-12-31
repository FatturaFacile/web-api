// <copyright file="FlakyConsumer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>A consumer that fails as often as the test asks.</summary>
/// <param name="effects">What the consumers did.</param>
public sealed class FlakyConsumer(RecordingEffects effects) : DomainEventConsumer<InvoiceIssued>(InvoiceIssued.Name, 1)
{
    public override string Name => "test.flaky";

    protected override Task HandleAsync(InvoiceIssued domainEvent, CancellationToken cancellationToken)
    {
        effects.ThrowIfAsked();
        effects.Applied.Enqueue((Name, domainEvent.EventId));
        return Task.CompletedTask;
    }
}
