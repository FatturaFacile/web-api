// <copyright file="WipFiscal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>The fiscal strategy of the work in progress valuation: the accounting standard of the jurisdiction and the provision of the expected loss.</summary>
public static class WipFiscal
{
    /// <summary>The Italian standard.</summary>
    public const string ItalianStandard = "OIC 23";

    /// <summary>The Swiss standard.</summary>
    public const string SwissStandard = "Swiss GAAP FER 22";

    /// <summary>Gets the accounting standard of a jurisdiction.</summary>
    /// <param name="jurisdiction">The jurisdiction, IT or CH.</param>
    /// <returns>The standard: Swiss GAAP FER 22 for Switzerland, else OIC 23.</returns>
    public static string Standard(string jurisdiction) =>
        string.Equals(jurisdiction, PrjBillingVocabulary.JurisdictionSwitzerland, StringComparison.OrdinalIgnoreCase) ? SwissStandard : ItalianStandard;

    /// <summary>
    /// Gets the provision of the expected loss of an onerous contract: the loss the estimate at completion shows (what exceeds the contract
    /// value) over the part of the work still to do.
    /// </summary>
    /// <param name="contractValue">The contract value.</param>
    /// <param name="estimatedTotalCost">The estimated total cost.</param>
    /// <param name="completionRatio">The completion ratio, from 0 to 1.</param>
    /// <returns>The provision.</returns>
    public static decimal ExpectedLossProvision(decimal contractValue, decimal estimatedTotalCost, decimal completionRatio) =>
        CostFigures.Amount(Math.Max(estimatedTotalCost - contractValue, 0m) * Math.Max(1m - completionRatio, 0m));
}
