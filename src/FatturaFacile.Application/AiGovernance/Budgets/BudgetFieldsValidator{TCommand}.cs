// <copyright file="BudgetFieldsValidator{TCommand}.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiGovernance;
using FluentValidation;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// The rules of the fields of a budget: the Laravel "SaveBudgetRequest". On creation the currency and one limit are required.
/// </summary>
/// <typeparam name="TCommand">The command.</typeparam>
public abstract class BudgetFieldsValidator<TCommand> : OptionalFieldValidator<TCommand>
    where TCommand : BudgetFields
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BudgetFieldsValidator{TCommand}"/> class.
    /// </summary>
    /// <param name="isCreate">True when the budget is created, false when it is changed.</param>
    protected BudgetFieldsValidator(bool isCreate)
    {
        _ = RuleFor(c => c.FeatureCode.Value)
            .Must(value => value is not null && FeatureCodes.BudgetValues.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected feature code is invalid.")
            .When(c => c.FeatureCode.HasValue)
            .OverridePropertyName("feature_code");
        _ = RuleFor(c => c.Currency.Value)
            .Must(value => value is not null && AiTokenBudget.Currencies.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected currency is invalid.")
            .When(c => isCreate || c.Currency.HasValue)
            .OverridePropertyName("currency");
        _ = RuleFor(c => c.MonthlyTokenLimit.Value)
            .Must(value => value is { } tokens && tokens == decimal.Truncate(tokens))
            .WithMessage("The monthly token limit field must be an integer.")
            .When(c => c.MonthlyTokenLimit.Value is not null)
            .OverridePropertyName("monthly_token_limit");
        _ = RuleFor(c => c.MonthlyTokenLimit.Value)
            .Must(value => value is { } tokens && tokens >= 0m && tokens <= AiTokenBudget.MaxTokenLimit)
            .WithMessage($"The monthly token limit field must be between 0 and {AiTokenBudget.MaxTokenLimit.ToString(CultureInfo.InvariantCulture)}.")
            .When(c => c.MonthlyTokenLimit.Value is not null)
            .OverridePropertyName("monthly_token_limit");
        _ = RuleFor(c => c.MonthlyCostLimit.Value)
            .Must(value => value is { } cost && cost >= 0m && cost <= AiTokenBudget.MaxCostLimit)
            .WithMessage($"The monthly cost limit field must be between 0 and {AiTokenBudget.MaxCostLimit.ToString(CultureInfo.InvariantCulture)}.")
            .When(c => c.MonthlyCostLimit.Value is not null)
            .OverridePropertyName("monthly_cost_limit");
        _ = RuleFor(c => c.AlertThresholdPercent.Value)
            .Must(value => value is >= 1 and <= 100)
            .WithMessage("The alert threshold percent field must be between 1 and 100.")
            .When(c => c.AlertThresholdPercent.HasValue)
            .OverridePropertyName("alert_threshold_percent");
        _ = RuleFor(c => c.HardCapEnabled.Value)
            .NotNull()
            .WithMessage("The hard cap enabled field must be true or false.")
            .When(c => c.HardCapEnabled.HasValue)
            .OverridePropertyName("hard_cap_enabled");
        _ = RuleFor(c => c.MonthlyTokenLimit.Value)
            .Must((command, _) => command.MonthlyTokenLimit.Value is not null || command.MonthlyCostLimit.Value is not null)
            .WithMessage("At least one of the monthly token limit and the monthly cost limit is required.")
            .When(_ => isCreate)
            .OverridePropertyName("monthly_token_limit");
    }
}
