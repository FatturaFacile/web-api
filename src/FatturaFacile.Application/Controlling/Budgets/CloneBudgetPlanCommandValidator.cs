// <copyright file="CloneBudgetPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="CloneBudgetPlanCommand"/>.</summary>
public sealed class CloneBudgetPlanCommandValidator : AbstractValidator<CloneBudgetPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloneBudgetPlanCommandValidator"/> class.</summary>
    /// <param name="store">The plans.</param>
    public CloneBudgetPlanCommandValidator(BudgetPlanStore store)
    {
        this.Check((command, failures) =>
        {
            BudgetRules.CheckCodeAndName(failures, command.Code, command.Name);
            ContractRules.Amount(failures, "uplift_percent", command.UpliftPercent, Presence.Optional, -100m, 1000m);
            ContractRules.OneOf(failures, "plan_type", command.PlanType, Presence.Optional, BudgetContract.Types);
        });
        this.CheckLookups((command, failures, cancellationToken) => BudgetRules.CheckCodeFreeAsync(failures, command.Code.Value, exceptId: null, store, cancellationToken));
    }
}
