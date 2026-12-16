// <copyright file="VarianceRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>The checks of the query string of the variance reports.</summary>
public static class VarianceRules
{
    /// <summary>Checks the values that need no database.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The query string.</param>
    public static void Check(ICollection<ValidationFailure> failures, VarianceFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        QueryRules.Uuid(failures, "budget_id", filter.BudgetId);
        QueryRules.Uuid(failures, "forecast_id", filter.ForecastId);
        QueryRules.OneOf(failures, "group_by", filter.GroupBy, VarianceContract.Groups);
        QueryRules.OneOf(failures, "period_mode", filter.PeriodMode, VarianceContract.PeriodModes);
        QueryRules.WholeNumber(failures, "month", filter.Month, required: false, 1, 12);
        QueryRules.WholeNumber(failures, "fiscal_year", filter.FiscalYear, required: false, 2000, 2100);
    }

    /// <summary>Checks that the plans of the query string exist.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The query string.</param>
    /// <param name="plans">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the checks are done.</returns>
    public static Task CheckPlansAsync(ICollection<ValidationFailure> failures, VarianceFilter filter, IRepository<ControllingBudgetPlan> plans, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(filter);
        ArgumentNullException.ThrowIfNull(plans);
        return CheckPlansCoreAsync(failures, filter, plans, cancellationToken);
    }

    private static async Task CheckPlansCoreAsync(ICollection<ValidationFailure> failures, VarianceFilter filter, IRepository<ControllingBudgetPlan> plans, CancellationToken cancellationToken)
    {
        foreach (var (field, text) in new[] { ("budget_id", filter.BudgetId), ("forecast_id", filter.ForecastId) })
        {
            if (Guid.TryParse(text, CultureInfo.InvariantCulture, out var id) && !await plans.AnyAsync(p => p.Id == id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");
            }
        }
    }
}
