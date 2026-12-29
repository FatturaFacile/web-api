// <copyright file="ExportLetterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Validates <see cref="ExportLetterQuery"/>.</summary>
public sealed class ExportLetterQueryValidator : AbstractValidator<ExportLetterQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ExportLetterQueryValidator"/> class.</summary>
    public ExportLetterQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new LetterInputValidator()).OverridePropertyName("letter");
    }
}
