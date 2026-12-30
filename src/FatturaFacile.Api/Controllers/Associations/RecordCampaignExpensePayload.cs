// <copyright file="RecordCampaignExpensePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a campaign cost.</summary>
/// <param name="IncurredOn">The day.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
/// <param name="ExpenseAccountId">The expense account.</param>
/// <param name="PaymentMethod">cash or bank.</param>
/// <param name="CategoryId">The expense category.</param>
public sealed record RecordCampaignExpensePayload(
    [property: JsonPropertyName("incurred_on")] DateOnly? IncurredOn,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? Amount,
    [property: JsonPropertyName("expense_account_id")] Guid? ExpenseAccountId,
    [property: JsonPropertyName("payment_method")] string? PaymentMethod,
    [property: JsonPropertyName("category_id")] Guid? CategoryId);
