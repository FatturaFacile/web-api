// <copyright file="IntercompanyPeriodRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// A fixed period rate.
/// </summary>
public sealed record IntercompanyPeriodRateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the group currency.</summary>
    public string GroupCurrency { get; init; } = string.Empty;

    /// <summary>Gets the rate type.</summary>
    public string RateType { get; init; } = string.Empty;

    /// <summary>Gets the period end.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the rate.</summary>
    public string Rate { get; init; } = string.Empty;

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
