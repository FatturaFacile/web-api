// <copyright file="FatturaPaDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// One document ("FatturaElettronicaBody") of a received FatturaPA file.
/// </summary>
/// <param name="DocumentType">The FatturaPA document type (TD01, TD04 and so on).</param>
/// <param name="Currency">The ISO 4217 currency.</param>
/// <param name="Date">The document date.</param>
/// <param name="Number">The number the supplier gave the document.</param>
/// <param name="Total">The total including VAT.</param>
/// <param name="Net">The taxable total.</param>
/// <param name="Tax">The total VAT.</param>
/// <param name="SplitPaymentTax">The VAT paid under split payment.</param>
/// <param name="DueDate">The payment due date, or <see langword="null"/>.</param>
/// <param name="Withholdings">The withholding tax blocks.</param>
/// <param name="StampDuty">The stamp duty.</param>
/// <param name="Lines">The lines.</param>
public sealed record FatturaPaDocument(
    string DocumentType,
    string Currency,
    DateOnly Date,
    string Number,
    decimal Total,
    decimal Net,
    decimal Tax,
    decimal SplitPaymentTax,
    DateOnly? DueDate,
    IReadOnlyList<FatturaPaWithholding> Withholdings,
    decimal StampDuty,
    IReadOnlyList<FatturaPaLine> Lines);
