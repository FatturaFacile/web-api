// <copyright file="CorridorStudyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The benchmark study an indicator is measured against.</summary>
public sealed record CorridorStudyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reference of the study.</summary>
    public string StudyReference { get; init; } = string.Empty;

    /// <summary>Gets the number of comparables.</summary>
    public int SampleSize { get; init; }

    /// <summary>Gets the lowest value.</summary>
    public decimal MinValue { get; init; }

    /// <summary>Gets the first quartile.</summary>
    public decimal Q1Value { get; init; }

    /// <summary>Gets the median.</summary>
    public decimal MedianValue { get; init; }

    /// <summary>Gets the third quartile.</summary>
    public decimal Q3Value { get; init; }

    /// <summary>Gets the highest value.</summary>
    public decimal MaxValue { get; init; }
}
