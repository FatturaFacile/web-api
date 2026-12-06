// <copyright file="ImportSdiPassiveInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Validates <see cref="ImportSdiPassiveInvoiceCommand"/> with the inline rules of Laravel "PurchasesController::importSdi":
/// the "xml_file" is an ".xml" or ".txt" file of at most 10240 kilobytes.
/// </summary>
public sealed class ImportSdiPassiveInvoiceCommandValidator : PassiveInvoiceFileValidator<ImportSdiPassiveInvoiceCommand>
{
    private static readonly string[] Extensions = [".xml", ".txt"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ImportSdiPassiveInvoiceCommandValidator"/> class.
    /// </summary>
    public ImportSdiPassiveInvoiceCommandValidator()
        : base(c => c.Content, c => c.FileName, "xml_file", Extensions)
    {
    }
}
