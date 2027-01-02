// <copyright file="SaveCrmAutomationSequenceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FluentValidation;

namespace FatturaFacile.Application.Crm.Automation;

/// <summary>Validates <see cref="SaveCrmAutomationSequenceCommand"/>.</summary>
public sealed class SaveCrmAutomationSequenceCommandValidator : AbstractValidator<SaveCrmAutomationSequenceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveCrmAutomationSequenceCommandValidator"/> class.</summary>
    public SaveCrmAutomationSequenceCommandValidator()
    {
        _ = RuleFor(c => c.Name).NotEmpty().When(c => c.Id is null).OverridePropertyName("name");
        _ = RuleFor(c => c.Name).MaximumLength(150).OverridePropertyName("name");
        _ = RuleFor(c => c.Entity).NotEmpty().When(c => c.Id is null).OverridePropertyName("entity");
        _ = RuleFor(c => c.Entity).Must(v => CrmChoices.Allows(v, CrmSegmentEntities.Contacts, CrmSegmentEntities.Leads)).OverridePropertyName("entity").WithMessage("The selected entity is invalid.");
        _ = RuleFor(c => c.TriggerType).NotEmpty().When(c => c.Id is null).OverridePropertyName("trigger_type");
        _ = RuleFor(c => c.TriggerType).Must(v => CrmChoices.Allows(v, [.. CrmAutomationTriggers.All])).OverridePropertyName("trigger_type").WithMessage("The selected trigger is invalid.");
        _ = RuleForEach(c => c.ExitConditions).Must(v => v is not null && CrmAutomationExitConditions.All.Contains(v, StringComparer.Ordinal)).OverridePropertyName("exit_conditions").WithMessage("The selected exit condition is invalid.");
        _ = RuleFor(c => c.Steps!.Count).LessThanOrEqualTo(50).When(c => c.Steps is not null).OverridePropertyName("steps");
        _ = RuleForEach(c => c.Steps).Must(s => s?.StepType is not null && CrmAutomationStepTypes.All.Contains(s.StepType, StringComparer.Ordinal)).OverridePropertyName("steps").WithMessage("The selected step type is invalid.");
        _ = RuleForEach(c => c.Steps).Must(s => s?.DelayDays is >= 0 and <= 365).OverridePropertyName("steps").WithMessage("The delay must be between 0 and 365 days.");
        _ = RuleForEach(c => c.Steps).Must(s => s is null || !string.Equals(s.StepType, CrmAutomationStepTypes.Email, StringComparison.Ordinal) || (!string.IsNullOrWhiteSpace(s.Subject) && !string.IsNullOrWhiteSpace(s.Body))).OverridePropertyName("steps").WithMessage("An e-mail step needs a subject and a body.");
        _ = RuleForEach(c => c.Steps).Must(s => (s?.Subject?.Length ?? 0) <= 200 && (s?.Body?.Length ?? 0) <= 20000).OverridePropertyName("steps").WithMessage("The subject or the body is too long.");
    }
}
