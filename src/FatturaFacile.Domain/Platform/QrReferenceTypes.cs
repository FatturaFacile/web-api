// <copyright file="QrReferenceTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>
/// The payment reference types of a Swiss QR-bill: QR reference, structured creditor reference or none.
/// </summary>
public static class QrReferenceTypes
{
    /// <summary>
    /// QR reference (default).
    /// </summary>
    public const string Qrr = "QRR";

    /// <summary>
    /// Structured creditor reference (ISO 11649).
    /// </summary>
    public const string Scor = "SCOR";

    /// <summary>
    /// No reference.
    /// </summary>
    public const string None = "NON";

    /// <summary>
    /// Gets the supported types.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Qrr, Scor, None];

    /// <summary>
    /// Determines whether a type is supported (case-sensitive).
    /// </summary>
    /// <param name="type">The type.</param>
    /// <returns><see langword="true"/> for "QRR", "SCOR" and "NON".</returns>
    public static bool IsValid(string? type) => type is not null && All.Contains(type, StringComparer.Ordinal);
}
