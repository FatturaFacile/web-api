// <copyright file="InternalTransferDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResponsibilityCenters;

/// <summary>An internal transfer; amounts are decimal strings.</summary>
public sealed record InternalTransferDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the supplying center.</summary>
    public Guid FromCenterId { get; init; }

    /// <summary>Gets its code.</summary>
    public string? FromCenterCode { get; init; }

    /// <summary>Gets its name.</summary>
    public string? FromCenterName { get; init; }

    /// <summary>Gets the receiving center.</summary>
    public Guid ToCenterId { get; init; }

    /// <summary>Gets its code.</summary>
    public string? ToCenterCode { get; init; }

    /// <summary>Gets its name.</summary>
    public string? ToCenterName { get; init; }

    /// <summary>Gets the date.</summary>
    public DateOnly TransferDate { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the quantity.</summary>
    public string Quantity { get; init; } = string.Empty;

    /// <summary>Gets the standard unit cost.</summary>
    public string UnitCost { get; init; } = string.Empty;

    /// <summary>Gets the pricing rule.</summary>
    public string PricingRule { get; init; } = string.Empty;

    /// <summary>Gets the mark-up.</summary>
    public string MarkupPct { get; init; } = string.Empty;

    /// <summary>Gets the standard cost.</summary>
    public string StandardCostAmount { get; init; } = string.Empty;

    /// <summary>Gets the amount charged.</summary>
    public string Amount { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the reference.</summary>
    public string? Reference { get; init; }
}
