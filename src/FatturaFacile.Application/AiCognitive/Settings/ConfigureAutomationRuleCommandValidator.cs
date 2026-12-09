// <copyright file="ConfigureAutomationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm;
using FatturaFacile.Domain.AiCognitive;
using FluentValidation;

namespace FatturaFacile.Application.AiCognitive.Settings;

/// <summary>
/// Validates <see cref="ConfigureAutomationRuleCommand"/> (the rules of the Laravel "ConfigureAutomationRuleRequest").
/// </summary>
public sealed class ConfigureAutomationRuleCommandValidator : OptionalFieldValidator<ConfigureAutomationRuleCommand>
{
    /// <summary>The lowest confidence a rule may require.</summary>
    public const decimal MinimumConfidence = 0.5m;

    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigureAutomationRuleCommandValidator"/> class.
    /// </summary>
    public ConfigureAutomationRuleCommandValidator()
    {
        _ = RuleFor(c => c.IsEnabled.Value).NotNull().WithMessage("The is enabled field is required.").OverridePropertyName("is_enabled");
        _ = RuleFor(c => c.AutoApproveEnabled.Value).NotNull().WithMessage("The auto approve enabled field is required.").OverridePropertyName("auto_approve_enabled");
        _ = RuleFor(c => c.AutoApproveMinConfidence.Value)
            .NotNull()
            .WithMessage("The auto approve min confidence field is required.")
            .OverridePropertyName("auto_approve_min_confidence");
        _ = RuleFor(c => c.AutoApproveMinConfidence.Value)
            .Must(value => value is null || value.Value >= MinimumConfidence)
            .WithMessage("The auto approve min confidence field must be at least 0.5.")
            .When(c => c.AutoApproveMinConfidence.HasValue)
            .OverridePropertyName("auto_approve_min_confidence");
        _ = RuleFor(c => c.AutoApproveMinConfidence.Value)
            .Must(value => value is null || value.Value <= 1m)
            .WithMessage("The auto approve min confidence field must not be greater than 1.")
            .When(c => c.AutoApproveMinConfidence.HasValue)
            .OverridePropertyName("auto_approve_min_confidence");
        AtLeast(c => c.MaxAutoAmount, "max_auto_amount", 0m);
        RequiredChoice(c => c.DataClassification, "data_classification", DataClassifications.All, _ => true);
        Choice(c => c.PreferredProvider, "preferred_provider", AiProviders.All);
    }
}
