// <copyright file="QrBillScanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// What the scan endpoint returns for a Swiss QR-bill.
/// </summary>
/// <param name="Id">The received document the bill is recorded as.</param>
/// <param name="Creditor">The name of the creditor.</param>
/// <param name="QrIban">The creditor account.</param>
/// <param name="IsQrIban">Whether the account is a QR-IBAN.</param>
/// <param name="ReferenceType">The payment reference type.</param>
/// <param name="Reference">The payment reference (empty when there is none).</param>
/// <param name="ScorReference">The payment reference, again (kept for the clients that read this name).</param>
/// <param name="Amount">The amount of the bill (zero when it is open).</param>
/// <param name="Currency">The currency.</param>
/// <param name="Duplicate">Whether the bill had been recorded before.</param>
public sealed record QrBillScanDto(
    Guid Id,
    string Creditor,
    string QrIban,
    bool IsQrIban,
    string ReferenceType,
    string Reference,
    string ScorReference,
    decimal Amount,
    string Currency,
    bool Duplicate);
