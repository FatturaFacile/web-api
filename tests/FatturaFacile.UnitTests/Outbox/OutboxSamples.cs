// <copyright file="OutboxSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox.Contracts;
using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.UnitTests.Outbox;

internal static class OutboxSamples
{
    public static InvoiceIssued Invoice(Guid? tenant = null, Guid? aggregate = null) => new()
    {
        AggregateId = aggregate ?? Guid.CreateVersion7(),
        TenantId = tenant ?? Guid.CreateVersion7(),
        InvoiceNumber = "2026-0001",
        CustomerId = Guid.CreateVersion7(),
        Currency = "CHF",
        TotalAmount = 108.10m,
        DueDate = new DateOnly(2026, 7, 1),
    };

    public static StockBelowMinimum Stock() => new()
    {
        AggregateId = Guid.CreateVersion7(),
        TenantId = Guid.CreateVersion7(),
        ProductId = Guid.CreateVersion7(),
        WarehouseId = Guid.CreateVersion7(),
        QuantityOnHand = 1m,
        MinimumQuantity = 5m,
    };

    public static CrmLeadCreated Lead() => new()
    {
        AggregateId = Guid.CreateVersion7(),
        TenantId = Guid.CreateVersion7(),
        CompanyName = "Example AG",
        Source = "web",
        ContactEmail = "contact@example.com",
    };

    public static OutboxMessage Message(Guid? aggregate = null, long sequence = 1) => new()
    {
        Id = Guid.CreateVersion7(),
        TenantId = Guid.CreateVersion7(),
        AggregateId = aggregate ?? Guid.CreateVersion7(),
        EventType = InvoiceIssued.Name,
        EventVersion = 1,
        Payload = "{}",
        Sequence = sequence,
        OccurredAt = ManualTimeProvider.Start.UtcDateTime,
        NextAttemptAt = ManualTimeProvider.Start.UtcDateTime,
    };
}
