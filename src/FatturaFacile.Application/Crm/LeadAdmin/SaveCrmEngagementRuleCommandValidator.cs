// <copyright file="SaveCrmEngagementRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Crm.LeadAdmin;

/// <summary>Validates <see cref="SaveCrmEngagementRuleCommand"/>.</summary>
public sealed class SaveCrmEngagementRuleCommandValidator : AbstractValidator<SaveCrmEngagementRuleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmEngagementRuleCommandValidator"/> class.</summary>
    public SaveCrmEngagementRuleCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.RuleType).NotEmpty().When(c => c.Id is null).OverridePropertyName("rule_type");
        _ = RuleFor(c => c.RuleType).Must(v => CrmChoices.Allows(v, "field", "activity")).OverridePropertyName("rule_type").WithMessage("The type is not valid.");
        _ = RuleFor(c => c.Field.Value).Must(v => v is null || CrmScoringRuleFields.Engagement.Contains(v, StringComparer.Ordinal)).OverridePropertyName("field").WithMessage("The field is not valid.");
        _ = RuleFor(c => c.Operator.Value).Must(v => v is null || CrmScoringRuleFields.EngagementOperators.Contains(v, StringComparer.Ordinal)).OverridePropertyName("operator").WithMessage("The operator is not valid.");
        _ = RuleFor(c => c.Value.Value).MaximumLength(500).OverridePropertyName("value");
        _ = RuleFor(c => c.ActivityType.Value).Must(v => CrmChoices.Allows(v, "task", "call", "meeting", "note", "email", "follow_up")).OverridePropertyName("activity_type").WithMessage("The activity type is not valid.");
        _ = RuleFor(c => c.ActivityStatus.Value).Must(v => CrmChoices.Allows(v, "pending", "in_progress", "completed", "cancelled")).OverridePropertyName("activity_status").WithMessage("The activity status is not valid.");
        _ = RuleFor(c => c.Points).NotNull().When(c => c.Id is null).OverridePropertyName("points");
        _ = RuleFor(c => c.Points).InclusiveBetween(-100, 100).OverridePropertyName("points");
        _ = RuleFor(c => c.MaxPoints.Value).InclusiveBetween(0, 100).OverridePropertyName("max_points");
        _ = RuleFor(c => c.Sequence).InclusiveBetween(0, 100_000).OverridePropertyName("sequence");
    }
}
