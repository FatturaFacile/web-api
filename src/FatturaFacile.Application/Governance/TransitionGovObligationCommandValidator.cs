// <copyright file="TransitionGovObligationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="TransitionGovObligationCommand"/>.</summary>
public sealed class TransitionGovObligationCommandValidator : AbstractValidator<TransitionGovObligationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovObligationCommandValidator"/> class.</summary>
    public TransitionGovObligationCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovAuditPlanLimits.TextMaxLength).OverridePropertyName("notes");
    }
}
