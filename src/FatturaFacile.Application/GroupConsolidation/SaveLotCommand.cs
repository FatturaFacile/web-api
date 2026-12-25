// <copyright file="SaveLotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Records a lot, or changes it; a field that is not sent keeps its value.</summary>
public sealed record SaveLotCommand : ICommand<LotDto>, ITransactionalRequest
{
    /// <summary>Gets the lot to change; null to create.</summary>
    public Guid? LotId { get; init; }

    /// <summary>Gets the perimeter of a new lot.</summary>
    public Guid? PerimeterId { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the selling entity.</summary>
    public Optional<Guid?> SellerNodeId { get; init; }

    /// <summary>Gets the buying entity.</summary>
    public Optional<Guid?> BuyerNodeId { get; init; }

    /// <summary>Gets the item.</summary>
    public Optional<string?> ItemReference { get; init; }

    /// <summary>Gets the lot reference.</summary>
    public Optional<string?> LotReference { get; init; }

    /// <summary>Gets the quantity sold.</summary>
    public Optional<decimal?> OriginalQuantity { get; init; }

    /// <summary>Gets the quantity still in the group.</summary>
    public Optional<decimal?> RemainingQuantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public Optional<decimal?> UnitTransferPrice { get; init; }

    /// <summary>Gets the value still in the books.</summary>
    public Optional<decimal?> RemainingValue { get; init; }

    /// <summary>Gets the carrying value of the seller.</summary>
    public Optional<decimal?> SellerCarryingValue { get; init; }

    /// <summary>Gets the margin of the seller.</summary>
    public Optional<decimal?> SellerMarginPct { get; init; }

    /// <summary>Gets the useful life.</summary>
    public Optional<int?> UsefulLifeYears { get; init; }

    /// <summary>Gets the years since the sale.</summary>
    public Optional<decimal?> YearsElapsed { get; init; }

    /// <summary>Gets the tax rate of the buyer.</summary>
    public Optional<decimal?> BuyerTaxRatePct { get; init; }
}
