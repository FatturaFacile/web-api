// <copyright file="InvoiceQrBillSlipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Sales.QrBills;

/// <summary>
/// The Swiss QR-bill of an invoice.
/// </summary>
/// <param name="Payload">The SPC payload.</param>
/// <param name="Svg">The QR code as SVG.</param>
/// <param name="Png">The QR code as a PNG data URI.</param>
/// <param name="ReferenceType">QRR, SCOR or NON.</param>
/// <param name="Reference">The reference, <see langword="null"/> for NON.</param>
/// <param name="Iban">The account.</param>
/// <param name="Currency">CHF or EUR.</param>
/// <param name="Amount">The amount to pay.</param>
/// <param name="FormattedIban">The account in blocks.</param>
/// <param name="FormattedReference">The reference in blocks.</param>
/// <param name="FormattedAmount">The amount with thousands separators.</param>
/// <param name="CreditorLines">Name, street and place of the creditor.</param>
/// <param name="DebtorLines">Name, street and place of the debtor, when printed.</param>
/// <param name="Message">The additional information.</param>
public sealed record InvoiceQrBillSlipDto(
    string Payload,
    string Svg,
    string Png,
    string ReferenceType,
    string? Reference,
    string Iban,
    string Currency,
    decimal Amount,
    string FormattedIban,
    string? FormattedReference,
    string FormattedAmount,
    IReadOnlyList<string> CreditorLines,
    IReadOnlyList<string>? DebtorLines,
    string? Message)
{
    /// <summary>
    /// Gets the name of the downloaded SVG.
    /// </summary>
    [JsonIgnore]
    public string FileName { get; init; } = string.Empty;
}
