// <copyright file="PostOrderEntryCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Orders;

/// <summary>Posts labor, machine, overhead or a by-product recovery into the work in progress of an open order.</summary>
public sealed record PostOrderEntryCommand : ICommand<LedgerEntryDto?>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid OrderId { get; init; }

    /// <summary>Gets the entry type.</summary>
    public Optional<string?> EntryType { get; init; }

    /// <summary>Gets the amount.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the quantity.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the minutes.</summary>
    public Optional<decimal?> Minutes { get; init; }

    /// <summary>Gets the standard rate.</summary>
    public Optional<decimal?> StandardRate { get; init; }

    /// <summary>Gets the posting date.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the work center.</summary>
    public Optional<Guid?> WorkCenterId { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }
}
