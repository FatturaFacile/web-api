// <copyright file="ImportedSdiInvoiceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// The summary the deprecated import endpoint returns for a FatturaPA file: its first document.
/// </summary>
/// <param name="Id">The first document of the file.</param>
/// <param name="InvoiceNumber">The number the supplier gave the document.</param>
/// <param name="Date">The document date.</param>
/// <param name="TotalAmount">The total including VAT.</param>
/// <param name="Supplier">The company name of the supplier.</param>
/// <param name="Duplicate">Whether every document of the file had been received before.</param>
/// <param name="Documents">The number of documents in the file.</param>
public sealed record ImportedSdiInvoiceDto(
    Guid Id,
    string InvoiceNumber,
    DateOnly Date,
    [property: FixedScaleDecimal(2)] decimal TotalAmount,
    string? Supplier,
    bool Duplicate,
    int Documents);
