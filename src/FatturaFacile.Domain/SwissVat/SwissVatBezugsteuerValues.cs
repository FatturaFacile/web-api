// <copyright file="SwissVatBezugsteuerValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The fields of a reverse-charge (Bezugsteuer) entry: the foreign supplier and invoice, the amounts in the invoice currency and
/// in Swiss francs, the tax and the way the entry was found.
/// </summary>
/// <param name="SourceDocumentType">The type of the document the entry was detected on, or <see langword="null"/> for a manual entry.</param>
/// <param name="SourceDocumentId">The document the entry was detected on.</param>
/// <param name="SupplierId">The supplier contact.</param>
/// <param name="SupplierName">The supplier name.</param>
/// <param name="SupplierCountry">The ISO 3166 alpha-2 code of the supplier country.</param>
/// <param name="SupplierVatNumber">The VAT number of the supplier.</param>
/// <param name="InvoiceNumber">The number of the invoice.</param>
/// <param name="InvoiceDate">The date of the invoice.</param>
/// <param name="ServiceCategory">The service category.</param>
/// <param name="Description">The description of the service.</param>
/// <param name="Currency">The ISO 4217 currency of the invoice.</param>
/// <param name="OriginalNetAmount">The net amount in the invoice currency.</param>
/// <param name="ExchangeRate">The exchange rate to Swiss francs.</param>
/// <param name="NetAmountChf">The net amount in Swiss francs.</param>
/// <param name="VatRatePercent">The reverse-charge rate.</param>
/// <param name="TaxAmountChf">The reverse-charge tax in Swiss francs.</param>
/// <param name="DeductibleInputTaxChf">The part of the tax that can be deducted as input tax.</param>
/// <param name="AfcBox">The box of the form the tax is reported in.</param>
/// <param name="DetectionSource">How the entry was found ("manual" or "auto").</param>
/// <param name="DetectionReason">Why the entry was found.</param>
public sealed record SwissVatBezugsteuerValues(
    string? SourceDocumentType,
    Guid? SourceDocumentId,
    Guid? SupplierId,
    string SupplierName,
    string SupplierCountry,
    string? SupplierVatNumber,
    string? InvoiceNumber,
    DateOnly InvoiceDate,
    string ServiceCategory,
    string Description,
    string Currency,
    decimal OriginalNetAmount,
    decimal ExchangeRate,
    decimal NetAmountChf,
    decimal VatRatePercent,
    decimal TaxAmountChf,
    decimal DeductibleInputTaxChf,
    string AfcBox,
    string DetectionSource,
    string? DetectionReason);
