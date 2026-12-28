// <copyright file="TransitionGovFindingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Governance;
using FluentValidation;

namespace FatturaFacile.Application.Governance;

/// <summary>Validates <see cref="TransitionGovFindingCommand"/>.</summary>
public sealed class TransitionGovFindingCommandValidator : AbstractValidator<TransitionGovFindingCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TransitionGovFindingCommandValidator"/> class.</summary>
    public TransitionGovFindingCommandValidator()
    {
        _ = RuleFor(c => c.Input.Status).NotEmpty().MaximumLength(30).OverridePropertyName("status");
        _ = RuleFor(c => c.Input.Notes).MaximumLength(GovRisk.TextMaxLength).OverridePropertyName("notes");
    }
}
