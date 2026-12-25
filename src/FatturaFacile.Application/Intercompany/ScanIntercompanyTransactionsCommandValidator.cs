// <copyright file="ScanIntercompanyTransactionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Validates <see cref="ScanIntercompanyTransactionsCommand"/>.
/// </summary>
public sealed class ScanIntercompanyTransactionsCommandValidator : AbstractValidator<ScanIntercompanyTransactionsCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ScanIntercompanyTransactionsCommandValidator"/> class.
    /// </summary>
    public ScanIntercompanyTransactionsCommandValidator()
    {
        _ = RuleFor(c => c.To)
            .Must((c, v) => v is null || c.From is null || v >= c.From).WithMessage("The to field must be a date after or equal to from.")
            .OverridePropertyName("to");
    }
}
