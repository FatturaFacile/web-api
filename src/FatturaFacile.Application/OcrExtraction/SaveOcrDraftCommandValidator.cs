// <copyright file="SaveOcrDraftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Validates <see cref="SaveOcrDraftCommand"/>.</summary>
public sealed class SaveOcrDraftCommandValidator : AbstractValidator<SaveOcrDraftCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveOcrDraftCommandValidator"/> class.</summary>
    public SaveOcrDraftCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) => OcrReviewedRules.Check(command.Document, context));
    }
}
