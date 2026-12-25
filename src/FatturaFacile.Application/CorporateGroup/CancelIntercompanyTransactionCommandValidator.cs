// <copyright file="CancelIntercompanyTransactionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Validates <see cref="CancelIntercompanyTransactionCommand"/>.</summary>
public sealed class CancelIntercompanyTransactionCommandValidator : AbstractValidator<CancelIntercompanyTransactionCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CancelIntercompanyTransactionCommandValidator"/> class.</summary>
    public CancelIntercompanyTransactionCommandValidator()
    {
        _ = RuleFor(c => c.Reason).MaximumLength(255);
    }
}
