// <copyright file="GetBudgetVarianceQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Validates the variance report.</summary>
public sealed class GetBudgetVarianceQueryValidator : AbstractValidator<GetBudgetVarianceQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBudgetVarianceQueryValidator"/> class.</summary>
    public GetBudgetVarianceQueryValidator()
    {
        this.Check((query, failures) => BudgetVarianceFilterRules.Check(failures, query.Filter, BudgetVarianceGroupings.All));
    }
}
