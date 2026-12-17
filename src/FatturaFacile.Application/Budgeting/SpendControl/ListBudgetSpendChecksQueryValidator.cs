// <copyright file="ListBudgetSpendChecksQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Controlling.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="ListBudgetSpendChecksQuery"/>.</summary>
public sealed class ListBudgetSpendChecksQueryValidator : AbstractValidator<ListBudgetSpendChecksQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListBudgetSpendChecksQueryValidator"/> class.</summary>
    public ListBudgetSpendChecksQueryValidator()
    {
        this.Check((query, failures) =>
        {
            QueryRules.OneOf(failures, "outcome", query.Outcome, BudgetSpendOutcomes.Logged);
            QueryRules.OneOf(failures, "source_type", query.SourceType, BudgetSourceTypes.All);
            QueryRules.Uuid(failures, "source_id", query.SourceId);
            QueryRules.Uuid(failures, "cost_center_id", query.CostCenterId);
        });
    }
}
