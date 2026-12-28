// <copyright file="FiscalDriverProtocols.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>How a fiscal device or the fiscal cloud service is spoken to.</summary>
public static class FiscalDriverProtocols
{
    /// <summary>Epson fiscal XML over HTTP.</summary>
    public const string EpsonFiscalXml = "EpsonFiscalXml";

    /// <summary>Custom printers over TCP.</summary>
    public const string CustomProtocol = "CustomProtocol";

    /// <summary>RCH printers over TCP.</summary>
    public const string RchProtocol = "RchProtocol";

    /// <summary>The AdE cloud commercial document.</summary>
    public const string AdeCloud = "AdeCloudDocumentoCommerciale";

    /// <summary>Swiss ESC/POS receipt printers.</summary>
    public const string SwissEscPos = "SwissEscPos";

    /// <summary>Gets every driver.</summary>
    public static IReadOnlyList<string> All { get; } = [EpsonFiscalXml, CustomProtocol, RchProtocol, AdeCloud, SwissEscPos];

    /// <summary>The countries a driver serves.</summary>
    /// <param name="protocol">The driver.</param>
    /// <returns>The country codes.</returns>
    public static IReadOnlyList<string> CountriesOf(string protocol) =>
        string.Equals(protocol, SwissEscPos, StringComparison.Ordinal) ? ["CH"] : ["IT"];

    /// <summary>The format of the payload of a driver.</summary>
    /// <param name="protocol">The driver.</param>
    /// <returns>"xml", "json" or "escpos-base64".</returns>
    public static string PayloadFormatOf(string protocol) => protocol switch
    {
        AdeCloud => "json",
        SwissEscPos => "escpos-base64",
        _ => "xml",
    };
}
