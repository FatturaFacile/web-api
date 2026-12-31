// <copyright file="StockBelowMinimum.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;

namespace FatturaFacile.Application.Outbox.Contracts;

/// <summary>Version 1 of "wms.stock.below-minimum". The aggregate is the product.</summary>
public sealed record StockBelowMinimum : DomainEvent
{
    /// <summary>The event type.</summary>
    public const string Name = "wms.stock.below-minimum";

    /// <summary>The contract version.</summary>
    public const int ContractVersion = 1;

    /// <inheritdoc/>
    public override string EventType => Name;

    /// <inheritdoc/>
    public override int Version => ContractVersion;

    /// <summary>Gets the product.</summary>
    public required Guid ProductId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public required Guid WarehouseId { get; init; }

    /// <summary>Gets the quantity on hand.</summary>
    public required decimal QuantityOnHand { get; init; }

    /// <summary>Gets the minimum quantity that was crossed.</summary>
    public required decimal MinimumQuantity { get; init; }
}
