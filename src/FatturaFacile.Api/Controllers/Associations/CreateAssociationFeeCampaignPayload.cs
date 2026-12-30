// <copyright file="CreateAssociationFeeCampaignPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>A new fee campaign.</summary>
/// <param name="FiscalYear">The year.</param>
/// <param name="CampaignName">The name.</param>
/// <param name="BillingDate">The billing day.</param>
/// <param name="DueDate">The due day.</param>
/// <param name="PaymentChannel">The payment channel.</param>
/// <param name="IncludeOpenAmountDonationSlip">Whether the notices carry a donation slip.</param>
/// <param name="MembershipTypeIds">The membership types to charge.</param>
public sealed record CreateAssociationFeeCampaignPayload(
    [property: JsonPropertyName("fiscal_year")] int? FiscalYear,
    [property: JsonPropertyName("campaign_name")] string? CampaignName,
    [property: JsonPropertyName("billing_date")] DateOnly? BillingDate,
    [property: JsonPropertyName("due_date")] DateOnly? DueDate,
    [property: JsonPropertyName("payment_channel")] string? PaymentChannel,
    [property: JsonPropertyName("include_open_amount_donation_slip")] bool? IncludeOpenAmountDonationSlip,
    [property: JsonPropertyName("membership_type_ids")] IReadOnlyList<Guid>? MembershipTypeIds);
