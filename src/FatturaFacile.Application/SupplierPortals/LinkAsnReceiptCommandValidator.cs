// <copyright file="LinkAsnReceiptCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Validates <see cref="LinkAsnReceiptCommand"/>.
/// </summary>
public sealed class LinkAsnReceiptCommandValidator : AbstractValidator<LinkAsnReceiptCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LinkAsnReceiptCommandValidator"/> class.</summary>
    public LinkAsnReceiptCommandValidator()
    {
        _ = RuleFor(c => c.PurchaseReceiptId).NotEmpty();
    }
}
