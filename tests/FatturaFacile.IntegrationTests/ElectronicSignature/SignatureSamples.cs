// <copyright file="SignatureSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;

namespace FatturaFacile.IntegrationTests.ElectronicSignature;

/// <summary>Certificates and signed documents for the tests of the signature readers.</summary>
public static class SignatureSamples
{
    private const int PdfRoom = 16384;

    public static X509Certificate2 SelfSigned(string name, DateTimeOffset? notBefore = null, DateTimeOffset? notAfter = null, bool authority = false)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(authority, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation | X509KeyUsageFlags.KeyCertSign, true));
        using var created = request.CreateSelfSigned(notBefore ?? DateTimeOffset.UtcNow.AddDays(-30), notAfter ?? DateTimeOffset.UtcNow.AddDays(365));
        return X509CertificateLoader.LoadPkcs12(created.Export(X509ContentType.Pfx, "t"), "t", X509KeyStorageFlags.Exportable);
    }

    public static X509Certificate2 IssuedBy(X509Certificate2 authority, string name)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature, true));
        using var created = request.Create(authority, DateTimeOffset.UtcNow.AddDays(-20), DateTimeOffset.UtcNow.AddDays(300), [1, 2, 3, 4]);
        using var withKey = created.CopyWithPrivateKey(key);
        return X509CertificateLoader.LoadPkcs12(withKey.Export(X509ContentType.Pfx, "t"), "t", X509KeyStorageFlags.Exportable);
    }

    public static byte[] SignCms(
        byte[] content,
        X509Certificate2 signer,
        bool detached = false,
        DateTime? signingTime = null,
        X509Certificate2? authority = null,
        bool includeCertificate = true)
    {
        var cms = new SignedCms(new ContentInfo(content), detached);
        var cmsSigner = new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, signer)
        {
            IncludeOption = includeCertificate ? X509IncludeOption.EndCertOnly : X509IncludeOption.None,
        };
        if (signingTime is { } time)
        {
            _ = cmsSigner.SignedAttributes.Add(new Pkcs9SigningTime(time));
        }

        if (authority is not null)
        {
            _ = cmsSigner.Certificates.Add(X509CertificateLoader.LoadCertificate(authority.RawData));
        }

        cms.ComputeSignature(cmsSigner);
        return cms.Encode();
    }

    /// <summary>A minimal PDF with one signature: a byte range and a hexadecimal contents holder.</summary>
    /// <param name="signer">The signer.</param>
    /// <returns>The bytes of the PDF.</returns>
    public static byte[] SignPdf(X509Certificate2 signer)
    {
        const string Tail = "\n>>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n";
        var start = Head(0, 0, 0).Length;
        var head = Head(start, start + 1 + PdfRoom + 1, Tail.Length);
        var cms = SignCms(Encoding.Latin1.GetBytes(head + Tail), signer, detached: true, DateTime.UtcNow);
        return Encoding.Latin1.GetBytes(head + "<" + Convert.ToHexString(cms).PadRight(PdfRoom, '0') + ">" + Tail);
    }

    /// <summary>An XML document with a signature as its last child.</summary>
    /// <param name="xml">The document.</param>
    /// <param name="signer">The signer.</param>
    /// <param name="clauses">What the key information carries.</param>
    /// <param name="referenceUri">The signed part; empty for the whole document.</param>
    /// <param name="signingTime">A XAdES signing time to put inside the signature, if any.</param>
    /// <returns>The signed document.</returns>
    public static string SignXml(string xml, X509Certificate2 signer, IReadOnlyList<KeyInfoClause> clauses, string referenceUri = "", string? signingTime = null)
    {
        var document = new XmlDocument { PreserveWhitespace = true };
        document.LoadXml(xml);
        using var key = signer.GetRSAPrivateKey()!;
        var signed = new SignedXml(document) { SigningKey = key };
        var reference = new Reference(referenceUri);
        if (referenceUri.Length == 0)
        {
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        }

        signed.AddReference(reference);
        signed.KeyInfo = new KeyInfo();
        foreach (var clause in clauses)
        {
            signed.KeyInfo.AddClause(clause);
        }

        signed.ComputeSignature();
        var element = (XmlElement)document.ImportNode(signed.GetXml(), true);
        if (signingTime is not null)
        {
            var properties = document.CreateElement("ds", "Object", SignedXml.XmlDsigNamespaceUrl);
            var time = document.CreateElement("xades", "SigningTime", "http://uri.etsi.org/01903/v1.3.2#");
            time.InnerText = signingTime;
            _ = properties.AppendChild(time);
            _ = element.AppendChild(properties);
        }

        _ = document.DocumentElement!.AppendChild(element);
        return document.OuterXml;
    }

    private static string Head(int start, int secondStart, int length) =>
        string.Create(CultureInfo.InvariantCulture, $"%PDF-1.4\n1 0 obj\n<< /Type /Sig /ByteRange [{0,10} {start,10} {secondStart,10} {length,10}] /Contents ");
}
