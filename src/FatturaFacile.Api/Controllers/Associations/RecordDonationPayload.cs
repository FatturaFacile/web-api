// <copyright file="RecordDonationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a donation.</summary>
/// <param name="DonorId">The donor.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="Kind">money or in_kind.</param>
/// <param name="Amount">The amount or value.</param>
/// <param name="InKindDescription">What was given in kind.</param>
/// <param name="ReceivedOn">The day.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="PaymentChannel">The channel.</param>
/// <param name="Purpose">The purpose.</param>
/// <param name="RevenueAccountId">The revenue account.</param>
/// <param name="CostCenterId">The cost centre.</param>
public sealed record RecordDonationPayload(
    [property: JsonPropertyName("donor_id")] Guid? DonorId,
    [property: JsonPropertyName("campaign_id")] Guid? CampaignId,
    [property: JsonPropertyName("kind")] string? Kind,
    [property: JsonPropertyName("amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Amount,
    [property: JsonPropertyName("in_kind_description")] string? InKindDescription,
    [property: JsonPropertyName("received_on")] DateOnly? ReceivedOn,
    [property: JsonPropertyName("payment_method")] string? PaymentMethod,
    [property: JsonPropertyName("payment_channel")] string? PaymentChannel,
    [property: JsonPropertyName("purpose")] string? Purpose,
    [property: JsonPropertyName("revenue_account_id")] Guid? RevenueAccountId,
    [property: JsonPropertyName("cost_center_id")] Guid? CostCenterId);
