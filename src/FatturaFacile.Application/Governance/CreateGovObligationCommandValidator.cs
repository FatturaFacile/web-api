// <copyright file="CreateGovObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="CreateGovObligationCommand"/>.</summary>
public sealed class CreateGovObligationCommandValidator : AbstractValidator<CreateGovObligationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateGovObligationCommandValidator"/> class.</summary>
    public CreateGovObligationCommandValidator()
    {
        _ = RuleFor(c => c.Input.Framework).Must(v => v is not null && GovObligationFrameworks.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported framework.").OverridePropertyName("framework");
        _ = RuleFor(c => c.Input.Jurisdiction).Must(v => v is not null && GovObligationFrameworks.Jurisdictions.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported jurisdiction.").OverridePropertyName("jurisdiction");
        _ = RuleFor(c => c.Input.Recurrence).Must(v => v is not null && GovObligationRecurrences.All.Contains(v, StringComparer.Ordinal))
            .WithMessage("Unsupported recurrence.").OverridePropertyName("recurrence");
        _ = RuleFor(c => c.Input.Title).NotEmpty().MaximumLength(GovAuditPlanLimits.TitleMaxLength).OverridePropertyName("title");
        _ = RuleFor(c => c.Input.DueDate).NotNull().OverridePropertyName("due_date");
        _ = RuleFor(c => c.Input.ReminderDays).InclusiveBetween(0, 365).OverridePropertyName("reminder_days");
        _ = RuleFor(c => c.Input.Description).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("description");
        _ = RuleFor(c => c.Input.LegalReference).MaximumLength(GovAuditPlanLimits.TitleMaxLength).OverridePropertyName("legal_reference");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("notes");
    }
}
