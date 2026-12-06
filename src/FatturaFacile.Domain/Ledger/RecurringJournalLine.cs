// <copyright file="RecurringJournalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A line of the template of a recurring journal, as the Laravel "lines" column stores it (amounts as decimal text).
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="DebitAmount">The debit.</param>
/// <param name="CreditAmount">The credit.</param>
/// <param name="Description">The description.</param>
/// <param name="CostCenterId">The cost center.</param>
/// <param name="ProfitCenterId">The profit center.</param>
public sealed record RecurringJournalLine(
    [property: JsonPropertyName("account_id")] Guid AccountId,
    [property: JsonPropertyName("debit_amount")] string DebitAmount,
    [property: JsonPropertyName("credit_amount")] string CreditAmount,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("cost_center_id")] Guid? CostCenterId,
    [property: JsonPropertyName("profit_center_id")] Guid? ProfitCenterId);
