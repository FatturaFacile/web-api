// <copyright file="UpdateOrderLedgerCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Sets the valuation method and the general ledger posting of an unsettled ledger.</summary>
public sealed record UpdateOrderLedgerCommand : ICommand<OrderCostLedgerDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid OrderId { get; init; }

    /// <summary>Gets the valuation method.</summary>
    public Optional<string?> ValuationMethod { get; init; }

    /// <summary>Gets the general ledger flag.</summary>
    public Optional<bool?> PostToGl { get; init; }
}
