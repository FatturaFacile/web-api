// <copyright file="PayableSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Where a supplier open item comes from.
/// </summary>
public static class PayableSources
{
    /// <summary>An electronic (FatturaPA) supplier invoice.</summary>
    public const string ElectronicXml = "electronic_xml";

    /// <summary>A scanned Swiss QR-bill.</summary>
    public const string SwissQr = "swiss_qr";

    /// <summary>A manual accrual or bank statement entry.</summary>
    public const string Manual = "manual";
}
