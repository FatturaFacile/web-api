// <copyright file="VerifyStatutoryArtifactCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Validates <see cref="VerifyStatutoryArtifactCommand"/>.</summary>
public sealed class VerifyStatutoryArtifactCommandValidator : AbstractValidator<VerifyStatutoryArtifactCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifyStatutoryArtifactCommandValidator"/> class.</summary>
    public VerifyStatutoryArtifactCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty().OverridePropertyName("id").WithMessage("The id field is required.");
        _ = RuleFor(c => c.ArtifactId).NotEmpty().OverridePropertyName("artifact_id").WithMessage("The artifact id field is required.");
    }
}
