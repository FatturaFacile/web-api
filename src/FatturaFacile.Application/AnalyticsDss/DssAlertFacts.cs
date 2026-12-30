// <copyright file="DssAlertFacts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>What the anomaly detector looks at.</summary>
public sealed record DssAlertFacts
{
    /// <summary>Gets the gross margin percentage.</summary>
    public decimal GrossMarginPct { get; init; }

    /// <summary>Gets the gross margin percentage of the baseline, when there is one.</summary>
    public decimal? PriorGrossMarginPct { get; init; }

    /// <summary>Gets the days sales outstanding.</summary>
    public decimal DsoDays { get; init; }

    /// <summary>Gets the days sales outstanding of the baseline, when there is one.</summary>
    public decimal? PriorDsoDays { get; init; }

    /// <summary>Gets the revenue and name per customer.</summary>
    public IReadOnlyList<(Guid Id, string Label, decimal Revenue)> Customers { get; init; } = [];

    /// <summary>Gets the budgeted and actual cost lines.</summary>
    public IReadOnlyList<(string Metric, decimal Budget, decimal Actual)> BudgetLines { get; init; } = [];

    /// <summary>Gets the monthly series by metric, oldest first.</summary>
    public IReadOnlyList<(string Metric, IReadOnlyList<decimal> Values)> Series { get; init; } = [];
}
