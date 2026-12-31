// <copyright file="CampaignExpenseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Associations.Campaigns;

/// <summary>A cost of a campaign.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="CampaignId">The campaign.</param>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ExpenseAccountId">The expense account.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="JournalEntryId">The posting.</param>
public sealed record CampaignExpenseDto(
    [property: JsonPropertyName("id")] Guid Id,
    [property: JsonPropertyName("campaign_id")] Guid CampaignId,
    [property: JsonPropertyName("incurred_on")] DateOnly IncurredOn,
    [property: JsonPropertyName("description")] string Description,
    [property: JsonPropertyName("amount")] decimal Amount,
    [property: JsonPropertyName("expense_account_id")] Guid? ExpenseAccountId,
    [property: JsonPropertyName("payment_method")] string? PaymentMethod,
    [property: JsonPropertyName("journal_entry_id")] Guid? JournalEntryId);
