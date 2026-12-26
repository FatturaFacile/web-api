// <copyright file="IKpiWidgetCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>Computes the indicators of one role cockpit.</summary>
public interface IKpiWidgetCalculator
{
    /// <summary>Gets the indicators computed.</summary>
    public IReadOnlyList<string> Supports { get; }

    /// <summary>The single comparable number, in the accounting currency.</summary>
    /// <param name="code">The indicator.</param>
    /// <param name="filter">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The value, or <see langword="null"/> when it cannot be computed.</returns>
    public Task<decimal?> HeadlineAsync(string code, KpiFilter filter, CancellationToken cancellationToken);

    /// <summary>The widget data, amounts in the display currency.</summary>
    /// <param name="code">The indicator.</param>
    /// <param name="context">The context.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The data.</returns>
    public Task<KpiDataDictionary> PayloadAsync(string code, KpiWidgetContext context, CancellationToken cancellationToken);
}
