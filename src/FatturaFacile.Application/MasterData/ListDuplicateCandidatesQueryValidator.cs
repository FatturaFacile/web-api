// <copyright file="ListDuplicateCandidatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterData;
using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="ListDuplicateCandidatesQuery"/>.</summary>
public sealed class ListDuplicateCandidatesQueryValidator : AbstractValidator<ListDuplicateCandidatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListDuplicateCandidatesQueryValidator"/> class.</summary>
    public ListDuplicateCandidatesQueryValidator()
    {
        _ = RuleFor(q => q.ResolutionAction).Must(a => a is null || MdmVocabulary.Actions.Contains(a, StringComparer.Ordinal))
            .OverridePropertyName("resolution_action").WithMessage("The selected resolution action is invalid.");
        _ = RuleFor(q => q.Source).Must(s => s is null || MdmVocabulary.Sources.Contains(s, StringComparer.Ordinal))
            .OverridePropertyName("source").WithMessage("The selected source is invalid.");
        _ = RuleFor(q => q.MinScore).InclusiveBetween(0, 100).When(q => q.MinScore is not null).OverridePropertyName("min_score");
    }
}
