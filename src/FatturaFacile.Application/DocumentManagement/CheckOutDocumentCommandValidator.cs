// <copyright file="CheckOutDocumentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Validates <see cref="CheckOutDocumentCommand"/>.</summary>
public sealed class CheckOutDocumentCommandValidator : AbstractValidator<CheckOutDocumentCommand>
{
    /// <summary>The shortest lock, in minutes.</summary>
    public const int MinMinutes = 5;

    /// <summary>The longest lock, in minutes: a week.</summary>
    public const int MaxMinutes = 10080;

    /// <summary>Initializes a new instance of the <see cref="CheckOutDocumentCommandValidator"/> class.</summary>
    public CheckOutDocumentCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            DmsUploadRules.MaxLength(command.Note, "note", 500, context);
            if (command.ExpiresInMinutes is < MinMinutes)
            {
                context.AddFailure("expires_in_minutes", "The expires in minutes field must be at least 5.");
            }
            else if (command.ExpiresInMinutes is > MaxMinutes)
            {
                context.AddFailure("expires_in_minutes", "The expires in minutes field must not be greater than 10080.");
            }
        });
    }
}
