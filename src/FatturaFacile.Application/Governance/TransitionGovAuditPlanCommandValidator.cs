// <copyright file="TransitionGovAuditPlanCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="TransitionGovAuditPlanCommand"/>.</summary>
public sealed class TransitionGovAuditPlanCommandValidator : AbstractValidator<TransitionGovAuditPlanCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovAuditPlanCommandValidator"/> class.</summary>
    public TransitionGovAuditPlanCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("notes");
    }
}
