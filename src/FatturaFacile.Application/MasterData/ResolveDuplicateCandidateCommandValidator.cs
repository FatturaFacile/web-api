// <copyright file="ResolveDuplicateCandidateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterData;
using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="ResolveDuplicateCandidateCommand"/>.</summary>
public sealed class ResolveDuplicateCandidateCommandValidator : AbstractValidator<ResolveDuplicateCandidateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ResolveDuplicateCandidateCommandValidator"/> class.</summary>
    public ResolveDuplicateCandidateCommandValidator()
    {
        _ = RuleFor(c => c.Action).NotEmpty().Must(a => a is null || MdmVocabulary.Decisions.Contains(a, StringComparer.Ordinal))
            .OverridePropertyName("action").WithMessage("The selected action is invalid.");
        _ = RuleFor(c => c.SurvivorPartnerId).NotNull().When(c => string.Equals(c.Action, MdmVocabulary.Merge, StringComparison.Ordinal))
            .OverridePropertyName("survivor_partner_id");
    }
}
