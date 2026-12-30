// <copyright file="WriteOffIntercompanyItemCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="WriteOffIntercompanyItemCommand"/>.
/// </summary>
public sealed class WriteOffIntercompanyItemCommandValidator : AbstractValidator<WriteOffIntercompanyItemCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="WriteOffIntercompanyItemCommandValidator"/> class.
    /// </summary>
    public WriteOffIntercompanyItemCommandValidator()
    {
        _ = RuleFor(c => c.Reason)
            .Must(v => !string.IsNullOrWhiteSpace(v)).WithMessage("The reason field is required.")
            .Must(v => string.IsNullOrWhiteSpace(v) || v.Trim().Length is >= 5 and <= 500).WithMessage("The reason field must be between 5 and 500 characters.")
            .OverridePropertyName("reason");
    }
}
