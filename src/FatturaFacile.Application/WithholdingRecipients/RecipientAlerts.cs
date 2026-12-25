// <copyright file="RecipientAlerts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.WithholdingRecipients.Calculation;
using FatturaFacile.Domain.WithholdingRecipients;
using Parameters = FatturaFacile.Application.WithholdingRecipients.WithholdingRecipientParameters;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The compliance alerts of a recipient on a given day.</summary>
public static class RecipientAlerts
{
    /// <summary>The alert of an occasional worker without a valid INL communication today.</summary>
    public const string InlMissing = "inl_notification_missing";

    /// <summary>Gets the alert codes of a recipient.</summary>
    /// <param name="profile">The recipient.</param>
    /// <param name="year">The year the earnings are read in.</param>
    /// <param name="today">The reference day.</param>
    /// <param name="companyGross">The amount paid by the company in the year.</param>
    /// <param name="latestCertificateEnd">The last day of the newest reduced withholding declaration, if any.</param>
    /// <param name="sent">The INL communications sent for the recipient.</param>
    /// <returns>The codes.</returns>
    public static IReadOnlyList<string> Of(
        RecipientProfile profile,
        int year,
        DateOnly today,
        decimal companyGross,
        DateOnly? latestCertificateEnd,
        IEnumerable<OccasionalInlNotification> sent)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(sent);
        var total = companyGross + (profile.ThirdPartyIncomeYear == year ? profile.ThirdPartyYtdIncome : 0m);
        var alerts = new List<string>();
        if (Is(profile, RecipientRegimes.Agent25Bis))
        {
            AddAgent(alerts, profile, today, latestCertificateEnd);
        }
        else if (Is(profile, RecipientRegimes.AuthorRoyalty))
        {
            if (profile.BirthDate is null && ItalianFiscalCode.BirthDate(profile.TaxCode, today) is null)
            {
                alerts.Add("birth_date_missing");
            }
        }
        else if (Is(profile, RecipientRegimes.OccasionalWorker))
        {
            if (!InlCoverage.IsCovered(sent, today))
            {
                alerts.Add(InlMissing);
            }

            if (total > Parameters.OccasionalInpsThreshold)
            {
                alerts.Add("occasional_threshold_reached");
            }
        }
        else if (Is(profile, RecipientRegimes.AmateurSports))
        {
            if (total > Parameters.SportsExemptThreshold)
            {
                alerts.Add("sports_threshold_reached");
            }
        }
        else if (!profile.IsCulturalSector && companyGross > Parameters.SwissDeMinimis)
        {
            alerts.Add("avs_de_minimis_exceeded");
        }

        return alerts;
    }

    private static bool Is(RecipientProfile profile, string regime) => string.Equals(profile.Regime, regime, StringComparison.Ordinal);

    private static void AddAgent(List<string> alerts, RecipientProfile profile, DateOnly today, DateOnly? latestCertificateEnd)
    {
        if (latestCertificateEnd is not { } end || end < today)
        {
            alerts.Add("agent_certificate_missing");
        }
        else if (end <= today.AddDays(RecipientViews.ExpiringDays))
        {
            alerts.Add("agent_certificate_expiring");
        }

        if (profile.EnasarcoMandate is null)
        {
            alerts.Add("enasarco_mandate_missing");
        }
    }
}
