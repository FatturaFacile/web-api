// <copyright file="TransitionGovActionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="TransitionGovActionCommand"/>.</summary>
public sealed class TransitionGovActionCommandValidator : AbstractValidator<TransitionGovActionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovActionCommandValidator"/> class.</summary>
    public TransitionGovActionCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("notes");
    }
}
