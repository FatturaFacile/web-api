// <copyright file="SignatureTestCertificates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Xml;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>Builds certificates and signed documents for the tests of the signature validator.</summary>
internal static class SignatureTestCertificates
{
    /// <summary>The size, in hexadecimal characters, of the room a test PDF reserves for the signature.</summary>
    public const int PdfRoom = 16384;

    /// <summary>Creates a self-signed certificate that can sign.</summary>
    /// <param name="name">The common name.</param>
    /// <param name="notBefore">When it becomes valid.</param>
    /// <param name="notAfter">When it expires.</param>
    /// <param name="ca">Whether it is an authority.</param>
    /// <returns>The certificate with its private key.</returns>
    public static X509Certificate2 SelfSigned(string name, DateTimeOffset? notBefore = null, DateTimeOffset? notAfter = null, bool ca = false)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(ca, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation | X509KeyUsageFlags.KeyCertSign, true));
        using var created = request.CreateSelfSigned(notBefore ?? DateTimeOffset.UtcNow.AddDays(-30), notAfter ?? DateTimeOffset.UtcNow.AddDays(365));
        return X509CertificateLoader.LoadPkcs12(created.Export(X509ContentType.Pfx, "t"), "t", X509KeyStorageFlags.Exportable);
    }

    /// <summary>Creates a leaf certificate issued by an authority.</summary>
    /// <param name="issuer">The authority, with its private key.</param>
    /// <param name="name">The common name.</param>
    /// <returns>The certificate with its private key.</returns>
    public static X509Certificate2 IssuedBy(X509Certificate2 issuer, string name)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation, true));
        var serial = RandomNumberGenerator.GetBytes(8);
        serial[0] &= 0x7f;
        using var created = request.Create(issuer, DateTimeOffset.UtcNow.AddDays(-20), DateTimeOffset.UtcNow.AddDays(300), serial);
        using var withKey = created.CopyWithPrivateKey(key);
        return X509CertificateLoader.LoadPkcs12(withKey.Export(X509ContentType.Pfx, "t"), "t", X509KeyStorageFlags.Exportable);
    }

    /// <summary>Makes a CMS signed message.</summary>
    /// <param name="content">The content.</param>
    /// <param name="signer">The signer, with its private key.</param>
    /// <param name="detached">Whether the content stays out of the message.</param>
    /// <param name="signingTime">The signing time to put in the message, if any.</param>
    /// <param name="issuer">An authority certificate to add to the message, if any.</param>
    /// <param name="includeCertificate">Whether the signer certificate goes into the message.</param>
    /// <returns>The DER encoded message.</returns>
    public static byte[] SignCms(byte[] content, X509Certificate2 signer, bool detached = false, DateTime? signingTime = null, X509Certificate2? issuer = null, bool includeCertificate = true)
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

        if (issuer is not null)
        {
            _ = cmsSigner.Certificates.Add(X509CertificateLoader.LoadCertificate(issuer.RawData));
        }

        cms.ComputeSignature(cmsSigner);
        return cms.Encode();
    }

    /// <summary>Makes a minimal PDF with one signature in the usual layout: a byte range and a hexadecimal contents holder.</summary>
    /// <param name="signer">The signer, with its private key.</param>
    /// <param name="signingTime">The signing time to put in the message, if any.</param>
    /// <param name="issuer">An authority certificate to add to the message, if any.</param>
    /// <returns>The bytes of the PDF.</returns>
    public static byte[] SignPdf(X509Certificate2 signer, DateTime? signingTime = null, X509Certificate2? issuer = null)
    {
        const string Tail = "\n>>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n";
        var start = Head(0, 0, 0).Length;
        var head = Head(start, start + 1 + PdfRoom + 1, Tail.Length);
        var cms = SignCms(Encoding.Latin1.GetBytes(head + Tail), signer, detached: true, signingTime, issuer);
        var hex = Convert.ToHexString(cms).PadRight(PdfRoom, '0');
        return Encoding.Latin1.GetBytes(head + "<" + hex + ">" + Tail);
    }

    /// <summary>Makes an XML document with an enveloped signature.</summary>
    /// <param name="xml">The document.</param>
    /// <param name="signer">The signer, with its private key.</param>
    /// <param name="withCertificate">Whether the certificate goes into the key information (otherwise the RSA key value does).</param>
    /// <param name="signingTime">A XAdES "SigningTime" to put inside the signature, if any.</param>
    /// <returns>The signed document.</returns>
    public static string SignXml(string xml, X509Certificate2 signer, bool withCertificate = true, string? signingTime = null)
    {
        var document = new XmlDocument { PreserveWhitespace = true };
        document.LoadXml(xml);
        using var key = signer.GetRSAPrivateKey()!;
        var signedXml = new SignedXml(document) { SigningKey = key };
        var reference = new Reference(string.Empty);
        reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
        signedXml.AddReference(reference);
        signedXml.KeyInfo = new KeyInfo();
        signedXml.KeyInfo.AddClause(withCertificate ? new KeyInfoX509Data(signer) : new RSAKeyValue(key));
        signedXml.ComputeSignature();
        var element = (XmlElement)document.ImportNode(signedXml.GetXml(), true);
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
        string.Create(CultureInfo.InvariantCulture, $"%PDF-1.4\n1 0 obj\n<< /Type /Sig /Filter /Adobe.PPKLite /SubFilter /ETSI.CAdES.detached /ByteRange [{0,10} {start,10} {secondStart,10} {length,10}] /Contents ");
}
