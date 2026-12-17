// <copyright file="UpdateBudgetSpendRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="UpdateBudgetSpendRuleCommand"/>.</summary>
public sealed class UpdateBudgetSpendRuleCommandValidator : AbstractValidator<UpdateBudgetSpendRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateBudgetSpendRuleCommandValidator"/> class.</summary>
    public UpdateBudgetSpendRuleCommandValidator()
    {
        this.Check((command, failures) => BudgetSpendRuleRules.Validate(command, Presence.RequiredWhenSent, failures));
    }
}
