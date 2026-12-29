// <copyright file="BillingTools.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Billing;

/// <summary>The tools that draft a document with priced lines; their identifier tells the two apart.</summary>
public static class BillingTools
{
    /// <summary>Tells whether a tool prints a QR-bill: the invoice does, the quote does not.</summary>
    /// <param name="tool">The tool.</param>
    /// <returns>Whether it is the invoice.</returns>
    public static bool IsInvoice(string tool) => string.Equals(tool, ToolIds.QrInvoice, StringComparison.Ordinal);

    /// <summary>Tells whether a tool drafts priced documents.</summary>
    /// <param name="tool">The tool.</param>
    /// <returns>Whether it is the invoice or the quote.</returns>
    public static bool IsKnown(string tool) => IsInvoice(tool) || string.Equals(tool, ToolIds.Quote, StringComparison.Ordinal);
}
