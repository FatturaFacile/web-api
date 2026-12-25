// <copyright file="ReverseIntercompanyTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="ReverseIntercompanyTransactionCommand"/>.
/// </summary>
public sealed class ReverseIntercompanyTransactionCommandValidator : AbstractValidator<ReverseIntercompanyTransactionCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseIntercompanyTransactionCommandValidator"/> class.
    /// </summary>
    public ReverseIntercompanyTransactionCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 5 and <= 500).WithMessage("The reason field must be between 5 and 500 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.ExpectedVersion)
            .Must(v => v is null or >= 1).WithMessage("The expected version field must be at least 1.")
            .OverridePropertyName("expected_version");
    }
}
