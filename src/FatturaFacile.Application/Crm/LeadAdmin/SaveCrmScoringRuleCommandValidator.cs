// <copyright file="SaveCrmScoringRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="SaveCrmScoringRuleCommand"/>.</summary>
public sealed class SaveCrmScoringRuleCommandValidator : AbstractValidator<SaveCrmScoringRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmScoringRuleCommandValidator"/> class.</summary>
    public SaveCrmScoringRuleCommandValidator()
    {
        _ = RuleFor(c => c.Code).NotEmpty().When(c => c.Id is null).OverridePropertyName("code");
        _ = RuleFor(c => c.Code).MaximumLength(50).Matches("^[A-Za-z0-9_.-]+$").OverridePropertyName("code");
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Category).NotEmpty().When(c => c.Id is null).OverridePropertyName("category");
        _ = RuleFor(c => c.Category).Must(v => CrmChoices.Allows(v, "demographic", "behavioral")).OverridePropertyName("category").WithMessage("The category is not valid.");
        _ = RuleFor(c => c.Points).NotNull().When(c => c.Id is null).OverridePropertyName("points");
        _ = RuleFor(c => c.Points).InclusiveBetween(-100, 100).OverridePropertyName("points");
        _ = RuleFor(c => c.MaxApplications.Value).InclusiveBetween(1, 1000).OverridePropertyName("max_applications");
        _ = RuleFor(c => c.DecayDays.Value).InclusiveBetween(1, 3650).OverridePropertyName("decay_days");
    }
}
