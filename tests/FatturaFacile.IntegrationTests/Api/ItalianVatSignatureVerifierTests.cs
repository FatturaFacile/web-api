// <copyright file="ItalianVatSignatureVerifierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Infrastructure.ItalianVat;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class ItalianVatSignatureVerifierTests
{
    private static readonly byte[] Content = [1, 2, 3];

    private readonly X509ItalianVatSignatureVerifier _verifier = new();

    [Fact]
    public void RsaSignature_VerifiesOnlyTheSignedContentWithinTheValidity()
    {
        using var rsa = RSA.Create(2048);
        var request = new CertificateRequest("CN=Rsa", rsa, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
        var pem = certificate.ExportCertificatePem();
        var signature = Convert.ToBase64String(rsa.SignData(Content, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1));
        var now = DateTime.UtcNow;

        Assert.True(_verifier.Verify(Content, signature, pem, now));
        Assert.False(_verifier.Verify([9], signature, pem, now));
        Assert.False(_verifier.Verify(Content, signature, pem, now.AddDays(-10)));
        Assert.False(_verifier.Verify(Content, signature, pem, now.AddDays(10)));
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(certificate.RawData)), _verifier.Fingerprint(pem));
    }

    [Fact]
    public void EcdsaSignature_Verifies()
    {
        using var ecdsa = ECDsa.Create(ECCurve.NamedCurves.nistP256);
        var request = new CertificateRequest("CN=Ec", ecdsa, HashAlgorithmName.SHA256);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(1));
        var signature = Convert.ToBase64String(ecdsa.SignData(Content, HashAlgorithmName.SHA256, DSASignatureFormat.Rfc3279DerSequence));

        Assert.True(_verifier.Verify(Content, signature, certificate.ExportCertificatePem(), DateTime.UtcNow));
    }

    [Theory]
    [InlineData("not base64!", "x")]
    [InlineData("", "x")]
    [InlineData("c2ln", "not a certificate")]
    public void UnreadableInput_DoesNotVerify(string signature, string certificate) =>
        Assert.False(_verifier.Verify(Content, signature, certificate, DateTime.UtcNow));

    [Fact]
    public void Fingerprint_OfAnUnreadableCertificateIsNull() => Assert.Null(_verifier.Fingerprint("nope"));

    [Fact]
    public async Task AnnualRenderer_WithoutAnEngineIsUnavailable()
    {
        var failure = await Assert.ThrowsAsync<ServiceUnavailableException>(
            () => new UnavailableItalianVatAnnualSummaryRenderer().RenderAsync(null!, CancellationToken.None));

        Assert.Equal(UnavailableItalianVatAnnualSummaryRenderer.UnavailableCode, failure.Code);
    }
}
