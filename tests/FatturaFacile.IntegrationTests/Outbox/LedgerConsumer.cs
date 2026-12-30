// <copyright file="LedgerConsumer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Contracts;

namespace FatturaFacile.IntegrationTests.Outbox;

/// <summary>A consumer that reads version 1 of the issued invoices and never fails.</summary>
/// <param name="effects">What the consumers did.</param>
public sealed class LedgerConsumer(RecordingEffects effects) : DomainEventConsumer<InvoiceIssued>(InvoiceIssued.Name, 1)
{
    public override string Name => "test.ledger";

    protected override Task HandleAsync(InvoiceIssued domainEvent, CancellationToken cancellationToken)
    {
        effects.Applied.Enqueue((Name, domainEvent.EventId));
        return Task.CompletedTask;
    }
}
