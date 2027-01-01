// <copyright file="VerifySupplierLoginCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="VerifySupplierLoginCommand"/>.</summary>
public sealed class VerifySupplierLoginCommandValidator : AbstractValidator<VerifySupplierLoginCommand>
{
    /// <summary>Initializes a new instance of the <see cref="VerifySupplierLoginCommandValidator"/> class.</summary>
    public VerifySupplierLoginCommandValidator()
    {
        _ = RuleFor(c => c.Email).NotEmpty().MaximumLength(255).When(c => string.IsNullOrEmpty(c.Token));
        _ = RuleFor(c => c.Code).NotEmpty().MaximumLength(10).When(c => string.IsNullOrEmpty(c.Token));
        _ = RuleFor(c => c.Token).MaximumLength(128);
    }
}
