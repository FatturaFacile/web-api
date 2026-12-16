// <copyright file="GetVarianceWaterfallQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Variance;

/// <summary>Validates <see cref="GetVarianceWaterfallQuery"/>; a budget is required.</summary>
public sealed class GetVarianceWaterfallQueryValidator : AbstractValidator<GetVarianceWaterfallQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetVarianceWaterfallQueryValidator"/> class.</summary>
    /// <param name="plans">The plans.</param>
    public GetVarianceWaterfallQueryValidator(IRepository<ControllingBudgetPlan> plans)
    {
        this.Check((query, failures) =>
        {
            VarianceRules.Check(failures, query.Filter);
            if (string.IsNullOrWhiteSpace(query.Filter.BudgetId))
            {
                ContractRules.Add(failures, "budget_id", "A budget is required.");
            }
        });
        this.CheckLookups((query, failures, cancellationToken) => VarianceRules.CheckPlansAsync(failures, query.Filter, plans, cancellationToken));
    }
}
