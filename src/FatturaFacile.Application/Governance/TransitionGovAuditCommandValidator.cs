// <copyright file="TransitionGovAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="TransitionGovAuditCommand"/>.</summary>
public sealed class TransitionGovAuditCommandValidator : AbstractValidator<TransitionGovAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovAuditCommandValidator"/> class.</summary>
    public TransitionGovAuditCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("notes");
    }
}
