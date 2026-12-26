// <copyright file="CreateSnapshotCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Validates <see cref="CreateSnapshotCommand"/>.</summary>
public sealed class CreateSnapshotCommandValidator : AbstractValidator<CreateSnapshotCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateSnapshotCommandValidator"/> class.</summary>
    public CreateSnapshotCommandValidator()
    {
        _ = RuleFor(c => c.SourceType)
            .Must(t => t is not null && BiVocabulary.ResourceTypes.Contains(t, StringComparer.Ordinal))
            .WithMessage("The selected source type is invalid.")
            .OverridePropertyName("source_type");
        _ = RuleFor(c => c.SourceId).NotEmpty().OverridePropertyName("source_id");
    }
}
