// <copyright file="ListTagsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="ListTagsQuery"/>.</summary>
public sealed class ListTagsQueryValidator : AbstractValidator<ListTagsQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTagsQueryValidator"/> class.</summary>
    public ListTagsQueryValidator()
    {
        _ = RuleFor(q => q.Term).MaximumLength(CollabTag.NameMaxLength).OverridePropertyName("q");
    }
}
