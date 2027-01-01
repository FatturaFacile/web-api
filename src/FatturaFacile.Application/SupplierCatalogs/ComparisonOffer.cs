// <copyright file="ComparisonOffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The offer of one supplier for one material, in the currency of the company.</summary>
public sealed record ComparisonOffer
{
    /// <summary>Gets the item id.</summary>
    public required Guid ItemId { get; init; }

    /// <summary>Gets the supplier id.</summary>
    public required Guid SupplierId { get; init; }

    /// <summary>Gets the supplier name.</summary>
    public string? SupplierName { get; init; }

    /// <summary>Gets the supplier sku.</summary>
    public required string SupplierSku { get; init; }

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the exchange rate.</summary>
    public decimal ExchangeRate { get; init; } = 1m;

    /// <summary>Gets the net unit.</summary>
    public required decimal NetUnit { get; init; }

    /// <summary>Gets the list unit.</summary>
    public required decimal ListUnit { get; init; }

    /// <summary>Gets the moq.</summary>
    public decimal Moq { get; init; } = 1m;

    /// <summary>Gets the order multiple.</summary>
    public decimal OrderMultiple { get; init; } = 1m;

    /// <summary>Gets the lead time days.</summary>
    public int? LeadTimeDays { get; init; }

    /// <summary>Gets the origin country.</summary>
    public string? OriginCountry { get; init; }

    /// <summary>Gets the duty rate percent.</summary>
    public decimal DutyRatePercent { get; init; }

    /// <summary>Gets a value indicating whether preferential applied.</summary>
    public bool PreferentialApplied { get; init; }

    /// <summary>Gets the origin warning.</summary>
    public string? OriginWarning { get; init; }

    /// <summary>Gets the landed unit.</summary>
    public decimal LandedUnit { get; init; }

    /// <summary>Gets the requested quantity.</summary>
    public decimal RequestedQuantity { get; init; }

    /// <summary>Gets the effective quantity.</summary>
    public decimal EffectiveQuantity { get; init; }

    /// <summary>Gets a value indicating whether moq penalty.</summary>
    public bool MoqPenalty { get; init; }

    /// <summary>Gets the total net.</summary>
    public decimal TotalNet { get; init; }

    /// <summary>Gets the total list.</summary>
    public decimal TotalList { get; init; }

    /// <summary>Gets the total landed.</summary>
    public decimal TotalLanded { get; init; }

    /// <summary>Gets a value indicating whether excluded by lead time.</summary>
    public bool ExcludedByLeadTime { get; init; }

    /// <summary>Gets a value indicating whether best price.</summary>
    public bool BestPrice { get; init; }

    /// <summary>Gets a value indicating whether fastest.</summary>
    public bool Fastest { get; init; }

    /// <summary>Gets a value indicating whether best landed.</summary>
    public bool BestLanded { get; init; }
}
