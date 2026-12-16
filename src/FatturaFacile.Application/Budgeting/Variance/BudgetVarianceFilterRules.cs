// <copyright file="BudgetVarianceFilterRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Controlling.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>The rules of the query string of the reports.</summary>
public static class BudgetVarianceFilterRules
{
    /// <summary>Checks the filter.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filter.</param>
    /// <param name="groupings">The allowed groupings.</param>
    public static void Check(ICollection<ValidationFailure> failures, BudgetVarianceFilter filter, IReadOnlyList<string> groupings)
    {
        ArgumentNullException.ThrowIfNull(filter);
        QueryRules.WholeNumber(failures, "through_period", filter.ThroughPeriod, required: false, 1, 12);
        QueryRules.OneOf(failures, "group_by", filter.GroupBy, groupings);
        QueryRules.Uuid(failures, "account_id", filter.AccountId);
        QueryRules.Uuid(failures, "cost_center_id", filter.CostCenterId);
        QueryRules.Uuid(failures, "project_id", filter.ProjectId);
    }
}
