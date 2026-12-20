// <copyright file="IntrastatFlows.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Intrastat;

/// <summary>The flows of an INTRASTAT declaration.</summary>
public static class IntrastatFlows
{
    /// <summary>Dispatches of goods and services supplied to other member states (INTRA-1).</summary>
    public const string Sales = "sales";

    /// <summary>Arrivals of goods and services received from other member states (INTRA-2).</summary>
    public const string Purchases = "purchases";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Sales, Purchases];

    /// <summary>Gets the model of the declaration of a flow.</summary>
    /// <param name="flow">The flow.</param>
    /// <returns>"INTRA-1" for the sales, "INTRA-2" otherwise.</returns>
    public static string ModelOf(string flow) => string.Equals(flow, Sales, StringComparison.Ordinal) ? "INTRA-1" : "INTRA-2";
}
