// <copyright file="RejectOcrExtractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="RejectOcrExtractionCommand"/>.</summary>
public sealed class RejectOcrExtractionCommandValidator : AbstractValidator<RejectOcrExtractionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectOcrExtractionCommandValidator"/> class.</summary>
    public RejectOcrExtractionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (string.IsNullOrWhiteSpace(command.Reason))
            {
                context.AddFailure("reason", "The reason field is required.");
            }
            else if (command.Reason.Length > 500)
            {
                context.AddFailure("reason", "The reason field must not be greater than 500 characters.");
            }
        });
    }
}
