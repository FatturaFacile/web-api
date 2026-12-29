// <copyright file="CalculateLetterQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Tools.Letters;

/// <summary>Validates <see cref="CalculateLetterQuery"/>.</summary>
public sealed class CalculateLetterQueryValidator : AbstractValidator<CalculateLetterQuery>
{
    /// <summary>Initializes a new instance of the <see cref="CalculateLetterQueryValidator"/> class.</summary>
    public CalculateLetterQueryValidator()
    {
        _ = RuleFor(q => q.Input).SetValidator(new LetterInputValidator()).OverridePropertyName("letter");
    }
}
