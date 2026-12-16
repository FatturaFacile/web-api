// <copyright file="ScalarIntervalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>An interval of the scalar statement.</summary>
public sealed record ScalarIntervalDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly To { get; init; }

    /// <summary>Gets the days of the interval.</summary>
    public int Days { get; init; }

    /// <summary>Gets the balance of the interval.</summary>
    public decimal Balance { get; init; }

    /// <summary>Gets the number of the interval.</summary>
    public decimal Numbers { get; init; }

    /// <summary>Gets the side: "credit", "debit" or "none".</summary>
    public string Side { get; init; } = string.Empty;
}
