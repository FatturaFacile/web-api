// <copyright file="SignedDocumentInspectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Infrastructure.ElectronicSignature;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The reader of the signatures of PDF, CMS and XML documents and the check of their signers against the trust anchors.</summary>
public sealed partial class SignedDocumentInspectorTests : IDisposable
{
    private static readonly byte[] Content = Encoding.ASCII.GetBytes("hello signed world, this is the content of the p7m");
    private readonly SignedDocumentInspector _inspector = new();
    private readonly X509Certificate2 _signer = SignatureTestCertificates.SelfSigned("Signer One");

    [GeneratedRegex("<Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\"\\s*/>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 2000)]
    private static partial Regex EnvelopedTransform { get; }

    /// <summary>Releases the certificate.</summary>
    public void Dispose() => _signer.Dispose();

    /// <summary>A p7m of an anchored signer is intact and trusted.</summary>
    [Fact]
    public void Cades_AnAnchoredSigner_IsValidAndTrusted()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer, signingTime: DateTime.UtcNow);

        var result = Inspect(p7m, SignedDocumentFormats.Cades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Null(result.Error);
        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
        Assert.True(signature.CertificateValidAtSigning);
        Assert.NotNull(signature.SigningTime);
        Assert.Equal(_signer.Subject, signature.Subject);
        Assert.Equal(64, signature.Thumbprint!.Length);
    }

    /// <summary>The same p7m without an anchor is intact but not trusted, and an unrelated anchor does not help.</summary>
    [Fact]
    public void Cades_WithoutAnchor_IsIntactButUntrusted()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer);
        using var other = SignatureTestCertificates.SelfSigned("Other");

        var none = Inspect(p7m, SignedDocumentFormats.Cades);
        var unrelated = Inspect(p7m, SignedDocumentFormats.Cades, other);

