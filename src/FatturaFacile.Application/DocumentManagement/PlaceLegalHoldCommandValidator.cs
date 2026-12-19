// <copyright file="PlaceLegalHoldCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks <see cref="PlaceLegalHoldCommand"/>.</summary>
public sealed class PlaceLegalHoldCommandValidator : AbstractValidator<PlaceLegalHoldCommand>
{
    /// <summary>Initializes a new instance of the <see cref="PlaceLegalHoldCommandValidator"/> class.</summary>
    public PlaceLegalHoldCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else
            {
                DmsUploadRules.MaxLength(command.Reason, "reason", 500, context);
            }
        });
    }
}
