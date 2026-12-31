// <copyright file="KpiWidgetContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>What a calculator needs to build a widget.</summary>
/// <param name="Filter">The narrowed filter.</param>
/// <param name="Access">The access of the viewer.</param>
/// <param name="Rate">The rate applied to money.</param>
public sealed record KpiWidgetContext(KpiFilter Filter, KpiAccess Access, decimal Rate)
{
    /// <summary>An accounting amount in the display currency.</summary>
    /// <param name="amount">The amount.</param>
    /// <returns>The converted amount.</returns>
    public decimal Money(decimal amount) => KpiMath.Round(amount * Rate);
}
