// <copyright file="ArubaDownloadTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>The documents of an invoice that can be downloaded.</summary>
public static class ArubaDownloadTypes
{
    /// <summary>The FatturaPA XML file.</summary>
    public const string Xml = "xml";

    /// <summary>The ZIP file of the invoice with its notifications.</summary>
    public const string Zip = "zip";

    /// <summary>The proof of the digital preservation (PDD).</summary>
    public const string Pdd = "pdd";

    /// <summary>The readable form of the invoice.</summary>
    public const string Preview = "preview";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [Xml, Zip, Pdd, Preview];
}
