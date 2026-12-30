// <copyright file="SmimeSignatureVerifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Infrastructure.CertifiedMail;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// The verification of S/MIME envelopes, detached and opaque, with self-signed certificates.
/// </summary>
public sealed class SmimeSignatureVerifierTests
{
    private const string Content = "Content-Type: text/plain\r\n\r\nSigned text";

    private static readonly SmimeSignatureVerifier Verifier = new();

    [Fact]
    public void ADetachedSignatureOfAnUntrustedSigner_ReportsTheCertificate()
    {
        using var signer = SignatureCertificates.SelfSigned("Provider");

        var result = Verifier.Verify(Detached(signer, Content, Content), DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureUntrustedCa, result.Status);
        Assert.Equal(("CN=Provider", "CN=Provider", signer.SerialNumber), (result.SignerDn, result.IssuerDn, result.SerialNumber));
        Assert.Null(result.Error);
        Assert.True(result.ValidFrom < result.ValidTo);
    }

    [Theory]
    [InlineData(-60)]
    [InlineData(400)]
    public void ADeliveryOutsideTheValidityOfTheCertificate_IsExpired(int days)
    {
        using var signer = SignatureCertificates.SelfSigned("Provider");

        var result = Verifier.Verify(Detached(signer, Content, Content), DateTime.UtcNow.AddDays(days));

        Assert.Equal(CertifiedMailVocabulary.SignatureExpiredCert, result.Status);
    }

    [Fact]
    public void AnOpaqueSignature_IsVerified()
    {
        using var signer = SignatureCertificates.SelfSigned("Opaque");
        var signed = Convert.ToBase64String(SignatureCertificates.SignP7m(Encoding.UTF8.GetBytes(Content), signer), Base64FormattingOptions.InsertLineBreaks);
        var raw = Encoding.Latin1.GetBytes("Content-Type: application/pkcs7-mime; smime-type=signed-data\r\n\r\n" + signed + "\r\n");

        var result = Verifier.Verify(raw, DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureUntrustedCa, result.Status);
    }

    [Fact]
    public void AContentChangedAfterSigning_IsInvalid()
    {
        using var signer = SignatureCertificates.SelfSigned("Provider");

        var result = Verifier.Verify(Detached(signer, Content, Content + " and changed"), DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureInvalid, result.Status);
        Assert.Equal("signature_mismatch", result.Error);
    }

    [Theory]
    [InlineData("Content-Type: multipart/signed; boundary=\"b\"\r\n\r\n--b\r\ntext\r\n")]
    [InlineData("Content-Type: multipart/signed; boundary=\"b\"\r\n\r\n--b\r\ntext\r\n--b--")]
    [InlineData("Content-Type: multipart/signed; boundary=\"b\"\r\n\r\n--b--b")]
    [InlineData("Content-Type: application/pkcs7-mime\r\n\r\nAAAA")]
    public void AnUnreadableSignature_IsInvalid(string message)
    {
        var result = Verifier.Verify(Encoding.Latin1.GetBytes(message), DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureInvalid, result.Status);
        Assert.Equal("signature_mismatch", result.Error);
    }

    [Theory]
    [InlineData("Subject: no body")]
    [InlineData("Subject: plain\r\nContent-Type: text/plain\r\n\r\nHello")]
    public void AMessageWithoutSignature_IsReportedAsMissing(string message)
    {
        var result = Verifier.Verify(Encoding.Latin1.GetBytes(message), DateTime.UtcNow);

        Assert.Equal(CertifiedMailVocabulary.SignatureMissing, result.Status);
    }

    private static byte[] Detached(X509Certificate2 signer, string signed, string sent)
    {
        var cms = new SignedCms(new ContentInfo(Encoding.Latin1.GetBytes(signed)), detached: true);
        cms.ComputeSignature(new CmsSigner(signer) { IncludeOption = X509IncludeOption.EndCertOnly });
        var message = "Content-Type: multipart/signed; protocol=\"application/pkcs7-signature\"; boundary=\"b\"\r\n\r\n"
            + "--b\r\n" + sent + "\r\n"
            + "--b\r\nContent-Type: application/pkcs7-signature\r\nContent-Transfer-Encoding: base64\r\n\r\n"
            + Convert.ToBase64String(cms.Encode(), Base64FormattingOptions.InsertLineBreaks) + "\r\n"
            + "--b--\r\n";
        return Encoding.Latin1.GetBytes(message);
    }
}
