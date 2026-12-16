// <copyright file="ListBudgetLinesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Validates <see cref="ListBudgetLinesQuery"/>.</summary>
public sealed class ListBudgetLinesQueryValidator : AbstractValidator<ListBudgetLinesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetLinesQueryValidator"/> class.</summary>
    public ListBudgetLinesQueryValidator()
    {
        this.Check((query, failures) =>
    {
        QueryRules.Uuid(failures, "account_id", query.Filter.AccountId);
        QueryRules.Uuid(failures, "cost_center_id", query.Filter.CostCenterId);
        QueryRules.Uuid(failures, "project_id", query.Filter.ProjectId);
        QueryRules.WholeNumber(failures, "period", query.Filter.Period, required: false, 1, 12);
    });
    }
}
