// <copyright file="UpdateBudgetPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="UpdateBudgetPlanCommand"/>.</summary>
public sealed class UpdateBudgetPlanCommandValidator : AbstractValidator<UpdateBudgetPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetPlanCommandValidator"/> class.</summary>
    /// <param name="store">The plans.</param>
    public UpdateBudgetPlanCommandValidator(BudgetPlanStore store)
    {
        this.Check((command, failures) => BudgetRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => BudgetRules.CheckCodeFreeAsync(failures, command.Code.Value, command.Id, store, cancellationToken));
    }
}
