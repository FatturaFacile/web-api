// <copyright file="RecipientThresholds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Progress of a recipient against the statutory limits of its regime.</summary>
public static class RecipientThresholds
{
    /// <summary>Computes the progress.</summary>
    /// <param name="profile">The recipient.</param>
    /// <param name="year">The year.</param>
    /// <param name="companyGross">The compensations posted in the year.</param>
    /// <returns>The thresholds.</returns>
    public static IReadOnlyList<CompensationThreshold> Of(RecipientProfile profile, int year, decimal companyGross)
    {
        ArgumentNullException.ThrowIfNull(profile);
        var total = companyGross + (profile.ThirdPartyIncomeYear == year ? profile.ThirdPartyYtdIncome : 0m);
        return profile.Regime switch
        {
            RecipientRegimes.OccasionalWorker => [CompensationThreshold.Of("occasional_5000", total, Parameters.OccasionalInpsThreshold)],
            RecipientRegimes.AmateurSports =>
            [
                CompensationThreshold.Of("sports_5000", total, Parameters.SportsExemptThreshold),
                CompensationThreshold.Of("sports_15000", total, Parameters.SportsIrpefThreshold),
            ],
            RecipientRegimes.SwissDeMinimis or RecipientRegimes.SwissForeignArtist => [CompensationThreshold.Of("avs_2300", companyGross, Parameters.SwissDeMinimis)],
            RecipientRegimes.Agent25Bis when profile.EnasarcoMandate is { } mandate =>
                [CompensationThreshold.Of("enasarco_ceiling", companyGross, Parameters.EnasarcoCeiling(mandate))],
            _ => [],
        };
    }
}
