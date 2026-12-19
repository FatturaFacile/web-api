// <copyright file="SignatureCertificates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Builds a certificate and signed documents for the tests of the signature validator.</summary>
public static class SignatureCertificates
{
    private const int PdfRoom = 16384;

    /// <summary>Creates a self-signed certificate that can sign.</summary>
    /// <param name="name">The common name.</param>
    /// <returns>The certificate with its private key.</returns>
    public static X509Certificate2 SelfSigned(string name)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest($"CN={name}", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        request.CertificateExtensions.Add(new X509BasicConstraintsExtension(false, false, 0, true));
        request.CertificateExtensions.Add(new X509KeyUsageExtension(X509KeyUsageFlags.DigitalSignature | X509KeyUsageFlags.NonRepudiation, true));
        using var created = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-30), DateTimeOffset.UtcNow.AddDays(365));
        return X509CertificateLoader.LoadPkcs12(created.Export(X509ContentType.Pfx, "t"), "t", X509KeyStorageFlags.Exportable);
    }

    /// <summary>Makes a CMS signed message that holds its content (a p7m).</summary>
    /// <param name="content">The content.</param>
    /// <param name="signer">The signer.</param>
    /// <returns>The DER encoded message.</returns>
    public static byte[] SignP7m(byte[] content, X509Certificate2 signer) => SignCms(content, signer, detached: false);

    /// <summary>Makes a minimal PDF with one signature in the usual layout.</summary>
    /// <param name="signer">The signer.</param>
    /// <returns>The bytes of the PDF.</returns>
    public static byte[] SignPdf(X509Certificate2 signer)
    {
        const string Tail = "\n>>\nendobj\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n";
        var start = Head(0, 0, 0).Length;
        var head = Head(start, start + 1 + PdfRoom + 1, Tail.Length);
        var cms = SignCms(Encoding.Latin1.GetBytes(head + Tail), signer, detached: true);
        return Encoding.Latin1.GetBytes(head + "<" + Convert.ToHexString(cms).PadRight(PdfRoom, '0') + ">" + Tail);
    }

    private static string Head(int start, int secondStart, int length) =>
        string.Create(CultureInfo.InvariantCulture, $"%PDF-1.4\n1 0 obj\n<< /Type /Sig /ByteRange [{0,10} {start,10} {secondStart,10} {length,10}] /Contents ");

    private static byte[] SignCms(byte[] content, X509Certificate2 signer, bool detached)
    {
        var cms = new SignedCms(new ContentInfo(content), detached);
        cms.ComputeSignature(new CmsSigner(SubjectIdentifierType.IssuerAndSerialNumber, signer) { IncludeOption = X509IncludeOption.EndCertOnly });
        return cms.Encode();
    }
}
