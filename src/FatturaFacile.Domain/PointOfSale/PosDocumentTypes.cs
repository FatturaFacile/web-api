// <copyright file="PosDocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>The document a customer asks for at checkout.</summary>
public static class PosDocumentTypes
{
    /// <summary>The plain receipt.</summary>
    public const string Receipt = "receipt";

    /// <summary>The Italian electronic invoice.</summary>
    public const string FatturaPa = "fattura_pa";

    /// <summary>The Swiss invoice with QR-bill.</summary>
    public const string SwissQrBill = "swiss_qr_bill";

    /// <summary>The Italian commercial document.</summary>
    public const string CommercialDocument = "documento_commerciale";

    /// <summary>Gets every document type.</summary>
    public static IReadOnlyList<string> All { get; } = [Receipt, FatturaPa, SwissQrBill, CommercialDocument];

    /// <summary>Gets the only jurisdiction a document may be issued in, or null for any.</summary>
    /// <param name="documentType">The document type.</param>
    /// <returns>The jurisdiction.</returns>
    public static string? JurisdictionOf(string documentType) => documentType switch
    {
        FatturaPa or CommercialDocument => PosJurisdictions.Italy,
        SwissQrBill => PosJurisdictions.Switzerland,
        _ => null,
    };
}
