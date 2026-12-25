// <copyright file="ConfirmIntercompanyTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="ConfirmIntercompanyTransactionCommand"/>.
/// </summary>
public sealed class ConfirmIntercompanyTransactionCommandValidator : AbstractValidator<ConfirmIntercompanyTransactionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfirmIntercompanyTransactionCommandValidator"/> class.
    /// </summary>
    public ConfirmIntercompanyTransactionCommandValidator()
    {
        _ = RuleFor(c => c.ExpectedVersion)
            .Must(v => v is null or >= 1).WithMessage("The expected version field must be at least 1.")
            .OverridePropertyName("expected_version");
    }
}
