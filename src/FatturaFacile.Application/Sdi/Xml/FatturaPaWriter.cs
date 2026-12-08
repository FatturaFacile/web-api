// <copyright file="FatturaPaWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml.Linq;

namespace FatturaFacile.Application.Sdi.Xml;

/// <summary>
/// Builds the FatturaPA file (schema v1.2.3) of a sales invoice. It never fills in missing master data.
/// </summary>
public static class FatturaPaWriter
{
    private static readonly XNamespace FatturaPa = Uri.UriSchemeHttp + Uri.SchemeDelimiter + "ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2";
    private static readonly XNamespace Signature = "http://www.w3.org/2000/09/xmldsig#";
    private static readonly XNamespace Instance = "http://www.w3.org/2001/XMLSchema-instance";

    /// <summary>
    /// Builds the file.
    /// </summary>
    /// <param name="source">The source.</param>
    /// <param name="progressive">The ProgressivoInvio, derived from the invoice number when <see langword="null"/>.</param>
    /// <returns>The XML.</returns>
    /// <exception cref="Exceptions.RequestValidationException">A mandatory datum is missing.</exception>
    public static string Build(FatturaPaSource source, string? progressive = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        var root = new XElement(
            FatturaPa + "FatturaElettronica",
            new XAttribute(XNamespace.Xmlns + "ds", Signature),
            new XAttribute(XNamespace.Xmlns + "p", FatturaPa),
            new XAttribute(XNamespace.Xmlns + "xsi", Instance),
            new XAttribute("versione", source.TransmissionFormat),
            FatturaPaPartyWriter.Header(source, progressive),
            FatturaPaBodyWriter.Body(source));

        return "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n" + root + "\n";
    }
}
