// <copyright file="ReopenIntercompanyRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="ReopenIntercompanyRunCommand"/>.
/// </summary>
public sealed class ReopenIntercompanyRunCommandValidator : AbstractValidator<ReopenIntercompanyRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReopenIntercompanyRunCommandValidator"/> class.
    /// </summary>
    public ReopenIntercompanyRunCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 10 and <= 500).WithMessage("The reason field must be between 10 and 500 characters.")
            .OverridePropertyName("reason");
        _ = RuleFor(c => c.ExpectedVersion)
            .Must(v => v is not null).WithMessage("The expected version field is required.")
            .Must(v => v is null or >= 1).WithMessage("The expected version field must be at least 1.")
            .OverridePropertyName("expected_version");
    }
}
