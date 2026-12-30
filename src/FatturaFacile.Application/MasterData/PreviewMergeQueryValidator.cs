// <copyright file="PreviewMergeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.MasterData;

/// <summary>Validates <see cref="PreviewMergeQuery"/>.</summary>
public sealed class PreviewMergeQueryValidator : AbstractValidator<PreviewMergeQuery>
{
    /// <summary>Initializes a new instance of the <see cref="PreviewMergeQueryValidator"/> class.</summary>
    public PreviewMergeQueryValidator()
    {
        _ = RuleFor(q => q.PartnerIds)
            .Must(ids => ids.Count is >= 2 and <= 6 && new HashSet<Guid>(ids).Count == ids.Count)
            .OverridePropertyName("partner_ids")
            .WithMessage("Between 2 and 6 distinct partners are required.");
    }
}
