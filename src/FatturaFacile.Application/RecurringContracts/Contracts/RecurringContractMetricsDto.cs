// <copyright file="RecurringContractMetricsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// The counts and the recurring revenue of the contracts (Laravel "metrics" answer).
/// </summary>
/// <param name="ActiveCount">The active contracts.</param>
/// <param name="DraftCount">The drafts.</param>
/// <param name="SuspendedCount">The suspended contracts.</param>
/// <param name="DueForBillingCount">The active contracts whose next billing day has come.</param>
/// <param name="ExpiringIn30DaysCount">The active contracts that end within 30 days.</param>
/// <param name="Mrr">The monthly recurring revenue by currency.</param>
/// <param name="Arr">The annual recurring revenue by currency.</param>
public sealed record RecurringContractMetricsDto(
    int ActiveCount,
    int DraftCount,
    int SuspendedCount,
    int DueForBillingCount,
    [property: JsonPropertyName("expiring_in_30_days_count")] int ExpiringIn30DaysCount,
    ContractRevenueDto Mrr,
    ContractRevenueDto Arr);
