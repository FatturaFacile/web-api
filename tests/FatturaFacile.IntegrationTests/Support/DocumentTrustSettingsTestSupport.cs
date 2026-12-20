// <copyright file="DocumentTrustSettingsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Reads and changes the settings, the signatures and the certificates of the document trust HTTP tests.</summary>
public static class DocumentTrustSettingsTestSupport
{
    /// <summary>The address of a public time stamp authority (an IP literal, so no DNS lookup is needed).</summary>
    public const string PublicTsaUrl = "https://93.184.216.34/tsa";

    /// <summary>Reads the stored preservation settings of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The row, or <see langword="null"/>.</returns>
    public static Task<PreservationSetting?> StoredSettingAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<PreservationSetting?>(db =>
            db.Set<PreservationSetting>().IgnoreQueryFilters().SingleOrDefaultAsync(s => EF.Property<Guid?>(s, "TenantId") == tenantId));
    }

    /// <summary>Reads the stored signing settings of a company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <returns>The row, or <see langword="null"/>.</returns>
    public static Task<DocumentSigningSetting?> StoredSigningSettingAsync(this ApiFactory factory, Guid tenantId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<DocumentSigningSetting?>(db =>
            db.Set<DocumentSigningSetting>().IgnoreQueryFilters().SingleOrDefaultAsync(s => EF.Property<Guid?>(s, "TenantId") == tenantId));
    }

    /// <summary>Changes the stored signing settings of a company, or adds them.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeSigningSettingAsync(this ApiFactory factory, Guid tenantId, Action<DocumentSigningSetting> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            var row = await db.Set<DocumentSigningSetting>().IgnoreQueryFilters().SingleOrDefaultAsync(s => EF.Property<Guid?>(s, "TenantId") == tenantId);
            if (row is null)
            {
                row = new DocumentSigningSetting();
                row.AssignTenant(tenantId);
                _ = db.Set<DocumentSigningSetting>().Add(row);
            }

            change(row);
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Reads the stored signatures of a document.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="documentId">The document.</param>
    /// <returns>The signatures.</returns>
    public static Task<IReadOnlyList<DocumentSignature>> StoredSignaturesAsync(this ApiFactory factory, Guid documentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync<IReadOnlyList<DocumentSignature>>(async db =>
            await db.Set<DocumentSignature>().IgnoreQueryFilters().Where(s => s.DocumentId == documentId).OrderBy(s => s.CreatedAt).ToListAsync());
    }

    /// <summary>Changes a stored signature.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="id">The signature.</param>
    /// <param name="change">The change.</param>
    /// <returns>A task.</returns>
    public static Task ChangeSignatureAsync(this ApiFactory factory, Guid id, Action<DocumentSignature> change)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(change);
        return factory.InGlobalScopeAsync(async db =>
        {
            change(await db.Set<DocumentSignature>().IgnoreQueryFilters().SingleAsync(s => s.Id == id));
            _ = await db.SaveChangesAsync();
            return 0;
        });
    }

    /// <summary>Adds a signature of another company.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="documentId">The document.</param>
    /// <returns>The identifier.</returns>
    public static Task<Guid> SeedSignatureAsync(this ApiFactory factory, Guid tenantId, Guid documentId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async db =>
        {
            var signature = new DocumentSignature
            {
                DocumentType = PreservationDocumentClasses.Document,
                DocumentId = documentId,
                Driver = SigningDrivers.Local,
                Format = SigningFormats.LocalSeal,
                ContentSha256 = new string('a', 64),
                Signature = "seed",
            };
            signature.AssignTenant(tenantId);
            _ = db.Set<DocumentSignature>().Add(signature);
            _ = await db.SaveChangesAsync();
            return signature.Id;
        });
    }

    /// <summary>Makes a self-signed certificate with an RSA key.</summary>
    /// <param name="notBefore">The first moment it is valid.</param>
    /// <param name="notAfter">The last moment it is valid.</param>
    /// <param name="passphrase">The passphrase that protects the exported key, if any.</param>
    /// <returns>The certificate and the private key as PEM.</returns>
    public static (string CertificatePem, string PrivateKeyPem) NewCertificate(DateTimeOffset notBefore, DateTimeOffset notAfter, string? passphrase = null)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Fattura Facile Test Signer", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(notBefore, notAfter);
        var privateKey = passphrase is null
            ? key.ExportPkcs8PrivateKeyPem()
            : key.ExportEncryptedPkcs8PrivateKeyPem(passphrase, new PbeParameters(PbeEncryptionAlgorithm.Aes256Cbc, HashAlgorithmName.SHA256, 1000));
        return (certificate.ExportCertificatePem(), privateKey);
    }

    /// <summary>Makes a private key that belongs to no certificate of the test.</summary>
    /// <returns>The private key as PEM.</returns>
    public static string NewPrivateKey()
    {
        using var key = RSA.Create(2048);
        return key.ExportPkcs8PrivateKeyPem();
    }

    /// <summary>Starts a host that stamps the packages with a stub instead of reaching a time stamp authority.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="timestamper">The stub.</param>
    /// <returns>The host.</returns>
    public static WebApplicationFactory<Program> WithTimestamper(this ApiFactory factory, IPreservationTimestamper timestamper)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(services => services.AddSingleton(timestamper)));
    }

    /// <summary>Creates a client of a host started by <see cref="WithTimestamper"/>.</summary>
    /// <param name="host">The host.</param>
    /// <param name="email">The user.</param>
    /// <returns>The client.</returns>
    public static Task<HttpClient> CreateClientAsync(this WebApplicationFactory<Program> host, string email)
    {
        ArgumentNullException.ThrowIfNull(host);
        return host.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost"), HandleCookies = false }).AuthorizeAsync(email);
    }
}
