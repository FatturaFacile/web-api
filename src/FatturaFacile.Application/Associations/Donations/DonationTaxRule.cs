// <copyright file="DonationTaxRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>
/// Whether a donation can appear in the annual tax certificate of the donor. In Italy (art. 83 D.Lgs. 117/2017) cash is not
/// traceable and never deductible; in Switzerland every gift of money counts and gifts in kind do not.
/// </summary>
public static class DonationTaxRule
{
    /// <summary>The reason of an Italian cash donation.</summary>
    public const string CashNotTraceable = "cash_not_traceable_art_83";

    /// <summary>The reason of a Swiss gift in kind.</summary>
    public const string InKindNotDeductibleInSwitzerland = "in_kind_not_deductible_ch";

    /// <summary>Evaluates a donation.</summary>
    /// <param name="jurisdiction">CH or IT.</param>
    /// <param name="channel">The payment channel.</param>
    /// <param name="kind">money or in_kind.</param>
    /// <returns>Whether it is deductible, and why not.</returns>
    public static (bool Deductible, string? Reason) Evaluate(string jurisdiction, string? channel, string kind)
    {
        var swiss = string.Equals(jurisdiction, "CH", StringComparison.OrdinalIgnoreCase);
        if (string.Equals(kind, "in_kind", StringComparison.Ordinal))
        {
            return swiss ? (false, InKindNotDeductibleInSwitzerland) : (true, null);
        }

        return !swiss && string.Equals(channel, "cash", StringComparison.Ordinal) ? (false, CashNotTraceable) : (true, null);
    }
}
