// <copyright file="RunFxRevaluationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Ledger.FxRevaluations;

/// <summary>
/// Validates <see cref="RunFxRevaluationCommand"/> (Laravel "StoreFxRevaluationRequest").
/// </summary>
public sealed class RunFxRevaluationCommandValidator : AbstractValidator<RunFxRevaluationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunFxRevaluationCommandValidator"/> class.
    /// </summary>
    public RunFxRevaluationCommandValidator()
    {
        _ = RuleFor(c => c.RevaluationDate)
            .NotNull()
            .WithMessage("The revaluation date field is required.")
            .OverridePropertyName("revaluation_date");
        _ = When(c => c.Currency is not null, () =>
            RuleFor(c => c.Currency)
                .Cascade(CascadeMode.Stop)
                .Length(3)
                .WithMessage("The currency field must be 3 characters.")
                .Must(value => value.All(char.IsAsciiLetter))
                .WithMessage("The currency field must only contain letters.")
                .OverridePropertyName("currency"));
    }
}
