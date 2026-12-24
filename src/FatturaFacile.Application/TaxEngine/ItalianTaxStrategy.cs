// <copyright file="ItalianTaxStrategy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TaxEngine;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Italy (Agenzia delle Entrate / SDI) and the other sellers outside Switzerland.</summary>
public sealed class ItalianTaxStrategy : ICrossBorderTaxStrategy
{
    /// <summary>The share of the OSS threshold from which the engine warns.</summary>
    private const decimal NearThresholdShare = 0.8m;

    /// <inheritdoc/>
    public string Key => "it_sdi";

    /// <inheritdoc/>
    public bool Supports(TaxTreatment treatment) => true;

    /// <inheritdoc/>
    public TaxRefinement Refine(TaxTreatment treatment)
    {
        ArgumentNullException.ThrowIfNull(treatment);
        var input = treatment.Input;
        var state = treatment.Thresholds;
        var flags = new List<string>();
        var warnings = new List<string>();
        var otherMember = EuMemberStates.Contains(input.ShipToCountry) && !string.Equals(input.ShipToCountry, input.SellerCountry, StringComparison.Ordinal);

        if (treatment.RuleFlags.Contains("intrastat", StringComparer.Ordinal) && input.HasValidVies)
        {
            flags.Add("vies_verified");
        }

        if (input.IsBusinessBuyer && otherMember && !input.HasValidVies)
        {
            warnings.Add("vies_not_validated");
        }

        if (otherMember && string.Equals(input.BuyerType, TaxBuyerTypes.Consumer, StringComparison.Ordinal) && !state.OssThresholdExceeded
            && state.EuB2cVolumeEur >= state.OssThresholdEur * NearThresholdShare)
        {
            warnings.Add("oss_threshold_near");
        }

        if (string.Equals(treatment.Regime, TaxRegimes.OssUnion, StringComparison.Ordinal) && state.OssVoluntaryOptIn && state.EuB2cVolumeEur <= state.OssThresholdEur)
        {
            warnings.Add("oss_by_option");
        }

        return new TaxRefinement(flags, warnings);
    }
}
