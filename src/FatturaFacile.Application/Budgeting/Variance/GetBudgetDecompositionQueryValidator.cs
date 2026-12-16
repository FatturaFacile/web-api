// <copyright file="GetBudgetDecompositionQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Validates the volume and price analysis.</summary>
public sealed class GetBudgetDecompositionQueryValidator : AbstractValidator<GetBudgetDecompositionQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetBudgetDecompositionQueryValidator"/> class.</summary>
    public GetBudgetDecompositionQueryValidator()
    {
        this.Check((query, failures) => BudgetVarianceFilterRules.Check(failures, query.Filter, BudgetVarianceGroupings.Dimensions));
    }
}
