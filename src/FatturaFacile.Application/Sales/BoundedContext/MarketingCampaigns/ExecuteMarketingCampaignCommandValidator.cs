// <copyright file="ExecuteMarketingCampaignCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;

/// <summary>
/// Validates <see cref="ExecuteMarketingCampaignCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class ExecuteMarketingCampaignCommandValidator : AbstractValidator<ExecuteMarketingCampaignCommand>
{
    private static readonly string[] ChannelValues = ["dem_email", "sms", "whatsapp", "omnichannel"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExecuteMarketingCampaignCommandValidator"/> class.
    /// </summary>
    public ExecuteMarketingCampaignCommandValidator()
    {
        this.OptionalText(c => c.CampaignCode.Value, "campaign_code", 40);
        this.RequiredText(c => c.Name.Value, "name", 180);
        this.OptionalChoice(c => c.Channel.Value, "channel", ChannelValues);
        this.OptionalInteger(c => c.RfmRecencyScore.Value, "rfm_recency_score", min: 1, max: 5);
        this.OptionalInteger(c => c.RfmFrequencyScore.Value, "rfm_frequency_score", min: 1, max: 5);
        this.OptionalInteger(c => c.RfmMonetaryScore.Value, "rfm_monetary_score", min: 1, max: 5);
        this.OptionalChoice(c => c.RfmSegment.Value, "rfm_segment", RfmSegmentCodes.Values);
        this.OptionalInteger(c => c.TargetAudienceCount.Value, "target_audience_count", min: 1, max: null);
        this.OptionalInteger(c => c.OptedOutSuppressedCount.Value, "opted_out_suppressed_count", min: 0, max: null);
        this.OptionalNumber(c => c.CampaignCost.Value, "campaign_cost", min: 0m, max: null);
        this.OptionalNumber(c => c.AttributedRevenue.Value, "attributed_revenue", min: 0m, max: null);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
    }
}
