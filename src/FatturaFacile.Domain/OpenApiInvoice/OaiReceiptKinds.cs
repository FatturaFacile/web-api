// <copyright file="OaiReceiptKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OpenApiInvoice;

/// <summary>Italian receipts (IT-receipts) and e-receipts (IT-e-receipts).</summary>
public static class OaiReceiptKinds
{
    /// <summary>A receipt.</summary>
    public const string Receipt = "receipt";

    /// <summary>An e-receipt.</summary>
    public const string EReceipt = "e_receipt";

    /// <summary>Gets the kind of a URL segment.</summary>
    /// <param name="segment">"receipt" or "e-receipt".</param>
    /// <returns>The kind, or <see langword="null"/> for another segment.</returns>
    public static string? FromSegment(string? segment) => segment switch
    {
        "receipt" => Receipt,
        "e-receipt" => EReceipt,
        _ => null,
    };

    /// <summary>Gets the URL segment of a kind.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The segment.</returns>
    public static string Segment(string kind) => string.Equals(kind, EReceipt, StringComparison.Ordinal) ? "e-receipt" : "receipt";
}
