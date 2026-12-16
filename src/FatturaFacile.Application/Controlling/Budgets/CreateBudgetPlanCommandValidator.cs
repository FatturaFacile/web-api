// <copyright file="CreateBudgetPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Validates <see cref="CreateBudgetPlanCommand"/>.</summary>
public sealed class CreateBudgetPlanCommandValidator : AbstractValidator<CreateBudgetPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBudgetPlanCommandValidator"/> class.</summary>
    /// <param name="store">The plans.</param>
    public CreateBudgetPlanCommandValidator(BudgetPlanStore store)
    {
        this.Check((command, failures) => BudgetRules.Check(failures, command));
        this.CheckLookups((command, failures, cancellationToken) => BudgetRules.CheckCodeFreeAsync(failures, command.Code.Value, exceptId: null, store, cancellationToken));
    }
}
