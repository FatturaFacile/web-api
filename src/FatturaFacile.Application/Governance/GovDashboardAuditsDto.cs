// <copyright file="GovDashboardAuditsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The audit figures.</summary>
/// <param name="Year">The current year.</param>
/// <param name="PlanStatus">The status of the plan of the year.</param>
/// <param name="PlanAudits">The audits of the plan, cancelled ones excluded.</param>
/// <param name="PlanClosed">The closed audits of the plan.</param>
/// <param name="PlanCompletionRate">The percentage closed; null without audits.</param>
/// <param name="InProgress">The audits in fieldwork or reporting.</param>
/// <param name="LateToStart">The planned audits past their start.</param>
public sealed record GovDashboardAuditsDto(
    int Year,
    string? PlanStatus,
    int PlanAudits,
    int PlanClosed,
    decimal? PlanCompletionRate,
    int InProgress,
    int LateToStart);
