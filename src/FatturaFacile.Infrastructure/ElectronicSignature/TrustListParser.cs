// <copyright file="TrustListParser.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Reads an ETSI TS 119 612 trusted list: the certificates of the trust services of the types "qualified certification authority" and
/// "qualified time stamping" that are granted or recognised now, and the pointers to other lists. The XML is read without DTD or
/// external entities.
/// </summary>
public static class TrustListParser
{
    private const string RootName = "TrustServiceStatusList";
    private const string CaQualified = "/CA/QC";
    private const string TimestampQualified = "/TSA/QTST";

    /// <summary>Reads a list.</summary>
    /// <param name="xml">The XML of the list.</param>
    /// <returns>The certificates and the pointers.</returns>
    /// <exception cref="UpstreamFailureException">The text is not a trusted list.</exception>
    public static TrustListDocument Parse(Stream xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        XDocument document;
        try
        {
            var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersFromEntities = 0 };
            using var reader = XmlReader.Create(xml, settings);
            document = XDocument.Load(reader);
        }
        catch (XmlException exception)
        {
            throw new UpstreamFailureException("signature_trust_list_invalid", $"The trusted list is not a valid XML document: {exception.Message}");
        }

        return document.Root is { } root && string.Equals(root.Name.LocalName, RootName, StringComparison.Ordinal)
            ? new TrustListDocument(ReadCertificates(root), ReadPointers(root))
            : throw new UpstreamFailureException("signature_trust_list_invalid", "The document is not a trusted list.");
    }

    private static IEnumerable<XElement> Children(XElement parent, string name) => parent.Elements().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static IEnumerable<XElement> Descendants(XElement parent, string name) => parent.Descendants().Where(e => string.Equals(e.Name.LocalName, name, StringComparison.Ordinal));

    private static bool IsWanted(string? type) =>
        type is not null && (type.EndsWith(CaQualified, StringComparison.Ordinal) || type.EndsWith(TimestampQualified, StringComparison.Ordinal));

    private static bool InForce(string? status) =>
        status is not null
        && (status.EndsWith("/granted", StringComparison.Ordinal) || status.EndsWith("/recognisedatnationallevel", StringComparison.Ordinal) || status.EndsWith("/accredited", StringComparison.Ordinal));

    private static List<TrustListCertificate> ReadCertificates(XElement root)
    {
        var certificates = new List<TrustListCertificate>();
        foreach (var provider in Descendants(root, "TrustServiceProvider"))
        {
            var name = Descendants(provider, "TSPName").SelectMany(n => Children(n, "Name")).Select(n => n.Value.Trim()).FirstOrDefault(n => n.Length > 0);
            foreach (var information in Descendants(provider, "ServiceInformation"))
            {
                var type = Children(information, "ServiceTypeIdentifier").Select(e => e.Value.Trim()).FirstOrDefault();
                var status = Children(information, "ServiceStatus").Select(e => e.Value.Trim()).FirstOrDefault();
                if (!IsWanted(type) || !InForce(status))
                {
                    continue;
                }

                foreach (var element in Descendants(information, "X509Certificate"))
                {
                    if (TryDecode(element.Value) is { } der)
                    {
                        certificates.Add(new TrustListCertificate(der, type, name));
                    }
                }
            }
        }

        return certificates;
    }

    private static byte[]? TryDecode(string text)
    {
        var clean = string.Concat(text.Where(c => !char.IsWhiteSpace(c)));
        Span<byte> buffer = new byte[clean.Length];
        return Convert.TryFromBase64String(clean, buffer, out var written) && written > 0 ? buffer[..written].ToArray() : null;
    }

    private static List<Uri> ReadPointers(XElement root)
    {
        var pointers = new List<Uri>();
        foreach (var pointer in Descendants(root, "OtherTSLPointer"))
        {
            var mimes = Descendants(pointer, "MimeType").Select(m => m.Value).ToList();
            if (mimes.Count > 0 && !mimes.Exists(m => m.Contains("xml", StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var location = Children(pointer, "TSLLocation").Select(l => l.Value.Trim()).FirstOrDefault();
            if (Uri.TryCreate(location, UriKind.Absolute, out var uri))
            {
                pointers.Add(uri);
            }
        }

        return pointers;
    }
}
