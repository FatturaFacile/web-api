// <copyright file="ForecastFlowTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The directions of a forecast cash flow.
/// </summary>
public static class ForecastFlowTypes
{
    /// <summary>Money coming in.</summary>
    public const string Inflow = "inflow";

    /// <summary>Money going out.</summary>
    public const string Outflow = "outflow";

    /// <summary>Gets both directions, as the forms accept them.</summary>
    public static IReadOnlyList<string> All { get; } = [Inflow, Outflow];
}
