// <copyright file="SafeHarbourRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.SafeHarbour;

/// <summary>An ESTV / AFC safe harbour interest rate.</summary>
public sealed record SafeHarbourRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the direction: loan_from_related or advance_to_related.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the category: operational or real_estate.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the minimum rate an advance to a related party must carry, in percent.</summary>
    public decimal? MinLendingRate { get; init; }

    /// <summary>Gets the maximum rate of a loan from a related party that stays deductible, in percent.</summary>
    public decimal? MaxBorrowingRate { get; init; }

    /// <summary>Gets the circular the rate comes from.</summary>
    public string? CircularReference { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the owning tenant, or <see langword="null"/> for a read-only baseline row.</summary>
    public Guid? TenantId { get; init; }
}
