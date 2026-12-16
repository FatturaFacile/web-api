// <copyright file="ReverseFxRevaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Validates the reversal of a revaluation.</summary>
public sealed class ReverseFxRevaluationCommandValidator : AbstractValidator<ReverseFxRevaluationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ReverseFxRevaluationCommandValidator"/> class.</summary>
    public ReverseFxRevaluationCommandValidator()
    {
        _ = RuleFor(c => c.Id).NotEmpty().WithMessage("The revaluation is required.");
    }
}
