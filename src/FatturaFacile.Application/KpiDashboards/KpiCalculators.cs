// <copyright file="KpiCalculators.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The calculator of each indicator.</summary>
/// <param name="calculators">The calculators.</param>
public sealed class KpiCalculators(IEnumerable<IKpiWidgetCalculator> calculators)
{
    private readonly Dictionary<string, IKpiWidgetCalculator> _byCode =
        calculators.SelectMany(c => c.Supports, (calculator, code) => (code, calculator)).ToDictionary(p => p.code, p => p.calculator, StringComparer.Ordinal);

    /// <summary>The calculator of an indicator.</summary>
    /// <param name="code">The indicator.</param>
    /// <returns>The calculator.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The indicator is unknown.</exception>
    public IKpiWidgetCalculator For(string code) => _byCode.TryGetValue(code, out var found) ? found : throw KpiErrors.UnknownKpi();
}
