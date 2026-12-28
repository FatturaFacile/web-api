// <copyright file="PosReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>What a client prints for an order; no label text is included.</summary>
/// <param name="OrderNumber">The number.</param>
/// <param name="IssuedAt">When the sale was made.</param>
/// <param name="Status">The status.</param>
/// <param name="Terminal">The till.</param>
/// <param name="Cashier">The cashier.</param>
/// <param name="Customer">The customer.</param>
/// <param name="Lines">The lines.</param>
/// <param name="VatBreakdown">The totals by VAT rate.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Rounding">The cash rounding.</param>
/// <param name="Payments">The payments.</param>
/// <param name="ChangeGiven">The change.</param>
/// <param name="Document">The document.</param>
/// <param name="QrBillUrl">The Swiss QR-bill, when asked for.</param>
public sealed record PosReceiptDto(
    string? OrderNumber,
    DateTime? IssuedAt,
    string Status,
    PosReceiptTerminalDto Terminal,
    PosCashierDto Cashier,
    PosCustomerDto? Customer,
    IReadOnlyList<PosOrderLineDto> Lines,
    IReadOnlyList<PosVatTotalDto> VatBreakdown,
    PosReceiptTotalsDto Totals,
    decimal Rounding,
    IReadOnlyList<PosPaymentDto> Payments,
    decimal ChangeGiven,
    PosReceiptDocumentDto Document,
    string? QrBillUrl);
