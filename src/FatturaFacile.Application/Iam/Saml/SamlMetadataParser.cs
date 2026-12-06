// <copyright file="SamlMetadataParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;

namespace FatturaFacile.Application.Iam.Saml;

/// <summary>
/// Reads an identity provider metadata document. DTDs and external entities are refused.
/// </summary>
public static class SamlMetadataParser
{
    private const string MetadataNamespace = "urn:oasis:names:tc:SAML:2.0:metadata";
    private const string SignatureNamespace = "http://www.w3.org/2000/09/xmldsig#";
    private const string RedirectBinding = "urn:oasis:names:tc:SAML:2.0:bindings:HTTP-Redirect";

    /// <summary>
    /// Parses a metadata document.
    /// </summary>
    /// <param name="xml">The XML text.</param>
    /// <returns>The metadata, or <see langword="null"/> when the document is not a usable IdP descriptor.</returns>
    public static SamlIdpMetadata? Parse(string? xml)
    {
        if (string.IsNullOrWhiteSpace(xml))
        {
            return null;
        }

        XDocument document;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersFromEntities = 0 };
            using var text = new StringReader(xml);
            using var reader = XmlReader.Create(text, settings);
            document = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            return null;
        }

        var md = XNamespace.Get(MetadataNamespace);
        var ds = XNamespace.Get(SignatureNamespace);
        foreach (var entity in document.Descendants(md + "EntityDescriptor"))
        {
            var idp = entity.Element(md + "IDPSSODescriptor");
            var entityId = (string?)entity.Attribute("entityID");
            var sso = Endpoint(idp, md + "SingleSignOnService");
            if (idp is null || string.IsNullOrWhiteSpace(entityId) || sso is null)
            {
                continue;
            }

            var certificates = idp.Elements(md + "KeyDescriptor")
                .Where(k => !string.Equals((string?)k.Attribute("use"), "encryption", StringComparison.Ordinal))
                .SelectMany(k => k.Descendants(ds + "X509Certificate"))
                .Select(c => string.Concat(c.Value.Where(ch => !char.IsWhiteSpace(ch))))
                .Where(c => c.Length > 0)
                .Distinct(StringComparer.Ordinal)
                .ToList();
            return new SamlIdpMetadata(entityId.Trim(), sso, Endpoint(idp, md + "SingleLogoutService"), certificates);
        }

        return null;
    }

    private static string? Endpoint(XElement? descriptor, XName name)
    {
        if (descriptor is null)
        {
            return null;
        }

        var all = descriptor.Elements(name).ToList();
        var chosen = all.Find(e => string.Equals((string?)e.Attribute("Binding"), RedirectBinding, StringComparison.Ordinal)) ?? all.FirstOrDefault();
        var location = (string?)chosen?.Attribute("Location");
        return string.IsNullOrWhiteSpace(location) ? null : location.Trim();
    }
}
