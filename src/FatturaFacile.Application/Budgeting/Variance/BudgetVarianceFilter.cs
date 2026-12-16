// <copyright file="BudgetVarianceFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The query string of the reports.</summary>
/// <param name="ThroughPeriod">through_period.</param>
/// <param name="GroupBy">group_by.</param>
/// <param name="AccountId">account_id.</param>
/// <param name="CostCenterId">cost_center_id.</param>
/// <param name="ProjectId">project_id.</param>
public sealed record BudgetVarianceFilter(string? ThroughPeriod = null, string? GroupBy = null, string? AccountId = null, string? CostCenterId = null, string? ProjectId = null)
{
    /// <summary>Gets the last period, 12 when not given. Read after validation.</summary>
    public int Through => string.IsNullOrEmpty(ThroughPeriod) ? 12 : int.Parse(ThroughPeriod, CultureInfo.InvariantCulture);

    /// <summary>Gets the grouping, account when not given.</summary>
    public string Grouping => string.IsNullOrEmpty(GroupBy) ? BudgetVarianceGroupings.Account : GroupBy;

    /// <summary>Gets the narrowing. Read after validation.</summary>
    public BudgetVarianceScope Scope => new(Id(AccountId), Id(CostCenterId), Id(ProjectId));

    private static Guid? Id(string? value) => string.IsNullOrEmpty(value) ? null : Guid.Parse(value, CultureInfo.InvariantCulture);
}
