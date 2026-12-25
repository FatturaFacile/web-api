// <copyright file="ResolveGeoPriceQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The price of a product for a destination and an emitting branch.</summary>
public sealed record ResolveGeoPriceQuery : IQuery<GeoResolvedPriceDto>
{
    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the day; today when missing.</summary>
    public DateOnly? Date { get; init; }

    /// <summary>Gets the destination country.</summary>
    public string? Country { get; init; }

    /// <summary>Gets the destination canton.</summary>
    public string? Canton { get; init; }

    /// <summary>Gets the destination region.</summary>
    public string? Region { get; init; }

    /// <summary>Gets the destination province.</summary>
    public string? Province { get; init; }

    /// <summary>Gets the emitting branch.</summary>
    public Guid? BranchId { get; init; }

    /// <summary>Gets the wanted currency; the currency of the list when missing.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the weight of the line; computed from the product when missing.</summary>
    public decimal? WeightKg { get; init; }

    /// <summary>Gets the list to use, whatever its zones.</summary>
    public Guid? PriceListId { get; init; }
}
