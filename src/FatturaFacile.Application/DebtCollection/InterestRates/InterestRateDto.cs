// <copyright file="InterestRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.InterestRates;

/// <summary>A late-payment interest rate period.</summary>
public sealed record InterestRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the kind of rate.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the base rate in percent per year.</summary>
    public decimal BaseRatePercent { get; init; }

    /// <summary>Gets the markup in percent.</summary>
    public decimal MarkupPercent { get; init; }

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly EffectiveFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly? EffectiveTo { get; init; }

    /// <summary>Gets a value indicating whether the row is a read-only statutory default.</summary>
    public bool IsGlobal { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
