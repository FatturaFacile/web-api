// <copyright file="HistorySummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Dashboard;

namespace FatturaFacile.Application.DebtCollection.History;

/// <summary>The figures at the top of the dunning history of a customer.</summary>
/// <param name="OpenOverdue">The overdue open amount per currency.</param>
/// <param name="CurrentLevel">The highest level of a notice that is still in force, if any.</param>
/// <param name="InterestAccrued">The interest charged by the notices, per currency.</param>
/// <param name="FeesCharged">The fees charged by the notices, per currency.</param>
/// <param name="ActiveExclusions">The exclusions in force.</param>
/// <param name="ActivePlans">The payment plans in force.</param>
public sealed record HistorySummaryDto(
    IReadOnlyList<DashboardAmountDto> OpenOverdue,
    int? CurrentLevel,
    IReadOnlyList<DashboardAmountDto> InterestAccrued,
    IReadOnlyList<DashboardAmountDto> FeesCharged,
    int ActiveExclusions,
    int ActivePlans);
