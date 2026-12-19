// <copyright file="XmlSignatureReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using FatturaFacile.Application.ElectronicSignature;

namespace FatturaFacile.Infrastructure.ElectronicSignature;

/// <summary>
/// Reads and checks the enveloped XML signatures of a document (XML-DSig and XAdES, such as a signed FatturaPA). A signature that
/// points outside the document or uses an XSLT transform is not evaluated, so that the file cannot make the platform read a file or call
/// an address.
/// </summary>
public static class XmlSignatureReader
{
    /// <summary>Reads the signatures of an XML document.</summary>
    /// <param name="xml">The bytes of the document.</param>
    /// <param name="anchors">The trust anchors.</param>
    /// <param name="now">The current time.</param>
    /// <returns>The signatures; empty when the document has none.</returns>
    /// <exception cref="XmlException">The document is not well formed XML.</exception>
    public static IReadOnlyList<InspectedSignature> Read(byte[] xml, TrustAnchorSet anchors, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(xml);
        ArgumentNullException.ThrowIfNull(anchors);
        var document = new XmlDocument { PreserveWhitespace = true, XmlResolver = null };
        using (var stream = new MemoryStream(xml))
        using (var reader = XmlReader.Create(stream, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
        {
            document.Load(reader);
        }

        var signatures = new List<InspectedSignature>();
        using var found = document.GetElementsByTagName("Signature", SignedXml.XmlDsigNamespaceUrl);
        foreach (var element in found.OfType<XmlElement>())
        {
            signatures.Add(ReadOne(document, element, anchors, now));
        }

        return signatures;
    }

    private static InspectedSignature ReadOne(XmlDocument document, XmlElement element, TrustAnchorSet anchors, DateTime now)
    {
        var signed = new SignedXml(document);
        var certificates = new X509Certificate2Collection();
        string integrity;
        string? message;
        X509Certificate2? signer = null;
        try
        {
            signed.LoadXml(element);
            foreach (var clause in signed.KeyInfo?.OfType<KeyInfoX509Data>() ?? [])
            {
                foreach (var certificate in clause.Certificates?.OfType<X509Certificate2>() ?? [])
                {
                    _ = certificates.Add(certificate);
                }
            }

            signer = Leaf(certificates);
            (integrity, message) = Check(signed, signer);
        }
        catch (Exception exception) when (exception is CryptographicException or NotSupportedException)
        {
            (integrity, message) = (SignatureIntegrity.Invalid, exception.Message);
        }

        return anchors.Describe(signer, certificates, SigningTime(element), now, integrity, message);
    }

    [SuppressMessage("Major Code Smell", "S6377:XML signatures should be validated securely", Justification = "A signature that carries only a key is checked for integrity; the signer then has no certificate and is reported as untrusted.")]
    private static (string Integrity, string? Message) Check(SignedXml signed, X509Certificate2? signer)
    {
        foreach (var reference in signed.SignedInfo!.References.OfType<Reference>())
        {
            if (!string.IsNullOrEmpty(reference.Uri) && reference.Uri[0] != '#')
            {
                return (SignatureIntegrity.Unverifiable, "The signature covers a document outside the file.");
            }

            for (var i = 0; i < reference.TransformChain.Count; i++)
            {
                if (reference.TransformChain[i] is XmlDsigXsltTransform)
                {
                    return (SignatureIntegrity.Unverifiable, "The signature uses an XSLT transform, which is not evaluated.");
                }
            }
        }

        var valid = signer is null ? signed.CheckSignature() : signed.CheckSignature(signer, verifySignatureOnly: true);
        return valid ? (SignatureIntegrity.Valid, null) : (SignatureIntegrity.Invalid, "The signature does not match the signed content.");
    }

    private static X509Certificate2? Leaf(X509Certificate2Collection certificates)
    {
        var all = certificates.OfType<X509Certificate2>().ToList();
        return all.FirstOrDefault(c => !all.Exists(o => !ReferenceEquals(o, c) && string.Equals(o.Issuer, c.Subject, StringComparison.Ordinal)));
    }

    private static DateTime? SigningTime(XmlElement signature)
    {
        using var found = signature.GetElementsByTagName("SigningTime", "*");
        var node = found.OfType<XmlElement>().FirstOrDefault();
        return node is not null && DateTime.TryParse(node.InnerText, CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal, out var time) ? time : null;
    }
}
