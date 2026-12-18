// <copyright file="BillingRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>The fiscal rules of the billing contract that depend on the jurisdiction.</summary>
public static class BillingRules
{
    /// <summary>The statutory retention of a public contract (art. 11, c. 6, D.Lgs. 36/2023: a contract with a CIG is a public contract).</summary>
    public const decimal PublicProcurementRetentionPercent = 0.5m;

    /// <summary>Gets the jurisdiction a currency implies when the contract states none.</summary>
    /// <param name="currency">The billing currency.</param>
    /// <returns>CH for Swiss francs, else IT.</returns>
    public static string DefaultJurisdiction(string currency) =>
        string.Equals(currency, "CHF", StringComparison.OrdinalIgnoreCase) ? PrjBillingVocabulary.JurisdictionSwitzerland : PrjBillingVocabulary.JurisdictionItaly;

    /// <summary>Gets the retention percentage of a contract: the stated one, else the statutory one of an Italian public contract.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>The percentage to withhold.</returns>
    public static decimal EffectiveRetentionPercent(PrjBillingContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        var statutory = IsItalian(contract) && !string.IsNullOrEmpty(contract.Cig) ? PublicProcurementRetentionPercent : 0m;
        return contract.RetentionGuaranteePercent > 0m ? contract.RetentionGuaranteePercent : statutory;
    }

    /// <summary>Tells whether the contract follows the Italian rules.</summary>
    /// <param name="contract">The contract.</param>
    /// <returns>Whether the jurisdiction is not Swiss (Italy is the fallback).</returns>
    public static bool IsItalian(PrjBillingContract contract)
    {
        ArgumentNullException.ThrowIfNull(contract);
        return !string.Equals(contract.FiscalJurisdiction, PrjBillingVocabulary.JurisdictionSwitzerland, StringComparison.OrdinalIgnoreCase);
    }
}
