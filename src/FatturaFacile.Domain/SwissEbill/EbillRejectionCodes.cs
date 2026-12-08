// <copyright file="EbillRejectionCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// The standard reasons a debtor gives when rejecting an eBill.
/// </summary>
public static class EbillRejectionCodes
{
    /// <summary>Any other reason.</summary>
    public const string Other = "OTHER";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } =
    [
        "AMOUNT_MISMATCH", "NOT_ORDERED", "DUPLICATE", "WRONG_RECIPIENT", "PO_REFERENCE_MISSING", "VAT_ERROR",
        "DELIVERY_NOT_RECEIVED", "ALREADY_PAID", "DOCUMENT_UNREADABLE", Other,
    ];

    /// <summary>
    /// Reads the code of a gateway.
    /// </summary>
    /// <param name="code">The code of the gateway.</param>
    /// <returns>The matching code, or <see cref="Other"/>.</returns>
    public static string FromGateway(string? code)
    {
        var trimmed = code?.Trim() ?? string.Empty;
        return All.FirstOrDefault(known => string.Equals(known, trimmed, StringComparison.OrdinalIgnoreCase)) ?? Other;
    }
}
