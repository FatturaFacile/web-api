// <copyright file="SaveShareCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks a share.</summary>
public sealed class SaveShareCommandValidator : AbstractValidator<SaveShareCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveShareCommandValidator"/> class.</summary>
    public SaveShareCommandValidator()
    {
        _ = RuleFor(c => c.ResourceType)
            .NotEmpty()
            .Must(v => v is null || BiVocabulary.ResourceTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected resource type is invalid.")
            .OverridePropertyName("resource_type");
        _ = RuleFor(c => c.ResourceId).NotEmpty().OverridePropertyName("resource_id");
        _ = RuleFor(c => c.UserId).NotEmpty().OverridePropertyName("user_id");
        _ = RuleFor(c => c.Permission)
            .NotEmpty()
            .Must(v => v is null || BiVocabulary.Permissions.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected permission is invalid.")
            .OverridePropertyName("permission");
    }
}
