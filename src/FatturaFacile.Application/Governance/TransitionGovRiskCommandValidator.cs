// <copyright file="TransitionGovRiskCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Checks <see cref="TransitionGovRiskCommand"/>.</summary>
public sealed class TransitionGovRiskCommandValidator : AbstractValidator<TransitionGovRiskCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovRiskCommandValidator"/> class.</summary>
    public TransitionGovRiskCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("notes");
    }
}
