// <copyright file="DocumentTrustSigningSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>How a company signs documents over HTTP: the local seal or its own certificate.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustSigningSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/settings";

    /// <summary>A company that never chose signs with the local seal and has no certificate; owners and administrators read the module integrations.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheLocalDriverByDefault()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSigningShow");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var shown = await owner.GetAtAsync(Route);
        using var readOnly = await reader.GetAtAsync(Route);
        using var denied = await member.GetAtAsync(Route);
        using var unauthorized = await anonymous.GetAtAsync(Route);
        var data = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal("local", data.GetProperty("driver").GetString());
        Assert.Equal(["local", "cades"], data.GetProperty("drivers").EnumerateArray().Select(d => d.GetString()));
        Assert.False(data.GetProperty("has_certificate").GetBoolean());
        Assert.False(data.GetProperty("certificate_expired").GetBoolean());
    }

    /// <summary>A certificate is checked against its key, stored protected and never returned; the local driver forgets it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_StoresTheCertificateProtected()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSigningSave");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var notAfter = DateTimeOffset.UtcNow.AddYears(2);
        var (certificate, key) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), notAfter);
        var (protectedCertificate, protectedKey) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), notAfter, "pass-phrase");

        using var cades = await owner.PutAsJsonAsync(Route, new { driver = "cades", certificate, private_key = key });
        var body = await cades.ReadJsonAsync();
        var stored = await factory.StoredSigningSettingAsync(world.Tenant);
        using var withPassphrase = await owner.PutAsJsonAsync(Route, new { driver = "cades", certificate = protectedCertificate, private_key = protectedKey, passphrase = "pass-phrase" });
        var withSecret = (await withPassphrase.ReadJsonAsync()).GetProperty("data");
        using var local = await owner.PutAsJsonAsync(Route, new { driver = "local", certificate, private_key = key });
        var forgotten = (await local.ReadJsonAsync()).GetProperty("data");
        var after = await factory.StoredSigningSettingAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, cades.StatusCode);
        var data = body.GetProperty("data");
        Assert.Equal("cades", data.GetProperty("driver").GetString());
        Assert.True(data.GetProperty("has_certificate").GetBoolean());
        Assert.True(data.GetProperty("has_private_key").GetBoolean());
        Assert.False(data.GetProperty("has_passphrase").GetBoolean());
        Assert.False(data.GetProperty("certificate_expired").GetBoolean());
        Assert.InRange(data.GetProperty("certificate_expires_at").GetDateTime(), notAfter.UtcDateTime.AddMinutes(-2), notAfter.UtcDateTime.AddMinutes(2));
        Assert.DoesNotContain("BEGIN", body.GetRawText(), StringComparison.Ordinal);
        Assert.NotNull(stored);
        Assert.NotEqual(certificate, stored.Certificate);
        Assert.NotEqual(key, stored.PrivateKey);
        Assert.Equal(HttpStatusCode.OK, withPassphrase.StatusCode);
        Assert.True(withSecret.GetProperty("has_passphrase").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, local.StatusCode);
        Assert.Equal("local", forgotten.GetProperty("driver").GetString());
        Assert.False(forgotten.GetProperty("has_certificate").GetBoolean());
        Assert.NotNull(after);
        Assert.Null(after.Certificate);
        Assert.Null(after.PrivateKey);
        Assert.Null(after.Passphrase);
        Assert.Null(after.CertificateExpiresAt);
    }

    /// <summary>A known driver, a readable certificate that matches its key and has not expired, and an owner or administrator with write access are needed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Update_AppliesTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSigningRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (certificate, key) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1));
        var (expired, expiredKey) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-30), DateTimeOffset.UtcNow.AddDays(-1));
        var (locked, lockedKey) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1), "right");
        var bad = new (object Body, string Field)[]
        {
            (new { }, "driver"),
            (new { driver = "pgp" }, "driver"),
            (new { driver = 5 }, "driver"),
            (new { driver = "cades" }, "certificate"),
            (new { driver = "cades", certificate }, "private_key"),
            (new { driver = "cades", private_key = key }, "certificate"),
            (new { driver = "cades", certificate = new string('c', 20001), private_key = key }, "certificate"),
            (new { driver = "cades", certificate, private_key = new string('k', 20001) }, "private_key"),
            (new { driver = "local", passphrase = new string('p', 256) }, "passphrase"),
            (new { driver = "cades", certificate = "not a certificate", private_key = key }, "certificate"),
            (new { driver = "cades", certificate, private_key = DocumentTrustSettingsTestSupport.NewPrivateKey() }, "certificate"),
            (new { driver = "cades", certificate = expired, private_key = expiredKey }, "certificate"),
            (new { driver = "cades", certificate = locked, private_key = lockedKey, passphrase = "wrong" }, "certificate"),
        };
        var failures = new List<(HttpStatusCode Status, bool HasField)>();
        foreach (var (body, field) in bad)
        {
            using var response = await owner.PutAsJsonAsync(Route, body);
            failures.Add((response.StatusCode, (await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty(field, out _)));
        }

        using var readOnly = await reader.PutAsJsonAsync(Route, new { driver = "local" });
        using var denied = await member.PutAsJsonAsync(Route, new { driver = "local" });
        using var unauthorized = await anonymous.PutAsJsonAsync(Route, new { driver = "local" });

        Assert.All(failures, failure => Assert.Equal((HttpStatusCode.UnprocessableEntity, true), failure));
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Null(await factory.StoredSigningSettingAsync(world.Tenant));
    }
}
