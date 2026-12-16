// <copyright file="ListBudgetPlansQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="ListBudgetPlansQuery"/>.</summary>
public sealed class ListBudgetPlansQueryValidator : AbstractValidator<ListBudgetPlansQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetPlansQueryValidator"/> class.</summary>
    public ListBudgetPlansQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.WholeNumber(failures, "fiscal_year", query.FiscalYear, required: false, 0, 9999);
            QueryRules.OneOf(failures, "plan_type", query.PlanType, BudgetContract.Types);
            QueryRules.OneOf(failures, "status", query.Status, BudgetContract.Statuses);
        });
    }
}
