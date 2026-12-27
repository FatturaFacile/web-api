// <copyright file="ListMentionableUsersQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="ListMentionableUsersQuery"/>.</summary>
public sealed class ListMentionableUsersQueryValidator : AbstractValidator<ListMentionableUsersQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListMentionableUsersQueryValidator"/> class.</summary>
    public ListMentionableUsersQueryValidator()
    {
        _ = RuleFor(q => q.Term).MaximumLength(100).OverridePropertyName("q");
    }
}
