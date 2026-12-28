// <copyright file="InvoiceRetailSaleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The rules of the invoice of a till sale.</summary>
public sealed class InvoiceRetailSaleCommandValidator : AbstractValidator<InvoiceRetailSaleCommand>
{
    /// <summary>Initializes a new instance of the <see cref="InvoiceRetailSaleCommandValidator"/> class.</summary>
    public InvoiceRetailSaleCommandValidator()
    {
        _ = RuleFor(c => c.ContactId).NotEmpty().OverridePropertyName("contact_id");
        _ = RuleFor(c => c.Simplified).NotEqual(toCompare: true).OverridePropertyName("simplified");
    }
}
