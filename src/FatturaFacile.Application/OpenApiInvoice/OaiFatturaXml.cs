// <copyright file="OaiFatturaXml.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a FatturaPA XML, whatever its namespace. Documents declaring a DOCTYPE or entities are refused.</summary>
public static class OaiFatturaXml
{
    private const string General = "DatiGeneraliDocumento";
    private const string GeneralAlternative = "DatiGeneraleDocumento";
    private const string Issuer = "CedentePrestatore";
    private const string Name = "Denominazione";

    /// <summary>Reads the header facts.</summary>
    /// <param name="xml">The document.</param>
    /// <returns>The facts.</returns>
    /// <exception cref="OaiException">The text is not an acceptable FatturaPA document (422).</exception>
    public static OaiFatturaFacts Inspect(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        if (xml.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase) || xml.Contains("<!ENTITY", StringComparison.OrdinalIgnoreCase))
        {
            throw OaiErrors.XmlForbiddenDoctype();
        }

        var root = Parse(xml);
        if (!string.Equals(root.Name.LocalName, "FatturaElettronica", StringComparison.Ordinal))
        {
            throw OaiErrors.XmlNotFattura();
        }

        var vat = First(Under(root, Issuer, "IdFiscaleIVA"), "IdCodice");
        var country = First(Under(root, Issuer, "IdFiscaleIVA"), "IdPaese");
        var general = Elements(root, General).Concat(Elements(root, GeneralAlternative)).ToList();
        var total = First(general, "ImportoTotaleDocumento");
        return new OaiFatturaFacts(
            First(general, "TipoDocumento"),
            First(general, "Numero"),
            First(general, "Data"),
            First(general, "Divisa"),
            decimal.TryParse(total, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) ? amount : null,
            vat is null ? null : (country ?? "IT") + vat,
            First(Elements(root, Issuer), Name),
            First(Elements(root, "CessionarioCommittente"), Name),
            First(Elements(root, "DatiTrasmissione"), "CodiceDestinatario"));
    }

    private static XElement Parse(string xml)
    {
        try
        {
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null });
            return XDocument.Load(reader).Root ?? throw OaiErrors.XmlNotWellFormed();
        }
        catch (XmlException)
        {
            throw OaiErrors.XmlNotWellFormed();
        }
    }

    private static IEnumerable<XElement> Elements(XElement root, string name) =>
        root.Descendants().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static IEnumerable<XElement> Under(XElement root, string parent, string name) => Elements(root, parent).SelectMany(e => Elements(e, name));

    private static string? First(IEnumerable<XElement> parents, string name) =>
        parents.SelectMany(p => Elements(p, name)).Select(e => e.Value.Trim()).FirstOrDefault(v => v.Length > 0);
}
