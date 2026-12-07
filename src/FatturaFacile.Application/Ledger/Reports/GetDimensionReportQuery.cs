// <copyright file="GetDimensionReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Reports;

/// <summary>
/// Reads the income statement by cost center, profit center or project (Laravel "LedgerReportController@dimensions").
/// </summary>
public sealed record GetDimensionReportQuery : IQuery<DimensionReportDto>
{
    /// <summary>
    /// Gets the dimension, see <see cref="ReportDimensions"/>.
    /// </summary>
    public string? Dimension { get; init; }

    /// <summary>
    /// Gets the first day.
    /// </summary>
    public DateOnly? From { get; init; }

    /// <summary>
    /// Gets the last day.
    /// </summary>
    public DateOnly? To { get; init; }
}
