// <copyright file="CollabCommentInputValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Collaboration;
using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="CollabCommentInput"/>.</summary>
public sealed class CollabCommentInputValidator : AbstractValidator<CollabCommentInput>
{
    private const int MaxMentions = 20;

    /// <summary>Initializes a new instance of the <see cref="CollabCommentInputValidator"/> class.</summary>
    public CollabCommentInputValidator()
    {
        _ = RuleFor(c => c.Body).NotEmpty().MaximumLength(CollabComment.BodyMaxLength).OverridePropertyName("body");
        _ = RuleFor(c => c.Mentions)
            .Must(ids => ids is null || ids.Count <= MaxMentions).WithMessage("At most 20 members can be mentioned.")
            .Must(ids => ids is null || ids.ToHashSet().Count == ids.Count).WithMessage("The mentions must be distinct.")
            .OverridePropertyName("mentions");
    }
}
