// <copyright file="ComparisonTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Reports;

/// <summary>The totals of the direct-versus-apportioned comparison.</summary>
public sealed record ComparisonTotalsDto
{
    /// <summary>Gets the direct cost.</summary>
    public decimal DirectCost { get; init; }

    /// <summary>Gets the cost that was apportioned in.</summary>
    public decimal ApportionedIn { get; init; }

    /// <summary>Gets the cost that was apportioned out.</summary>
    public decimal ApportionedOut { get; init; }

    /// <summary>Gets the net analytical cost.</summary>
    public decimal NetCost { get; init; }
}
