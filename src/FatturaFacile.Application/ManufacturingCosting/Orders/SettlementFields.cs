// <copyright file="SettlementFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>The options of a settlement.</summary>
public abstract record SettlementFields
{
    /// <summary>Gets the order.</summary>
    public Guid OrderId { get; init; }

    /// <summary>Gets the valuation method.</summary>
    public Optional<string?> ValuationMethod { get; init; }

    /// <summary>Gets the posting date.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }
}
