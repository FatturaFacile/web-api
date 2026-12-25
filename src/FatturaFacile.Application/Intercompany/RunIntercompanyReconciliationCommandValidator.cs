// <copyright file="RunIntercompanyReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="RunIntercompanyReconciliationCommand"/>.
/// </summary>
public sealed class RunIntercompanyReconciliationCommandValidator : AbstractValidator<RunIntercompanyReconciliationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RunIntercompanyReconciliationCommandValidator"/> class.
    /// </summary>
    public RunIntercompanyReconciliationCommandValidator()
    {
        _ = RuleFor(c => c.AsOfDate)
            .NotNull().WithMessage("The as of date field is required.")
            .OverridePropertyName("as_of_date");
    }
}
