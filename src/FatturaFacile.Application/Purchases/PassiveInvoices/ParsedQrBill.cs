// <copyright file="ParsedQrBill.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A Swiss QR-bill (SIX Swiss Payment Standards, SPC 0200) read from its text payload.
/// </summary>
/// <param name="Iban">The creditor account.</param>
/// <param name="IsQrIban">Whether the account is a QR-IBAN.</param>
/// <param name="CreditorName">The name of the creditor, or <see langword="null"/> when missing.</param>
/// <param name="CreditorCountry">The country of the creditor, or <see langword="null"/> when missing.</param>
/// <param name="Amount">The amount, or <see langword="null"/> when the bill leaves it open.</param>
/// <param name="Currency">The currency (CHF or EUR when valid).</param>
/// <param name="ReferenceType">The payment reference type (QRR, SCOR or NON).</param>
/// <param name="Reference">The payment reference, or <see langword="null"/>.</param>
/// <param name="Message">The unstructured message, or <see langword="null"/>.</param>
/// <param name="Errors">The violations of the standard; empty when the bill is valid.</param>
public sealed record ParsedQrBill(
    string Iban,
    bool IsQrIban,
    string? CreditorName,
    string? CreditorCountry,
    decimal? Amount,
    string Currency,
    string ReferenceType,
    string? Reference,
    string? Message,
    IReadOnlyList<string> Errors)
{
    /// <summary>
    /// Gets a value indicating whether the bill respects the standard.
    /// </summary>
    public bool Valid => Errors.Count == 0;
}
