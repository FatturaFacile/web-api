// <copyright file="CreateBudgetSpendRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Validates <see cref="CreateBudgetSpendRuleCommand"/>.</summary>
public sealed class CreateBudgetSpendRuleCommandValidator : AbstractValidator<CreateBudgetSpendRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateBudgetSpendRuleCommandValidator"/> class.</summary>
    public CreateBudgetSpendRuleCommandValidator()
    {
        this.Check((command, failures) => BudgetSpendRuleRules.Validate(command, Presence.Required, failures));
    }
}
