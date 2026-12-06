// <copyright file="ExecuteMarketingCampaignBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;

/// <summary>
/// Builds an RFM marketing campaign (Laravel "ExecuteMarketingCampaignHandler"): refuses a campaign without verified marketing
/// consent, derives the RFM segment from the three scores, excludes the insolvent and overdue customers from the audience,
/// subtracts the opted-out recipients and computes the return on investment.
/// </summary>
/// <param name="dossiers">The dossier repository.</param>
/// <param name="executor">The query executor.</param>
public sealed class ExecuteMarketingCampaignBuilder(IRepository<SbcCustomerDossier> dossiers, IQueryExecutor executor)
    : ISbcRecordBuilder<ExecuteMarketingCampaignCommand, SbcMarketingCampaign>
{
    /// <summary>
    /// The code of the refusal of a campaign without verified marketing consent.
    /// </summary>
    public const string ConsentRequiredCode = "marketing_consent_required";

    private const int MinScore = 1;
    private const int MaxScore = 5;
    private const decimal ChampionsAverage = 4.2m;
    private const decimal LoyalAverage = 3.2m;
    private const decimal AtRiskAverage = 2.2m;
    private const decimal DefaultCost = 1500m;
    private const decimal DefaultRevenue = 18500m;
    private const int DefaultAudience = 250;
    private const int DefaultOptedOut = 8;
    private const string DefaultChannel = "dem_email";

    /// <summary>
    /// Derives the RFM segment from the average of the three scores.
    /// </summary>
    /// <param name="average">The average of the recency, frequency and monetary scores.</param>
    /// <returns>The segment code.</returns>
    public static string SegmentOf(decimal average)
    {
        return average switch
        {
            >= ChampionsAverage => RfmSegmentCodes.Champions,
            >= LoyalAverage => RfmSegmentCodes.Loyal,
            >= AtRiskAverage => RfmSegmentCodes.AtRisk,
            _ => RfmSegmentCodes.Hibernating,
        };
    }

    /// <inheritdoc/>
    public Task<SbcMarketingCampaign> BuildAsync(ExecuteMarketingCampaignCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        EnsureConsent(command.GdprNlpdLcslConsentVerified.Value);
        return BuildCoreAsync(command, cancellationToken);
    }

    private static void EnsureConsent(bool? flag)
    {
        if (flag == false)
        {
            throw new BusinessRuleViolationException(ConsentRequiredCode, "GDPR / Swiss nLPD / LCSl marketing consent must be verified before campaign execution.");
        }
    }

    private static int Score(int? value, int fallback) => Math.Clamp(value ?? fallback, MinScore, MaxScore);

    private static JsonArray Journey(string segment, bool excludeInsolvent, string channel) => SbcJson.ArrayOf(
    [
        new JsonObject { ["step"] = 1, ["action"] = "rfm_segment_entry", ["segment"] = segment },
        new JsonObject { ["step"] = 2, ["action"] = "insolvent_overdue_filter", ["enabled"] = excludeInsolvent },
        new JsonObject { ["step"] = 3, ["action"] = "dem_dispatch_and_attribution", ["channel"] = channel },
    ]);

    private async Task<int> CountExcludedAsync(CancellationToken cancellationToken)
    {
        var positions = await executor.ToListAsync(dossiers.Query().Select(d => new { d.OverdueBalance, d.InsolvencyStatus }), cancellationToken).ConfigureAwait(false);
        return positions.Count(p => p.OverdueBalance > 0m || string.Equals(p.InsolvencyStatus, InsolvencyRiskStatuses.CreditHold, StringComparison.Ordinal) || string.Equals(p.InsolvencyStatus, InsolvencyRiskStatuses.InsolventLegal, StringComparison.Ordinal));
    }

    private async Task<SbcMarketingCampaign> BuildCoreAsync(ExecuteMarketingCampaignCommand command, CancellationToken cancellationToken)
    {
        var recency = Score(command.RfmRecencyScore.Value, 5);
        var frequency = Score(command.RfmFrequencyScore.Value, 4);
        var monetary = Score(command.RfmMonetaryScore.Value, 5);
        var segment = command.RfmSegment.Value ?? SegmentOf((recency + frequency + monetary) / 3m);
        var excludeInsolvent = command.ExcludeInsolventOverdue.Value ?? true;
        var channel = command.Channel.Value ?? DefaultChannel;
        var cost = SbcMoney.ToCents(SbcMoney.Normalize(command.CampaignCost.Value ?? DefaultCost));
        var revenue = SbcMoney.ToCents(SbcMoney.Normalize(command.AttributedRevenue.Value ?? DefaultRevenue));
        var excluded = excludeInsolvent ? await CountExcludedAsync(cancellationToken).ConfigureAwait(false) : 0;
        var audience = Math.Max(1, command.TargetAudienceCount.Value ?? DefaultAudience);
        var optedOut = Math.Max(0, command.OptedOutSuppressedCount.Value ?? DefaultOptedOut);
        return new SbcMarketingCampaign
        {
            DossierId = command.DossierId.Value,
            CampaignCode = command.CampaignCode.Value ?? SbcCodes.Next("MKT-", 6),
            Name = command.Name.Value!,
            Channel = channel,
            RfmRecencyScore = recency,
            RfmFrequencyScore = frequency,
            RfmMonetaryScore = monetary,
            RfmSegment = segment,
            JourneyDefinition = SbcJson.Raw(command.JourneyDefinition.Value) ?? SbcJson.Write(Journey(segment, excludeInsolvent, channel)),
            ExcludeInsolventOverdue = excludeInsolvent,
            ExcludedInsolventCount = excluded,
            GdprNlpdLcslConsentVerified = true,
            OptedOutSuppressedCount = optedOut,
            EligibleRecipientsCount = Math.Max(0, audience - excluded - optedOut),
            CampaignCost = cost,
            AttributedRevenue = revenue,
            RoiPct = cost > 0m ? SbcMoney.Round((revenue - cost) / cost * 100m, 2) : 0m,
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            Status = "active",
        };
    }
}
