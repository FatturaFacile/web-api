// <copyright file="CheckBudgetSpendQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Budgeting;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="CheckBudgetSpendQuery"/>.</summary>
public sealed class CheckBudgetSpendQueryValidator : AbstractValidator<CheckBudgetSpendQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CheckBudgetSpendQueryValidator"/> class.</summary>
    public CheckBudgetSpendQueryValidator()
    {
        this.Check((query, failures) =>
        {
            ContractRules.OneOf(failures, "source_type", query.SourceType, Presence.Required, BudgetSourceTypes.All);
            ContractRules.OneOf(failures, "stage", query.Stage, Presence.Optional, BudgetSpendStages.All);
            ContractRules.Amount(failures, "amount", query.Amount, Presence.Required, 0m, 9_999_999_999_999m);
        });
    }
}
