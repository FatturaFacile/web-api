// <copyright file="ListSnapshotsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="ListSnapshotsQuery"/>.</summary>
public sealed class ListSnapshotsQueryValidator : AbstractValidator<ListSnapshotsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSnapshotsQueryValidator"/> class.</summary>
    public ListSnapshotsQueryValidator()
    {
        _ = RuleFor(q => q.SourceType)
            .Must(t => t is not null && BiVocabulary.ResourceTypes.Contains(t, StringComparer.Ordinal))
            .WithMessage("The selected source type is invalid.")
            .OverridePropertyName("source_type");
        _ = RuleFor(q => q.SourceId).NotEmpty().OverridePropertyName("source_id");
    }
}
