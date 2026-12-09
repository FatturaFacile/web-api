// <copyright file="SetBudgetCapCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiOrchestrator;
using FluentValidation;

namespace FatturaFacile.Application.AiOrchestrator.Budget;

/// <summary>
/// Validates <see cref="SetBudgetCapCommand"/> (the rules of the Laravel "SetBudgetCapRequest").
/// </summary>
public sealed class SetBudgetCapCommandValidator : OptionalFieldValidator<SetBudgetCapCommand>
{
    /// <summary>The smallest budget.</summary>
    public const decimal Minimum = 0.01m;

    /// <summary>The largest budget.</summary>
    public const decimal Maximum = 999_999_999.99m;

    /// <summary>
    /// Initializes a new instance of the <see cref="SetBudgetCapCommandValidator"/> class.
    /// </summary>
    public SetBudgetCapCommandValidator()
    {
        _ = RuleFor(c => c.MonthlyTokenBudgetCapAmount)
            .Must(amount => amount.HasValue)
            .WithMessage("The monthly token budget cap amount field must be present.")
            .OverridePropertyName("monthly_token_budget_cap_amount");
        _ = RuleFor(c => c.MonthlyTokenBudgetCapAmount.Value)
            .GreaterThanOrEqualTo(Minimum)
            .WithMessage($"The monthly token budget cap amount field must be at least {Minimum.ToString(CultureInfo.InvariantCulture)}.")
            .LessThanOrEqualTo(Maximum)
            .WithMessage($"The monthly token budget cap amount field must not be greater than {Maximum.ToString(CultureInfo.InvariantCulture)}.")
            .When(c => c.MonthlyTokenBudgetCapAmount.HasValue && c.MonthlyTokenBudgetCapAmount.Value is not null)
            .OverridePropertyName("monthly_token_budget_cap_amount");
        RequiredChoice(c => c.BudgetCurrency, "budget_currency", BudgetCurrencies.All, _ => true);
        _ = RuleFor(c => c.DegradeToLocalOnBudgetExceeded.Value)
            .NotNull()
            .WithMessage("The degrade to local on budget exceeded field must be true or false.")
            .When(c => c.DegradeToLocalOnBudgetExceeded.HasValue)
            .OverridePropertyName("degrade_to_local_on_budget_exceeded");
    }
}
