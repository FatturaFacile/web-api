// <copyright file="CmsDocumentSignatureEngineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Infrastructure.DocumentTrust;

namespace FatturaFacile.IntegrationTests.DocumentTrust;

/// <summary>The detached CMS signatures made with the certificate of a company.</summary>
public sealed class CmsDocumentSignatureEngineTests
{
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("content to sign");

    private readonly CmsDocumentSignatureEngine _engine = new();

    [Theory]
    [InlineData(null)]
    [InlineData("secret-phrase")]
    public void Sign_HoldsOnlyForTheSignedContent(string? passphrase)
    {
        var (certificate, key) = Pems(passphrase);

        var info = _engine.Inspect(certificate, key, passphrase);
        var signature = _engine.SignDetached(Content, certificate, key, passphrase);
        var valid = _engine.VerifyDetached(Content, signature);
        var changed = _engine.VerifyDetached(Encoding.UTF8.GetBytes("another content"), signature);

        Assert.Equal("CN=Company Signer", info.Subject);
        Assert.True(info.NotBefore < info.NotAfter);
        Assert.Equal(new DetachedSignatureCheck(Valid: true, "CN=Company Signer"), valid);
        Assert.Equal(new DetachedSignatureCheck(Valid: false, Signer: null), changed);
    }

    [Fact]
    public void Load_RefusesWhatItCannotUse()
    {
        var (certificate, key) = Pems(passphrase: null);
        var (_, otherKey) = Pems(passphrase: null);
        var (encrypted, encryptedKey) = Pems("secret-phrase");

        _ = Assert.Throws<DocumentSigningException>(() => _engine.Inspect("not a certificate", key, passphrase: null));
        _ = Assert.Throws<DocumentSigningException>(() => _engine.Inspect(certificate, otherKey, passphrase: null));
        _ = Assert.Throws<DocumentSigningException>(() => _engine.SignDetached(Content, certificate, "no key", passphrase: null));
        _ = Assert.Throws<DocumentSigningException>(() => _engine.Inspect(encrypted, encryptedKey, "wrong"));
    }

    [Theory]
    [InlineData("%%% not base 64")]
    [InlineData("bm90IGEgc2lnbmF0dXJl")]
    public void Verify_AnythingThatIsNotASignatureIsInvalid(string signature)
    {
        var result = _engine.VerifyDetached(Content, signature);

        Assert.Equal(new DetachedSignatureCheck(Valid: false, Signer: null), result);
    }

    private static (string Certificate, string Key) Pems(string? passphrase)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Company Signer", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(2));
        var privateKey = passphrase is null
            ? key.ExportPkcs8PrivateKeyPem()
            : key.ExportEncryptedPkcs8PrivateKeyPem(passphrase, new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 1000));
        return (certificate.ExportCertificatePem(), privateKey);
    }
}
