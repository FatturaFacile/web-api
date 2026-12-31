// <copyright file="SignedDocumentReaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Infrastructure.ElectronicSignature;

namespace FatturaFacile.IntegrationTests.ElectronicSignature;

/// <summary>The readers of the signatures of PDF, CMS and XML documents and the check of their signers against the trust anchors.</summary>
public sealed partial class SignedDocumentReaderTests : IDisposable
{
    private const string Xml = "<root><a>1</a></root>";

    private static readonly byte[] Content = Encoding.ASCII.GetBytes("hello signed world, this is the content of the message");

    private readonly SignedDocumentInspector _inspector = new();
    private readonly X509Certificate2 _signer = SignatureSamples.SelfSigned("Signer One");

    [GeneratedRegex("<Transform Algorithm=\"http://www.w3.org/2000/09/xmldsig#enveloped-signature\"\\s*/>", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 2000)]
    private static partial Regex EnvelopedTransform { get; }

    [GeneratedRegex("<SignatureMethod Algorithm=\"[^\"]+\"", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 2000)]
    private static partial Regex SignatureMethod { get; }

    public void Dispose() => _signer.Dispose();

    [Fact]
    public void Cades_AnAnchoredSignerIsValidAndTrusted()
    {
        var p7m = SignatureSamples.SignCms(Content, _signer, signingTime: DateTime.UtcNow);

        var signature = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.Subject);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
        Assert.Equal(64, signature.Thumbprint!.Length);
        Assert.True(signature.CertificateValidAtSigning);
        Assert.NotNull(signature.SigningTime);
    }

    [Fact]
    public void Cades_WithoutAMatchingAnchorIsIntactButUntrusted()
    {
        var p7m = SignatureSamples.SignCms(Content, _signer);
        using var other = SignatureSamples.SelfSigned("Other");

        var none = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades).Signatures);
        var unrelated = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, other).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, none.Integrity);
        Assert.Null(none.TrustedBy);
        Assert.Null(unrelated.TrustedBy);
        Assert.Null(unrelated.SigningTime);
    }

    [Fact]
    public void Cades_AChainEndingAtAnAnchoredAuthorityIsTrusted()
    {
        using var authority = SignatureSamples.SelfSigned("Authority", authority: true);
        using var leaf = SignatureSamples.IssuedBy(authority, "Leaf");
        var p7m = SignatureSamples.SignCms(Content, leaf, authority: authority);

        var signature = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, authority).Signatures);

        Assert.Equal((leaf.Subject, authority.Subject), (signature.Subject, signature.TrustedBy));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Cades_ReadsBase64WithAndWithoutPemLines(bool pem)
    {
        var base64 = Convert.ToBase64String(SignatureSamples.SignCms(Content, _signer), Base64FormattingOptions.InsertLineBreaks);
        var text = pem ? "-----BEGIN PKCS7-----\r\n" + base64 + "\r\n-----END PKCS7-----\r\n" : base64;

        var signature = Assert.Single(Inspect(Encoding.ASCII.GetBytes(text), SignedDocumentFormats.Cades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
    }

    [Fact]
    public void Cades_AChangedContentIsInvalid()
    {
        var p7m = SignatureSamples.SignCms(Content, _signer);
        p7m[p7m.AsSpan().IndexOf(Content.AsSpan(0, 12)) + 3] ^= 0x01;

        var signature = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.False(string.IsNullOrEmpty(signature.IntegrityMessage));
    }

    [Fact]
    public void Cades_ADetachedSignatureCannotBeChecked()
    {
        var p7s = SignatureSamples.SignCms(Content, _signer, detached: true);

        var signature = Assert.Single(Inspect(p7s, SignedDocumentFormats.Cades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Unverifiable, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
    }

    [Fact]
    public void Cades_WithoutTheSignerCertificateThereIsNoSigner()
    {
        var p7m = SignatureSamples.SignCms(Content, _signer, includeCertificate: false);

        var signature = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.Null(signature.Subject);
        Assert.Null(signature.TrustedBy);
        Assert.False(signature.CertificateValidAtSigning);
    }

    [Theory]
    [InlineData(2020, true)]
    [InlineData(2022, false)]
    [InlineData(2019, false)]
    public void Cades_TheCertificateIsJudgedAtTheSigningTime(int year, bool valid)
    {
        using var old = SignatureSamples.SelfSigned("Old", new DateTimeOffset(2020, 1, 1, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2020, 12, 31, 0, 0, 0, TimeSpan.Zero));
        var p7m = SignatureSamples.SignCms(Content, old, signingTime: new DateTime(year, 6, 1, 12, 0, 0, DateTimeKind.Utc));

        var signature = Assert.Single(Inspect(p7m, SignedDocumentFormats.Cades, old).Signatures);

        Assert.Equal(valid, signature.CertificateValidAtSigning);
    }

    [Theory]
    [InlineData("")]
    [InlineData("not a message at all!")]
    [InlineData("0000")]
    public void Cades_AnythingElseIsUnreadable(string content)
    {
        var result = Inspect(Encoding.ASCII.GetBytes(content), SignedDocumentFormats.Cades);

        Assert.Equal("The file is not a CMS signed message.", result.Error);
        Assert.Empty(result.Signatures);
    }

    [Fact]
    public void Pades_AnAnchoredSignerIsValidAndTrusted()
    {
        var pdf = SignatureSamples.SignPdf(_signer);

        var signature = Assert.Single(Inspect(pdf, SignedDocumentFormats.Pades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
    }

    [Fact]
    public void Pades_AChangedDocumentIsInvalid()
    {
        var pdf = SignatureSamples.SignPdf(_signer);
        pdf[10] ^= 0x01;

        var signature = Assert.Single(Inspect(pdf, SignedDocumentFormats.Pades, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
    }

    [Fact]
    public void Pades_WithoutSignatureOrNotAPdf()
    {
        var plain = Inspect("%PDF-1.4\n1 0 obj\n<< /Contents (text) >>\nendobj\n%%EOF"u8.ToArray(), SignedDocumentFormats.Pades);
        var other = Inspect("<html></html>"u8.ToArray(), SignedDocumentFormats.Pades);

        Assert.Null(plain.Error);
        Assert.Empty(plain.Signatures);
        Assert.Equal("The file is not a PDF document.", other.Error);
    }

    [Theory]
    [InlineData("/ByteRange [0 10 500 100] /Contents <3003020100>", "The byte range of the signature is outside the file.")]
    [InlineData("/ByteRange [0 30 20 10] /Contents <3003020100>", "The byte range of the signature is outside the file.")]
    [InlineData("/ByteRange [0 10 20 10] /Contents <>", "The contents of the signature are empty or malformed.")]
    [InlineData("/ByteRange [0 10 20 10] /Contents <123>", "The contents of the signature are empty or malformed.")]
    [InlineData("/ByteRange [0 10 20 10]", "The signature has no contents.")]
    [InlineData("/ByteRange [0 10 20 10] /Contents <0102 0304 0506 0708>", null)]
    public void Pades_ABrokenSignatureDictionaryIsInvalid(string dictionary, string? message)
    {
        var pdf = Encoding.ASCII.GetBytes("%PDF-1.4\n<< " + dictionary + " >>\n%%EOF-------------");

        var signature = Assert.Single(Inspect(pdf, SignedDocumentFormats.Pades).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.Null(signature.Subject);
        if (message is not null)
        {
            Assert.Equal(message, signature.IntegrityMessage);
        }
    }

    [Fact]
    public void Pades_TheContentsMayComeBeforeTheByteRange()
    {
        var pdf = "%PDF-1.4\n<< /Contents <123> /ByteRange [0 1 2 3] >>\n<< /Contents <456> /ByteRange [0 1 2 3] >>\n%%EOF"u8.ToArray();

        var signatures = Inspect(pdf, SignedDocumentFormats.Pades).Signatures;

        Assert.Equal(2, signatures.Count);
        Assert.All(signatures, s => Assert.Equal(SignatureIntegrity.Invalid, s.Integrity));
    }

    [Fact]
    public void Xades_AnAnchoredSignerIsValidAndTrustedWithItsSigningTime()
    {
        var xml = SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)], signingTime: "2026-05-04T10:00:00Z");

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal(_signer.Subject, signature.TrustedBy);
        Assert.Equal(new DateTime(2026, 5, 4, 10, 0, 0, DateTimeKind.Utc), signature.SigningTime);
    }

    [Fact]
    public void Xades_AnUnreadableSigningTimeIsIgnored()
    {
        var xml = SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)], signingTime: "yesterday");

        Assert.Null(Assert.Single(InspectXml(xml, _signer).Signatures).SigningTime);
    }

    [Fact]
    public void Xades_TheSignerIsTheCertificateThatIssuedNoOther()
    {
        using var authority = SignatureSamples.SelfSigned("Authority", authority: true);
        using var leaf = SignatureSamples.IssuedBy(authority, "Leaf");
        var certificates = new KeyInfoX509Data();
        certificates.AddCertificate(authority);
        certificates.AddCertificate(leaf);
        var xml = SignatureSamples.SignXml(Xml, leaf, [certificates]);

        var signature = Assert.Single(InspectXml(xml, authority).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Equal((leaf.Subject, authority.Subject), (signature.Subject, signature.TrustedBy));
    }

    [Fact]
    public void Xades_WithoutACertificateThereIsNoSigner()
    {
        using var key = _signer.GetRSAPublicKey()!;
        var name = new KeyInfoX509Data();
        name.AddSubjectName("CN=Named Only");
        var xml = SignatureSamples.SignXml(Xml, _signer, [new RSAKeyValue(key), name]);

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Valid, signature.Integrity);
        Assert.Null(signature.Subject);
        Assert.Null(signature.TrustedBy);
    }

    [Fact]
    public void Xades_AReferenceToAnElementOfTheDocumentIsChecked()
    {
        var xml = SignatureSamples.SignXml("<root><data Id=\"data\"><a>1</a></data></root>", _signer, [new KeyInfoX509Data(_signer)], referenceUri: "#data");

        Assert.Equal(SignatureIntegrity.Valid, Assert.Single(InspectXml(xml, _signer).Signatures).Integrity);
    }

    [Fact]
    public void Xades_AChangedDocumentIsInvalid()
    {
        var xml = SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)]).Replace("<a>1</a>", "<a>2</a>", StringComparison.Ordinal);

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.Equal("The signature does not match the signed content.", signature.IntegrityMessage);
    }

    [Fact]
    public void Xades_AnUnknownAlgorithmIsInvalid()
    {
        var xml = SignatureMethod.Replace(SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)]), "<SignatureMethod Algorithm=\"urn:unknown\"");

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
    }

    [Fact]
    public void Xades_AnEmptySignatureElementIsInvalid()
    {
        var signature = Assert.Single(InspectXml("<root><Signature xmlns=\"http://www.w3.org/2000/09/xmldsig#\"/></root>").Signatures);

        Assert.Equal(SignatureIntegrity.Invalid, signature.Integrity);
        Assert.Null(signature.Subject);
    }

    [Fact]
    public void Xades_AnExternalReferenceIsNotEvaluated()
    {
        var xml = SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)])
            .Replace("<Reference URI=\"\">", "<Reference URI=\"file:///etc/secret\">", StringComparison.Ordinal);

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.Equal(SignatureIntegrity.Unverifiable, signature.Integrity);
        Assert.Equal("The signature covers a document outside the file.", signature.IntegrityMessage);
    }

    [Fact]
    public void Xades_AnXsltTransformIsNotEvaluated()
    {
        var xml = EnvelopedTransform.Replace(
            SignatureSamples.SignXml(Xml, _signer, [new KeyInfoX509Data(_signer)]),
            "<Transform Algorithm=\"http://www.w3.org/TR/1999/REC-xslt-19991116\"><xsl:stylesheet xmlns:xsl=\"http://www.w3.org/1999/XSL/Transform\" version=\"1.0\" /></Transform>");

        var signature = Assert.Single(InspectXml(xml, _signer).Signatures);

        Assert.NotEqual(SignatureIntegrity.Valid, signature.Integrity);
    }

    [Theory]
    [InlineData("<root/>", false)]
    [InlineData("<root>", true)]
    [InlineData("<!DOCTYPE root [<!ENTITY x \"y\">]><root>&x;</root>", true)]
    public void Xades_WithoutSignatureOrNotXml(string xml, bool unreadable)
    {
        var result = InspectXml(xml);

        Assert.Empty(result.Signatures);
        Assert.Equal(unreadable ? "The file is not a well formed XML document." : null, result.Error);
    }

    [Fact]
    public void Anchors_UnreadableAndRepeatedCertificatesAreIgnored()
    {
        var p7m = SignatureSamples.SignCms(Content, _signer);

        var result = _inspector.Inspect(p7m, SignedDocumentFormats.Cades, [[1, 2, 3], _signer.RawData, _signer.RawData], DateTime.UtcNow);

        Assert.Equal(_signer.Subject, Assert.Single(result.Signatures).TrustedBy);
    }

    [Fact]
    public void Anchors_DescribeASignerAtALocalTimeAndWithoutACertificate()
    {
        using var anchors = new TrustAnchorSet([_signer.RawData]);

        var local = anchors.Describe(_signer, [], DateTime.Now, DateTime.UtcNow, SignatureIntegrity.Valid, message: null);
        var nobody = anchors.Describe(signer: null, [], signingTime: null, DateTime.UtcNow, SignatureIntegrity.Valid, message: null);

        Assert.Equal(_signer.Subject, local.TrustedBy);
        Assert.Equal("The signature carries no signer certificate.", nobody.IntegrityMessage);
    }

    [Theory]
    [InlineData("300205000000", 4)]
    [InlineData("040205000000", 6)]
    [InlineData("30", 1)]
    [InlineData("308000", 3)]
    [InlineData("308500", 3)]
    [InlineData("308200", 3)]
    [InlineData("30100000", 4)]
    [InlineData("3081020500FFFF", 5)]
    [InlineData("308200020500FFFF", 6)]
    public void TrimDer_CutsOnlyThePaddingAfterASequence(string hex, int length) =>
        Assert.Equal(length, CmsSignatureReader.TrimDer(Convert.FromHexString(hex)).Length);

    private SignedDocumentInspection Inspect(byte[] content, string format, params X509Certificate2[] anchors) =>
        _inspector.Inspect(content, format, [.. anchors.Select(a => a.RawData)], DateTime.UtcNow);

    private SignedDocumentInspection InspectXml(string xml, params X509Certificate2[] anchors) =>
        Inspect(Encoding.UTF8.GetBytes(xml), SignedDocumentFormats.Xades, anchors);
}