        Assert.Equal(SignatureIntegrity.Valid, Assert.Single(none.Signatures).Integrity);
        Assert.Null(Assert.Single(none.Signatures).TrustedBy);
        Assert.Null(Assert.Single(unrelated.Signatures).TrustedBy);
        Assert.Null(Assert.Single(unrelated.Signatures).SigningTime);
    }

    /// <summary>A signer whose certificate was issued by an anchored authority is trusted, also when the anchor is the authority.</summary>
    [Fact]
    public void Cades_AChainEndingAtAnAnchoredAuthority_IsTrusted()
    {
        using var authority = SignatureTestCertificates.SelfSigned("Authority", ca: true);
        using var leaf = SignatureTestCertificates.IssuedBy(authority, "Leaf");
        var p7m = SignatureTestCertificates.SignCms(Content, leaf, issuer: authority);

        var result = Inspect(p7m, SignedDocumentFormats.Cades, authority);

        Assert.Equal(authority.Subject, Assert.Single(result.Signatures).TrustedBy);
        Assert.Equal(leaf.Subject, Assert.Single(result.Signatures).Subject);
    }

    /// <summary>A p7m may be written in base 64, with or without the PEM lines.</summary>
    [Fact]
    public void Cades_ReadsBase64AndPem()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer);
        var base64 = Convert.ToBase64String(p7m, Base64FormattingOptions.InsertLineBreaks);
        var pem = "-----BEGIN PKCS7-----\r\n" + base64 + "\r\n-----END PKCS7-----\r\n";

        var plain = Inspect(Encoding.ASCII.GetBytes(base64), SignedDocumentFormats.Cades, _signer);
        var wrapped = Inspect(Encoding.ASCII.GetBytes(pem), SignedDocumentFormats.Cades, _signer);

        Assert.Equal(SignatureIntegrity.Valid, Assert.Single(plain.Signatures).Integrity);
        Assert.Equal(SignatureIntegrity.Valid, Assert.Single(wrapped.Signatures).Integrity);
    }

    /// <summary>A changed content breaks the signature.</summary>
    [Fact]
    public void Cades_AChangedContent_IsInvalid()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer);
        var at = p7m.AsSpan().IndexOf(Content.AsSpan(0, 12));
        p7m[at + 3] ^= 0x01;

        var result = Inspect(p7m, SignedDocumentFormats.Cades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.False(string.IsNullOrEmpty(signature.IntegrityMessage));
    }

    /// <summary>A p7s has no content of its own, so its signers can be described but not checked.</summary>
    [Fact]
    public void Cades_ADetachedSignature_IsUnverifiable()
    {
        var p7s = SignatureTestCertificates.SignCms(Content, _signer, detached: true);

        var result = Inspect(p7s, SignedDocumentFormats.Cades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Unverifiable, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
    }

    /// <summary>A message without the signer certificate cannot be matched to a signer.</summary>
    [Fact]
    public void Cades_WithoutTheSignerCertificate_HasNoSigner()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer, includeCertificate: false);

        var result = Inspect(p7m, SignedDocumentFormats.Cades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.Null(signature.Subject);
        Assert.Null(signature.TrustedBy);
        Assert.False(signature.CertificateValidAtSigning);
    }

    /// <summary>The certificate must have been valid when the signature was made.</summary>
    [Fact]
    public void Cades_TheCertificateValidityIsJudgedAtTheSigningTime()
    {
        using var old = SignatureTestCertificates.SelfSigned("Old", new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2020, 12, 31, 0, 0, 0, TimeSpan.Zero));
        var inside = SignatureTestCertificates.SignCms(Content, old, signingTime: new DateTime(2020, 6, 1, 12, 0, 0, DateTimeKind.Utc));
        var outside = SignatureTestCertificates.SignCms(Content, old, signingTime: new DateTime(2022, 6, 1, 12, 0, 0, DateTimeKind.Utc));
        var unstated = SignatureTestCertificates.SignCms(Content, old);

        Assert.True(Assert.Single(Inspect(inside, SignedDocumentFormats.Cades, old).Signatures).CertificateValidAtSigning);
        Assert.False(Assert.Single(Inspect(outside, SignedDocumentFormats.Cades, old).Signatures).CertificateValidAtSigning);
        Assert.False(Assert.Single(Inspect(unstated, SignedDocumentFormats.Cades, old).Signatures).CertificateValidAtSigning);
        Assert.Equal(old.Subject, Assert.Single(Inspect(inside, SignedDocumentFormats.Cades, old).Signatures).TrustedBy);
    }

    /// <summary>Bytes that are not a CMS message make the file unreadable.</summary>
    [Fact]
    public void Cades_NotACmsMessage_IsUnreadable()
    {
        Assert.NotNull(Inspect([], SignedDocumentFormats.Cades).Error);
        Assert.NotNull(Inspect("not a message at all!"u8.ToArray(), SignedDocumentFormats.Cades).Error);
        Assert.NotNull(Inspect([0x30, 0x03, 0x01, 0x01, 0x00], SignedDocumentFormats.Cades).Error);
    }

    /// <summary>A PDF signed by an anchored signer is intact and trusted; the padding of the reserved room is ignored.</summary>
    [Fact]
    public void Pades_AnAnchoredSigner_IsValidAndTrusted()
    {
        var pdf = SignatureTestCertificates.SignPdf(_signer, DateTime.UtcNow);

        var result = Inspect(pdf, SignedDocumentFormats.Pades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
    }

    /// <summary>A change after the signature, inside the covered bytes, breaks it.</summary>
    [Fact]
    public void Pades_AChangedDocument_IsInvalid()
    {
        var pdf = SignatureTestCertificates.SignPdf(_signer);
        pdf[10] ^= 0x01;

        var result = Inspect(pdf, SignedDocumentFormats.Pades, _signer);

        Assert.Equal(SignatureIntegrity.Invalid, Assert.Single(result.Signatures).Integrity);
    }

    /// <summary>A PDF without signature has none, and a file that is not a PDF is unreadable.</summary>
    [Fact]
    public void Pades_WithoutSignatureOrNotAPdf()
    {
        var plain = Inspect("%PDF-1.4\n1 0 obj\n<< /Contents (text) >>\nendobj\n%%EOF"u8.ToArray(), SignedDocumentFormats.Pades);
        var other = Inspect("<html></html>"u8.ToArray(), SignedDocumentFormats.Pades);

        Assert.Null(plain.Error);
        Assert.Empty(plain.Signatures);
        Assert.NotNull(other.Error);
    }

    /// <summary>A byte range outside the file, an empty holder and a holder that is not a message are reported as invalid signatures.</summary>
    [Fact]
    public void Pades_BrokenSignatureDictionaries_AreInvalid()
    {
        var outside = "%PDF-1.4\n<< /ByteRange [0 10 500 100] /Contents <3003020100> >>\n%%EOF"u8.ToArray();
        var empty = "%PDF-1.4\n<< /ByteRange [0 10 20 10] /Contents <> >>\n%%EOF-------------"u8.ToArray();
        var notCms = "%PDF-1.4\n<< /ByteRange [0 10 40 10] /Contents <0102030405060708> >>\n%%EOF-------------"u8.ToArray();
        var noContents = "%PDF-1.4\n<< /ByteRange [0 10 20 10] >>\n%%EOF-------------"u8.ToArray();
        var odd = "%PDF-1.4\n<< /ByteRange [0 10 20 10] /Contents <123> >>\n%%EOF-------------"u8.ToArray();

        foreach (var pdf in new[] { outside, empty, notCms, noContents, odd })
        {
            var signature = Assert.Single(Inspect(pdf, SignedDocumentFormats.Pades).Signatures);
            Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
            Assert.Null(signature.Subject);
        }
    }

    /// <summary>The holder may come before the byte range inside its dictionary, and two signatures are two entries.</summary>
    [Fact]
    public void Pades_TheHolderBeforeTheRangeAndTwoSignatures()
    {
        var first = Encoding.Latin1.GetString(SignatureTestCertificates.SignPdf(_signer));
        var text = "<< /Contents <00> >> << /ByteRange [0 1 2 3] >> " + first;

        var signatures = Inspect(Encoding.Latin1.GetBytes(text), SignedDocumentFormats.Pades).Signatures;

        Assert.Equal(2, signatures.Count);
        Assert.All(signatures, s => Assert.Equal(SignatureIntegrity.Invalid, s.Integrity));
    }

    /// <summary>An enveloped XML signature of an anchored certificate is intact and trusted, with the signing time of the XAdES.</summary>
    [Fact]
    public void Xades_AnAnchoredSigner_IsValidAndTrusted()
    {
        var xml = SignatureTestCertificates.SignXml("<root><a>1</a></root>", _signer, signingTime: "2026-05-04T10:00:00Z");

        var result = Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
        Assert.Equal(new DateTime(2026, 5, 4, 10, 0, 0, DateTimeKind.Utc), signature.SigningTime);
    }

    /// <summary>A changed document breaks the XML signature.</summary>
    [Fact]
    public void Xades_AChangedDocument_IsInvalid()
    {
        var xml = SignatureTestCertificates.SignXml("<root><a>1</a></root>", _signer).Replace("<a>1</a>", "<a>2</a>", StringComparison.Ordinal);

        var result = Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, _signer);

        Assert.Equal(SignatureIntegrity.Invalid, Assert.Single(result.Signatures).Integrity);
    }

    /// <summary>A signature that carries only the key (no certificate) is checked but has no signer to trust.</summary>
    [Fact]
    public void Xades_WithoutACertificate_HasNoSigner()
    {
        var xml = SignatureTestCertificates.SignXml("<root><a>1</a></root>", _signer, withCertificate: false);

        var result = Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, _signer);

        var signature = Assert.Single(result.Signatures);
        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Null(signature.Subject);
        Assert.Null(signature.TrustedBy);
    }

    /// <summary>A reference to something outside the document is never fetched.</summary>
    [Fact]
    public void Xades_AnExternalReference_IsNotEvaluated()
    {
        var xml = SignatureTestCertificates.SignXml("<root><a>1</a></root>", _signer);
        xml = xml.Replace("<Reference URI=\"\">", "<Reference URI=\"file:///c:/secret.txt\">", StringComparison.Ordinal);

        var result = Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, _signer);

        Assert.Equal(SignatureIntegrity.Unverifiable, Assert.Single(result.Signatures).Integrity);
    }

    /// <summary>A transform that runs a stylesheet is never evaluated.</summary>
    [Fact]
    public void Xades_AnXsltTransform_IsNotEvaluated()
    {
        var xml = SignatureTestCertificates.SignXml("<root><a>1</a></root>", _signer);
        xml = EnvelopedTransform.Replace(
            xml,
            "<Transform Algorithm=\"http://www.w3.org/TR/1999/REC-xslt-19991116\"><xsl:stylesheet xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" version=\"1.0\" /></Transform>");

        var result = Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, _signer);

        Assert.NotEqual(SignatureIntegrity.Valid, Assert.Single(result.Signatures).Integrity);
    }

    /// <summary>An XML document without signature has none, a malformed one or one with a DTD is unreadable.</summary>
    [Fact]
    public void Xades_WithoutSignatureOrNotXml()
    {
        var plain = Inspect("<root/>"u8.ToArray(), SignedDocumentFormats.Xades);
        var broken = Inspect("<root>"u8.ToArray(), SignedDocumentFormats.Xades);
        var dtd = Inspect("<!DOCTYPE root [<!ENTITY x \"y\">]><root>&x;</root>"u8.ToArray(), SignedDocumentFormats.Xades);

        Assert.Null(plain.Error);
        Assert.Empty(plain.Signatures);
        Assert.NotNull(broken.Error);
        Assert.NotNull(dtd.Error);
    }

    /// <summary>The anchors that cannot be read are ignored, and the same anchor twice counts once.</summary>
    [Fact]
    public void TrustAnchorSet_IgnoresUnreadableAndDuplicateAnchors()
    {
        var p7m = SignatureTestCertificates.SignCms(Content, _signer);

        var result = _inspector.Inspect(p7m, SignedDocumentFormats.Cades, [[1, 2, 3], _signer.RawData, _signer.RawData], DateTime.UtcNow);

        Assert.Equal(_signer.Subject, Assert.Single(result.Signatures).TrustedBy);
    }

    /// <summary>The padding after a DER sequence is cut; anything else is left as it is.</summary>
    [Fact]
    public void TrimDer_CutsThePadding()
    {
        Assert.Equal(new byte[] { 0x30, 0x02, 0x05, 0x00 }, CmsSignatureReader.TrimDer([0x30, 0x02, 0x05, 0x00, 0x00, 0x00]).ToArray());
        var longForm = new byte[300];
        longForm[0] = 0x30;
        longForm[1] = 0x81;
        longForm[2] = 0x80;
        Assert.Equal(131, CmsSignatureReader.TrimDer(longForm).Length);
        longForm[1] = 0x82;
        longForm[2] = 0x00;
        longForm[3] = 0x20;
        Assert.Equal(36, CmsSignatureReader.TrimDer(longForm).Length);
        Assert.Equal(4, CmsSignatureReader.TrimDer([0x04, 0x02, 0x05, 0x00]).Length);
        Assert.Equal(1, CmsSignatureReader.TrimDer([0x30]).Length);
        Assert.Equal(3, CmsSignatureReader.TrimDer([0x30, 0x80, 0x00]).Length);
        Assert.Equal(3, CmsSignatureReader.TrimDer([0x30, 0x85, 0x00]).Length);
        Assert.Equal(3, CmsSignatureReader.TrimDer([0x30, 0x82, 0x00]).Length);
        Assert.Equal(4, CmsSignatureReader.TrimDer([0x30, 0x10, 0x00, 0x00]).Length);
    }

    /// <summary>The format follows the extension of the file.</summary>
    [Fact]
    public void Formats_FollowTheExtension()
    {
        Assert.Equal(SignedDocumentFormats.Pades, SignedDocumentFormats.FromFileName("a.PDF"));
        Assert.Equal(SignedDocumentFormats.Cades, SignedDocumentFormats.FromFileName("a.pdf.p7m"));
        Assert.Equal(SignedDocumentFormats.Cades, SignedDocumentFormats.FromFileName("a.p7s"));
        Assert.Equal(SignedDocumentFormats.Cades, SignedDocumentFormats.FromFileName("a.p7"));
        Assert.Equal(SignedDocumentFormats.Xades, SignedDocumentFormats.FromFileName("a.xml"));
        Assert.Null(SignedDocumentFormats.FromFileName("a.txt"));
        Assert.Null(SignedDocumentFormats.FromFileName(null));
        Assert.Equal(5, SignedDocumentFormats.Extensions.Count);
    }

    private SignedDocumentInspection Inspect(byte[] content, string format, params X509Certificate2[] anchors) =>
        _inspector.Inspect(content, format, [.. anchors.Select(a => a.RawData)], DateTime.UtcNow);
}
