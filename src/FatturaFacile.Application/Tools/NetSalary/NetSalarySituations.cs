// <copyright file="NetSalarySituations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The tax situations of the net salary tool.</summary>
public static class NetSalarySituations
{
    /// <summary>Resident taxed through the ordinary assessment: no withholding tax.</summary>
    public const string Resident = "resident";

    /// <summary>Resident abroad or in Switzerland taxed at source with the tariffs A, B, C and H.</summary>
    public const string Source = "source";

    /// <summary>Cross-border worker from Italy under the new agreement, taxed in both countries.</summary>
    public const string CrossBorderNew = "cross_new";

    /// <summary>Cross-border worker from Italy under the transitional regime, taxed only in Switzerland.</summary>
    public const string CrossBorderOld = "cross_old";

    private static readonly string[] All = [Resident, Source, CrossBorderNew, CrossBorderOld];

    /// <summary>Tells whether a situation is offered.</summary>
    /// <param name="situation">The situation.</param>
    /// <returns>Whether it is accepted.</returns>
    public static bool IsKnown(string? situation) => All.Contains(situation, StringComparer.Ordinal);

    /// <summary>Tells whether a situation is a cross-border one, limited to the border cantons.</summary>
    /// <param name="situation">The situation.</param>
    /// <returns>Whether the worker lives in Italy.</returns>
    public static bool IsCrossBorder(string? situation) =>
        string.Equals(situation, CrossBorderNew, StringComparison.Ordinal)
        || string.Equals(situation, CrossBorderOld, StringComparison.Ordinal);
}
