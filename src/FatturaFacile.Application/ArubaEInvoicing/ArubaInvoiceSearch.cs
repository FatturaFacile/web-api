// <copyright file="ArubaInvoiceSearch.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The filters of a search of the invoices kept by Aruba.</summary>
/// <param name="Direction">The direction: "in" received or "out" issued.</param>
/// <param name="CreationStartDate">The first day of creation.</param>
/// <param name="CreationEndDate">The last day of creation.</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="Size">The size of a page.</param>
/// <param name="SenderCountry">The country of the sender.</param>
/// <param name="SenderVatCode">The VAT number of the sender.</param>
/// <param name="SenderFiscalCode">The fiscal code of the sender.</param>
/// <param name="ReceiverCountry">The country of the receiver.</param>
/// <param name="ReceiverVatCode">The VAT number of the receiver.</param>
/// <param name="ReceiverFiscalCode">The fiscal code of the receiver.</param>
/// <param name="Status">The state of the invoice.</param>
/// <param name="DocumentType">The type of the document.</param>
/// <param name="ModifiedStartDate">The first day of the last change.</param>
/// <param name="ModifiedEndDate">The last day of the last change.</param>
public sealed record ArubaInvoiceSearch(
    string Direction,
    DateOnly? CreationStartDate,
    DateOnly? CreationEndDate,
    int? Page,
    int? Size,
    string? SenderCountry,
    string? SenderVatCode,
    string? SenderFiscalCode,
    string? ReceiverCountry,
    string? ReceiverVatCode,
    string? ReceiverFiscalCode,
    string? Status,
    string? DocumentType,
    DateOnly? ModifiedStartDate,
    DateOnly? ModifiedEndDate);
