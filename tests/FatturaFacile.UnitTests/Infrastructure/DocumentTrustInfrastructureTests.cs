// <copyright file="DocumentTrustInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDISP014

using System.Net;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Infrastructure.DocumentTrust;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The detached CMS signatures and the time stamp client of the preservation archive.</summary>
public sealed class DocumentTrustInfrastructureTests
{
    private static readonly byte[] Content = Encoding.UTF8.GetBytes("content to sign");
    private static readonly string Hash = Convert.ToHexStringLower(SHA256.HashData(Content));

    /// <summary>A certificate with its key signs a content, and the signature holds only for that content.</summary>
    [Fact]
    public void Engine_SignsAndChecksAContent()
    {
        var (certificate, key) = Pems(passphrase: null);
        var engine = new CmsDocumentSignatureEngine();

        var info = engine.Inspect(certificate, key, passphrase: null);
        var signature = engine.SignDetached(Content, certificate, key, passphrase: null);
        var valid = engine.VerifyDetached(Content, signature);
        var changed = engine.VerifyDetached(Encoding.UTF8.GetBytes("another content"), signature);

        Assert.Equal("CN=Unit Test Signer", info.Subject);
        Assert.True(info.NotAfter > DateTime.UtcNow.AddYears(1));
        Assert.True(valid.Valid);
        Assert.Equal("CN=Unit Test Signer", valid.Signer);
        Assert.False(changed.Valid);
        Assert.Null(changed.Signer);
    }

    /// <summary>A key protected by a passphrase needs it.</summary>
    [Fact]
    public void Engine_OpensAnEncryptedKey()
    {
        var (certificate, key) = Pems(passphrase: "secret-phrase");
        var engine = new CmsDocumentSignatureEngine();

        var signature = engine.SignDetached(Content, certificate, key, "secret-phrase");

        Assert.True(engine.VerifyDetached(Content, signature).Valid);
        Assert.Throws<DocumentSigningException>(() => engine.Inspect(certificate, key, "wrong"));
        Assert.Throws<DocumentSigningException>(() => engine.SignDetached(Content, certificate, key, passphrase: null));
    }

    /// <summary>A certificate that is not readable, a key that does not belong to it and a signature that is not CMS are refused.</summary>
    [Fact]
    public void Engine_RefusesWhatItCannotUse()
    {
        var (certificate, key) = Pems(passphrase: null);
        var (_, otherKey) = Pems(passphrase: null);
        var engine = new CmsDocumentSignatureEngine();

        Assert.Throws<DocumentSigningException>(() => engine.Inspect("not a certificate", key, passphrase: null));
        Assert.Throws<DocumentSigningException>(() => engine.Inspect(certificate, otherKey, passphrase: null));
        Assert.Throws<DocumentSigningException>(() => engine.SignDetached(Content, certificate, "no key", passphrase: null));
        Assert.False(engine.VerifyDetached(Content, "%%% not base 64").Valid);
        Assert.False(engine.VerifyDetached(Content, Convert.ToBase64String(Content)).Valid);
        Assert.Throws<ArgumentNullException>(() => engine.VerifyDetached(Content, null!));
    }

    /// <summary>The time stamp client refuses a request it cannot make and an answer that is not a time stamp.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Timestamper_RefusesBadRequestsAndAnswers()
    {
        var authority = new PreservationTimestampAuthority("https://tsa.example.test/stamp", "user", "pw");
        using var ok = new HttpClient(new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([1, 2, 3]) }));
        using var down = new HttpClient(new FakeHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)));
        using var broken = new HttpClient(new FakeHandler(_ => throw new HttpRequestException("no route")));

        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync("zz", authority, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync("abcd", authority, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync(Hash, authority with { Url = "http://tsa.example.test/" }, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync(Hash, authority with { Url = "not an address" }, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync(Hash, authority, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(down).StampAsync(Hash, authority, CancellationToken.None));
        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(broken).StampAsync(Hash, authority, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync(null!, authority, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => new Rfc3161PreservationTimestamper(ok).StampAsync(Hash, null!, CancellationToken.None));
    }

    /// <summary>The request is an RFC 3161 query of the hash with the credentials of the authority as basic authentication.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Timestamper_SendsAnRfc3161Query()
    {
        HttpRequestMessage? seen = null;
        byte[]? body = null;
        using var client = new HttpClient(new FakeHandler(request =>
        {
            seen = request;
            body = request.Content!.ReadAsByteArrayAsync().GetAwaiter().GetResult();
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0x30, 0x00]) };
        }));

        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(client).StampAsync(Hash, new PreservationTimestampAuthority("https://tsa.example.test/stamp", "user", "pw"), CancellationToken.None));

        Assert.NotNull(seen);
        Assert.Equal(HttpMethod.Post, seen.Method);
        Assert.Equal("application/timestamp-query", seen.Content!.Headers.ContentType?.MediaType);
        Assert.Equal("Basic", seen.Headers.Authorization?.Scheme);
        Assert.Equal(Convert.ToBase64String(Encoding.UTF8.GetBytes("user:pw")), seen.Headers.Authorization?.Parameter);
        Assert.True(System.Security.Cryptography.Pkcs.Rfc3161TimestampRequest.TryDecode(body!, out var decoded, out _));
        Assert.Equal(SHA256.HashData(Content), decoded.GetMessageHash().ToArray());
    }

    /// <summary>Without credentials no authorization header is sent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Timestamper_SendsNoCredentialsWhenThereAreNone()
    {
        HttpRequestMessage? seen = null;
        using var client = new HttpClient(new FakeHandler(request =>
        {
            seen = request;
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent([0x30, 0x00]) };
        }));

        await Assert.ThrowsAsync<PreservationTimestampException>(() => new Rfc3161PreservationTimestamper(client).StampAsync(Hash, new PreservationTimestampAuthority("https://tsa.example.test/stamp", null, null), CancellationToken.None));

        Assert.NotNull(seen);
        Assert.Null(seen.Headers.Authorization);
    }

    /// <summary>The infrastructure registers the engine and the time stamp client.</summary>
    [Fact]
    public void Registration_AddsThePorts()
    {
        var services = new ServiceCollection();

        _ = services.AddDocumentTrustInfrastructure();

        Assert.Contains(services, d => d.ServiceType == typeof(IDocumentSignatureEngine) && d.ImplementationType == typeof(CmsDocumentSignatureEngine));
        Assert.Contains(services, d => d.ServiceType == typeof(IPreservationTimestamper));
        Assert.Throws<ArgumentNullException>(() => DocumentTrustInfrastructureRegistration.AddDocumentTrustInfrastructure(null!));
    }

    private static (string Certificate, string Key) Pems(string? passphrase)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Unit Test Signer", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(2));
        var privateKey = passphrase is null
            ? key.ExportPkcs8PrivateKeyPem()
            : key.ExportEncryptedPkcs8PrivateKeyPem(passphrase, new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 1000));
        return (certificate.ExportCertificatePem(), privateKey);
    }

    private sealed class FakeHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
