// <copyright file="FinOpsSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The FinOps dashboard of a billing period (Laravel "FinOpsSummaryQuery"): consumption and cost by feature, department, user and
/// model, the personal data redacted, the share of sovereign traffic, the reviews waiting and every budget with its state.
/// </summary>
/// <param name="BillingPeriod">The billing period, "YYYY-MM".</param>
/// <param name="Currency">The currency of the costs: the one of the company, CHF or EUR.</param>
/// <param name="Totals">The consumption.</param>
/// <param name="PiiEntitiesRedacted">The personal data found in the period.</param>
/// <param name="Traffic">The routing of the calls.</param>
/// <param name="BlockedRequests">The calls stopped by a budget, an objection or the sovereignty rules.</param>
/// <param name="PendingHitl">The results waiting for a review, whatever the period.</param>
/// <param name="ByFeature">The consumption by feature, the biggest first.</param>
/// <param name="ByDepartment">The consumption by department.</param>
/// <param name="ByUser">The consumption by user, with the name.</param>
/// <param name="ByModel">The consumption by model.</param>
/// <param name="Budgets">The budgets with their consumption.</param>
public sealed record FinOpsSummaryDto(
    string BillingPeriod,
    string Currency,
    FinOpsTotalsDto Totals,
    long PiiEntitiesRedacted,
    FinOpsTrafficDto Traffic,
    int BlockedRequests,
    int PendingHitl,
    IReadOnlyList<FinOpsBucketDto> ByFeature,
    IReadOnlyList<FinOpsBucketDto> ByDepartment,
    IReadOnlyList<FinOpsBucketDto> ByUser,
    IReadOnlyList<FinOpsBucketDto> ByModel,
    IReadOnlyList<BudgetDto> Budgets);
