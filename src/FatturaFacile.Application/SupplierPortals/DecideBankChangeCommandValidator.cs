// <copyright file="DecideBankChangeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="DecideBankChangeCommand"/>.</summary>
public sealed class DecideBankChangeCommandValidator : AbstractValidator<DecideBankChangeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="DecideBankChangeCommandValidator"/> class.</summary>
    public DecideBankChangeCommandValidator()
    {
        _ = RuleFor(c => c.Text).NotEmpty().When(c => string.Equals(c.Action, "verify-callback", StringComparison.Ordinal) || string.Equals(c.Action, "reject", StringComparison.Ordinal));
        _ = RuleFor(c => c.Text).MaximumLength(2000);
    }
}
