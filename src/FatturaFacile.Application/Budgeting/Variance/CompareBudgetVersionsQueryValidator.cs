// <copyright file="CompareBudgetVersionsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.Variance;

/// <summary>Validates the comparison.</summary>
public sealed class CompareBudgetVersionsQueryValidator : AbstractValidator<CompareBudgetVersionsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CompareBudgetVersionsQueryValidator"/> class.</summary>
    public CompareBudgetVersionsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            BudgetVarianceFilterRules.Check(failures, query.Filter, BudgetVarianceGroupings.All);
            if (!Guid.TryParse(query.With, out var other))
            {
                ContractRules.Add(failures, "with", "The with field must be a valid UUID.");
            }
            else if (other == query.VersionId)
            {
                ContractRules.Add(failures, "with", "The selected with is invalid.");
            }
        });
    }
}
