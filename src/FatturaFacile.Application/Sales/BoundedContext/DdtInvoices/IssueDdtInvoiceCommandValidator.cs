// <copyright file="IssueDdtInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;

/// <summary>
/// Validates <see cref="IssueDdtInvoiceCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class IssueDdtInvoiceCommandValidator : AbstractValidator<IssueDdtInvoiceCommand>
{
    private static readonly string[] DocumentKindValues = ["ddt_it", "lieferschein_ch", "immediate_invoice", "deferred_summary_invoice", "credit_note", "debit_note"];

    /// <summary>
    /// Initializes a new instance of the <see cref="IssueDdtInvoiceCommandValidator"/> class.
    /// </summary>
    public IssueDdtInvoiceCommandValidator()
    {
        this.RequiredChoice(c => c.DocumentKind.Value, "document_kind", DocumentKindValues);
        this.OptionalText(c => c.DocumentNumber.Value, "document_number", 40);
        this.TextItems(c => c.GroupedDdtNumbers.Value, "grouped_ddt_numbers", 40);
        this.OptionalText(c => c.DropShipSupplierName.Value, "drop_ship_supplier_name", 160);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalNumber(c => c.TotalNet.Value, "total_net", min: 0m, max: null);
        this.OptionalNumber(c => c.TotalTax.Value, "total_tax", min: 0m, max: null);
        this.OptionalNumber(c => c.TaxRate.Value, "tax_rate", min: 0m, max: 100m);
    }
}
