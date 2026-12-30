// <copyright file="ListSharesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Checks the resource whose shares are listed.</summary>
public sealed class ListSharesQueryValidator : AbstractValidator<ListSharesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListSharesQueryValidator"/> class.</summary>
    public ListSharesQueryValidator()
    {
        _ = RuleFor(q => q.ResourceType)
            .NotEmpty()
            .Must(v => v is null || BiVocabulary.ResourceTypes.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected resource type is invalid.")
            .OverridePropertyName("resource_type");
        _ = RuleFor(q => q.ResourceId).NotEmpty().OverridePropertyName("resource_id");
    }
}
