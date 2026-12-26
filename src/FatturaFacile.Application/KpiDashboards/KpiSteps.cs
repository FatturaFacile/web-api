// <copyright file="KpiSteps.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The steps of a waterfall.</summary>
public static class KpiSteps
{
    /// <summary>A floating step.</summary>
    /// <param name="name">The name shown under the bar.</param>
    /// <param name="amount">The height of the bar.</param>
    /// <returns>The step.</returns>
    public static KpiDataDictionary Step(string name, decimal amount) =>
        new() { ["step"] = name, ["amount"] = amount };

    /// <summary>A total step.</summary>
    /// <param name="name">The name shown under the bar.</param>
    /// <param name="amount">The height of the bar.</param>
    /// <returns>The step.</returns>
    public static KpiDataDictionary Total(string name, decimal amount) =>
        new() { ["step"] = name, ["amount"] = amount, ["is_total"] = true };
}
