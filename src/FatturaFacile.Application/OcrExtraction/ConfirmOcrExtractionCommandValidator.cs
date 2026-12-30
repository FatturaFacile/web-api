// <copyright file="ConfirmOcrExtractionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="ConfirmOcrExtractionCommand"/>.</summary>
public sealed class ConfirmOcrExtractionCommandValidator : AbstractValidator<ConfirmOcrExtractionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConfirmOcrExtractionCommandValidator"/> class.</summary>
    public ConfirmOcrExtractionCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            OcrReviewedRules.Check(command.Document, context);
            OcrReviewedRules.CheckTotals(command.Document?.Totals, context);
        });
    }
}
