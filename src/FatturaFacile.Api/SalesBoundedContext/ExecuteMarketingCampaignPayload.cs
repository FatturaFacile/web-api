// <copyright file="ExecuteMarketingCampaignPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.MarketingCampaigns;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/marketing-campaigns" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ExecuteMarketingCampaignPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ExecuteMarketingCampaignCommand _command;

    private ExecuteMarketingCampaignPayload(JsonFieldReader reader, ExecuteMarketingCampaignCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ExecuteMarketingCampaignPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteMarketingCampaignCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            CampaignCode = reader.ReadString(body, "campaign_code"),
            Name = reader.ReadString(body, "name"),
            Channel = reader.ReadString(body, "channel"),
            RfmRecencyScore = reader.ReadInt(body, "rfm_recency_score"),
            RfmFrequencyScore = reader.ReadInt(body, "rfm_frequency_score"),
            RfmMonetaryScore = reader.ReadInt(body, "rfm_monetary_score"),
            RfmSegment = reader.ReadString(body, "rfm_segment"),
            JourneyDefinition = reader.ReadStructure(body, "journey_definition"),
            ExcludeInsolventOverdue = reader.ReadBoolean(body, "exclude_insolvent_overdue"),
            GdprNlpdLcslConsentVerified = reader.ReadBoolean(body, "gdpr_nlpd_lcsl_consent_verified"),
            TargetAudienceCount = reader.ReadInt(body, "target_audience_count"),
            OptedOutSuppressedCount = reader.ReadInt(body, "opted_out_suppressed_count"),
            CampaignCost = reader.ReadDecimal(body, "campaign_cost"),
            AttributedRevenue = reader.ReadDecimal(body, "attributed_revenue"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new ExecuteMarketingCampaignPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ExecuteMarketingCampaignCommand> EnsureTypesAsync(IValidator<ExecuteMarketingCampaignCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
