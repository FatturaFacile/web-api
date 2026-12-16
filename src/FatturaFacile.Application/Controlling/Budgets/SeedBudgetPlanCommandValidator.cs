// <copyright file="SeedBudgetPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="SeedBudgetPlanCommand"/>.</summary>
public sealed class SeedBudgetPlanCommandValidator : AbstractValidator<SeedBudgetPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SeedBudgetPlanCommandValidator"/> class.</summary>
    /// <param name="store">The plans.</param>
    public SeedBudgetPlanCommandValidator(BudgetPlanStore store)
    {
        this.Check((command, failures) =>
        {
            BudgetRules.CheckCodeAndName(failures, command.Code, command.Name);
            ClmValidation.Whole(failures, "fiscal_year", command.FiscalYear, Presence.Required, 2000, 2100);
            ContractRules.Amount(failures, "uplift_percent", command.UpliftPercent, Presence.Optional, -100m, 1000m);
        });
        this.CheckLookups((command, failures, cancellationToken) => BudgetRules.CheckCodeFreeAsync(failures, command.Code.Value, exceptId: null, store, cancellationToken));
    }
}
