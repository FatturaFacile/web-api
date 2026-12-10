// <copyright file="ReceiptParseResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Receipts;

/// <summary>
/// The expense fields read from the text of a receipt.
/// </summary>
/// <param name="Vendor">The vendor, from the first lines of the receipt.</param>
/// <param name="Date">The date of the receipt, as "yyyy-MM-dd".</param>
/// <param name="Total">The total amount.</param>
/// <param name="Currency">"CHF" for Swiss receipts, "EUR" otherwise.</param>
/// <param name="VatAmount">The VAT amount.</param>
/// <param name="VatRate">The VAT rate, in percent.</param>
/// <param name="VatNumber">The VAT number of the vendor.</param>
/// <param name="Confidence">The share of vendor, date, total and VAT number that was found, from 0 to 1.</param>
public sealed record ReceiptParseResult(
    string? Vendor,
    string? Date,
    decimal? Total,
    string Currency,
    decimal? VatAmount,
    decimal? VatRate,
    string? VatNumber,
    decimal Confidence);
