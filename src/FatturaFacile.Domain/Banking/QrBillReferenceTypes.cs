// <copyright file="QrBillReferenceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Banking;

/// <summary>
/// The payment reference types of a Swiss QR-bill.
/// </summary>
public static class QrBillReferenceTypes
{
    /// <summary>
    /// The QR reference (27 digits), paid to a QR-IBAN.
    /// </summary>
    public const string QrReference = "QRR";

    /// <summary>
    /// The ISO 11649 creditor reference, paid to a regular IBAN.
    /// </summary>
    public const string CreditorReference = "SCOR";

    /// <summary>
    /// No reference.
    /// </summary>
    public const string None = "NON";

    /// <summary>
    /// Gets the three reference types.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [QrReference, CreditorReference, None];
}
