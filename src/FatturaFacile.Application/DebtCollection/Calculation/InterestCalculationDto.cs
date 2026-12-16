// <copyright file="InterestCalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;

namespace FatturaFacile.Application.DebtCollection.Calculation;

/// <summary>The interest and fee breakdown of an open item or of an amount.</summary>
public sealed record InterestCalculationDto
{
    /// <summary>Gets the principal.</summary>
    public decimal Principal { get; init; }

    /// <summary>Gets the interest still to charge.</summary>
    public decimal Interest { get; init; }

    /// <summary>Gets the dunning fee of the level asked for.</summary>
    public decimal Fee { get; init; }

    /// <summary>Gets the total: principal, interest and fee.</summary>
    public decimal Total { get; init; }

    /// <summary>Gets the days the interest runs.</summary>
    public int InterestDays { get; init; }

    /// <summary>Gets the annual rate in force on the calculation date.</summary>
    public decimal RatePercent { get; init; }

    /// <summary>Gets the day-count basis.</summary>
    public string Basis { get; init; } = string.Empty;

    /// <summary>Gets the interest already charged through notices.</summary>
    public decimal AlreadyPosted { get; init; }

    /// <summary>Gets the stretches with one rate each.</summary>
    public IReadOnlyList<InterestSegment> Segments { get; init; } = [];
}
