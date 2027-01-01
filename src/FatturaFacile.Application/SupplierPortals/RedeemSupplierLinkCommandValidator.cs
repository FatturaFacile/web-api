// <copyright file="RedeemSupplierLinkCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="RedeemSupplierLinkCommand"/>.</summary>
public sealed class RedeemSupplierLinkCommandValidator : AbstractValidator<RedeemSupplierLinkCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RedeemSupplierLinkCommandValidator"/> class.</summary>
    public RedeemSupplierLinkCommandValidator()
    {
        _ = RuleFor(c => c.Token).NotEmpty().Length(32, 128);
    }
}
