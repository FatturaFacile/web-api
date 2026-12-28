// <copyright file="BenchmarkDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A benchmark study.</summary>
public sealed record BenchmarkDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets a value indicating whether it is a shared reference study.</summary>
    public bool IsGlobal { get; init; }

    /// <summary>Gets the service category.</summary>
    public string ServiceCategory { get; init; } = string.Empty;

    /// <summary>Gets the OECD method.</summary>
    public string TpMethod { get; init; } = string.Empty;

    /// <summary>Gets the profit level indicator.</summary>
    public string ProfitLevelIndicator { get; init; } = string.Empty;

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the cross-border axis.</summary>
    public string JurisdictionAxis { get; init; } = string.Empty;

    /// <summary>Gets the reference of the study.</summary>
    public string StudyReference { get; init; } = string.Empty;

    /// <summary>Gets the number of comparables.</summary>
    public int SampleSize { get; init; }

    /// <summary>Gets the minimum.</summary>
    public decimal MinValue { get; init; }

    /// <summary>Gets the first quartile.</summary>
    public decimal Q1Value { get; init; }

    /// <summary>Gets the median.</summary>
    public decimal MedianValue { get; init; }

    /// <summary>Gets the third quartile.</summary>
    public decimal Q3Value { get; init; }

    /// <summary>Gets the maximum.</summary>
    public decimal MaxValue { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets a value indicating whether the study is used.</summary>
    public bool IsActive { get; init; }
}
