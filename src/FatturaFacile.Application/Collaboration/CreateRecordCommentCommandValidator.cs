// <copyright file="CreateRecordCommentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Collaboration;

/// <summary>Validates <see cref="CreateRecordCommentCommand"/>.</summary>
public sealed class CreateRecordCommentCommandValidator : AbstractValidator<CreateRecordCommentCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateRecordCommentCommandValidator"/> class.</summary>
    public CreateRecordCommentCommandValidator()
    {
        _ = RuleFor(c => c.Input).SetValidator(new CollabCommentInputValidator()).OverridePropertyName(string.Empty);
    }
}
