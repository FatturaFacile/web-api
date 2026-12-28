// <copyright file="FiscalDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>The kinds of fiscal document.</summary>
public static class FiscalDocumentTypes
{
    /// <summary>A sale.</summary>
    public const string SaleReceipt = "SaleReceipt";

    /// <summary>A void (Annullo).</summary>
    public const string VoidReceipt = "VoidReceipt";

    /// <summary>A return (Reso).</summary>
    public const string ReturnReceipt = "ReturnReceipt";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [SaleReceipt, VoidReceipt, ReturnReceipt];
}
