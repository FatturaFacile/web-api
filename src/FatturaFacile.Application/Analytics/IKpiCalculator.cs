// <copyright file="IKpiCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics;

/// <summary>One indicator. It reads existing records only and never turns a missing figure into zero.</summary>
public interface IKpiCalculator
{
    /// <summary>Gets the key used by the API, saved reports and exports.</summary>
    public string Key { get; }

    /// <summary>Gets the English name.</summary>
    public string Label { get; }

    /// <summary>Gets the unit of the value.</summary>
    public string Unit { get; }

    /// <summary>Gets the kind: "period" or "snapshot".</summary>
    public string Kind { get; }

    /// <summary>Gets the module the caller must be able to read.</summary>
    public string RequiredModule { get; }

    /// <summary>Calculates the value.</summary>
    /// <param name="period">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figure.</returns>
    public Task<KpiFigure> CalculateAsync(ReportPeriod period, CancellationToken cancellationToken);

    /// <summary>Gets the detail table.</summary>
    /// <param name="period">The period.</param>
    /// <param name="limit">The most rows to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The table.</returns>
    public Task<KpiTable> TableAsync(ReportPeriod period, int limit, CancellationToken cancellationToken);
}
