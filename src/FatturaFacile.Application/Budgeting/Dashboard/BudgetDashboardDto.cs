// <copyright file="BudgetDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Variance;

namespace FatturaFacile.Application.Budgeting.Dashboard;

/// <summary>The overview of the budgets.</summary>
public sealed record BudgetDashboardDto
{
    /// <summary>Gets the counts.</summary>
    public required BudgetDashboardVersionsDto Versions { get; init; }

    /// <summary>Gets the versions waiting for approval.</summary>
    public IReadOnlyList<BudgetPendingApprovalDto> PendingApproval { get; init; } = [];

    /// <summary>Gets the version reported.</summary>
    public BudgetSelectedVersionDto? SelectedVersion { get; init; }

    /// <summary>Gets the last period compared, zero before the year starts.</summary>
    public int ThroughPeriod { get; init; }

    /// <summary>Gets the totals.</summary>
    public BudgetDashboardTotalsDto? Totals { get; init; }

    /// <summary>Gets the monthly series.</summary>
    public IReadOnlyList<BudgetDashboardPointDto> Series { get; init; } = [];

    /// <summary>Gets the five largest adverse variances by account.</summary>
    public IReadOnlyList<BudgetVarianceRowDto> TopOverruns { get; init; } = [];

    /// <summary>Gets the drivers of the version.</summary>
    public int DriversCount { get; init; }
}
