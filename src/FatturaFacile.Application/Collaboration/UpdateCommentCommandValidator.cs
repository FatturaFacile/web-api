// <copyright file="UpdateCommentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="UpdateCommentCommand"/>.</summary>
public sealed class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateCommentCommandValidator"/> class.</summary>
    public UpdateCommentCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new CollabCommentInputValidator()).OverridePropertyName(string.Empty);
    }
}
