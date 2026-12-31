// <copyright file="SimulateOaiSupplierInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Validates <see cref="SimulateOaiSupplierInvoiceCommand"/>.</summary>
public sealed class SimulateOaiSupplierInvoiceCommandValidator : AbstractValidator<SimulateOaiSupplierInvoiceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateOaiSupplierInvoiceCommandValidator"/> class.</summary>
    public SimulateOaiSupplierInvoiceCommandValidator()
    {
        _ = RuleFor(c => c.FiscalId).NotEmpty().MaximumLength(40);
        _ = RuleFor(c => c.Invoice).MaximumLength(5_000_000);
    }
}
