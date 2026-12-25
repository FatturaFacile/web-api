// <copyright file="TransitionStatutoryDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.StatutoryFinancials;
using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="TransitionStatutoryDossierCommand"/>.</summary>
public sealed class TransitionStatutoryDossierCommandValidator : AbstractValidator<TransitionStatutoryDossierCommand>
{
    private static readonly string[] Targets = [StatutoryVocabulary.Locked, StatutoryVocabulary.Filed, StatutoryVocabulary.Draft];

    /// <summary>Initializes a new instance of the <see cref="TransitionStatutoryDossierCommandValidator"/> class.</summary>
    public TransitionStatutoryDossierCommandValidator()
    {
        _ = RuleFor(c => c.Target)
            .Must(v => v is not null && Targets.Contains(v, StringComparer.Ordinal))
            .OverridePropertyName("target")
            .WithMessage("The selected target is invalid.");
        _ = RuleFor(c => c.Reference)
            .MaximumLength(120)
            .OverridePropertyName("reference")
            .WithMessage("The reference field must not be greater than 120 characters.");
    }
}
