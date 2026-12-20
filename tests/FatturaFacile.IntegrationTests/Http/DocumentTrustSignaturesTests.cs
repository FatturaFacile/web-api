// <copyright file="DocumentTrustSignaturesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Security.Cryptography;
using System.Text.Json;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Signing documents of the document manager and checking the signatures over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class DocumentTrustSignaturesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Route = DocumentTrustTestSupport.Root + "/signatures";
    private const string Settings = DocumentTrustTestSupport.Root + "/settings";

    /// <summary>With the local seal a signature is valid until the file of the document changes.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task LocalSeal_IsValidUntilTheFileChanges()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSignLocal");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Contract", "trust-sign-local-1");
        var expected = Convert.ToHexStringLower(SHA256.HashData(DmsDocumentTestSupport.Pdf("trust-sign-local-1")));

        using var signed = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var signature = (await signed.ReadJsonAsync()).GetProperty("data");
        var signatureId = signature.GetProperty("id").GetGuid();
        using var intact = await owner.PostAtAsync($"{Route}/{signatureId}/verify");
        using var version = await owner.PostAsync(new Uri($"{DmsTestSupport.Root}/documents/{id}/versions", UriKind.Relative), DmsDocumentTestSupport.Form("v2.pdf", DmsDocumentTestSupport.Pdf("trust-sign-local-2")));
        using var changed = await owner.PostAtAsync($"{Route}/{signatureId}/verify");
        await factory.ChangeSignatureAsync(signatureId, s => s.Signature = "tampered");
        using var forged = await owner.PostAtAsync($"{Route}/{signatureId}/verify");
        using var second = await owner.PostAsJsonAsync(Route, new { document_id = id, document_type = "dms_document" });
        var list = (await (await owner.GetAtAsync($"{Route}?document_id={id}")).ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var stored = await factory.StoredSignaturesAsync(id);

        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("local", signature.GetProperty("driver").GetString());
        Assert.Equal("local-seal", signature.GetProperty("format").GetString());
        Assert.Equal("dms_document", signature.GetProperty("document_type").GetString());
        Assert.Equal(expected, signature.GetProperty("content_sha256").GetString());
        Assert.Equal(world.Owner, signature.GetProperty("created_by").GetGuid());
        Assert.Equal(JsonValueKind.String, signature.GetProperty("created_at").ValueKind);
        var first = (await intact.ReadJsonAsync()).GetProperty("data");
        Assert.True(first.GetProperty("valid").GetBoolean());
        Assert.True(first.GetProperty("signature_valid").GetBoolean());
        Assert.True(first.GetProperty("content_matches").GetBoolean());
        Assert.Equal(expected, first.GetProperty("current_sha256").GetString());
        Assert.Equal(HttpStatusCode.Created, version.StatusCode);
        var later = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.False(later.GetProperty("valid").GetBoolean());
        Assert.True(later.GetProperty("signature_valid").GetBoolean());
        Assert.False(later.GetProperty("content_matches").GetBoolean());
        Assert.NotEqual(expected, later.GetProperty("current_sha256").GetString());
        Assert.Equal(expected, later.GetProperty("signed_sha256").GetString());
        var broken = (await forged.ReadJsonAsync()).GetProperty("data");
        Assert.False(broken.GetProperty("signature_valid").GetBoolean());
        Assert.False(broken.GetProperty("valid").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(2, list.Count);
        Assert.Equal(2, stored.Count);
        Assert.NotEqual(expected, stored[1].ContentSha256);
        Assert.NotEqual(stored[1].ContentSha256, stored[1].Signature);
    }

    /// <summary>With the certificate of the company the signature is a detached CMS message that names the signer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_SignsWithTheKeyOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSignCades");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (certificate, key) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1), "pass-phrase");
        using var configured = await owner.PutAsJsonAsync(Settings, new { driver = "cades", certificate, private_key = key, passphrase = "pass-phrase" });
        var id = await owner.UploadedAsync("Signed contract", "trust-sign-cades-1");

        using var signed = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var signature = (await signed.ReadJsonAsync()).GetProperty("data");
        var signatureId = signature.GetProperty("id").GetGuid();
        using var intact = await owner.PostAtAsync($"{Route}/{signatureId}/verify");
        using var version = await owner.PostAsync(new Uri($"{DmsTestSupport.Root}/documents/{id}/versions", UriKind.Relative), DmsDocumentTestSupport.Form("v2.pdf", DmsDocumentTestSupport.Pdf("trust-sign-cades-2")));
        using var changed = await owner.PostAtAsync($"{Route}/{signatureId}/verify");
        await factory.ChangeSignatureAsync(signatureId, s => s.Signature = "bm90IGEgc2lnbmF0dXJl");
        using var forged = await owner.PostAtAsync($"{Route}/{signatureId}/verify");

        Assert.Equal(HttpStatusCode.OK, configured.StatusCode);
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);
        Assert.Equal("cades", signature.GetProperty("driver").GetString());
        Assert.Equal("cms-detached", signature.GetProperty("format").GetString());
        Assert.NotEmpty(Convert.FromBase64String(signature.GetProperty("signature").GetString()!));
        var first = (await intact.ReadJsonAsync()).GetProperty("data");
        Assert.True(first.GetProperty("valid").GetBoolean());
        Assert.Contains("Fattura Facile Test Signer", first.GetProperty("signer").GetString(), StringComparison.Ordinal);
        var later = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.False(later.GetProperty("valid").GetBoolean());
        Assert.False(later.GetProperty("signature_valid").GetBoolean());
        Assert.False(later.GetProperty("content_matches").GetBoolean());
        var broken = (await forged.ReadJsonAsync()).GetProperty("data");
        Assert.False(broken.GetProperty("signature_valid").GetBoolean());
        Assert.Equal(JsonValueKind.Null, broken.GetProperty("signer").ValueKind);
    }

    /// <summary>A company that chose its certificate cannot sign when the certificate is missing or has expired.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Certificate_MustBeUsable()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSignCadesRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await owner.UploadedAsync("Contract", "trust-sign-cades-rules");
        await factory.ChangeSigningSettingAsync(world.Tenant, s => s.Driver = SigningDrivers.Cades);

        using var missing = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var (certificate, key) = DocumentTrustSettingsTestSupport.NewCertificate(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddYears(1));
        using var configured = await owner.PutAsJsonAsync(Settings, new { driver = "cades", certificate, private_key = key });
        await factory.ChangeSigningSettingAsync(world.Tenant, s => s.CertificateExpiresAt = DateTime.UtcNow.AddDays(-1));
        using var expired = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var shown = (await (await owner.GetAtAsync(Settings)).ReadJsonAsync()).GetProperty("data");
        await factory.ChangeSigningSettingAsync(world.Tenant, s =>
        {
            s.CertificateExpiresAt = DateTime.UtcNow.AddYears(1);
            s.PrivateKey = "garbage";
        });
        using var unreadable = await owner.PostAsJsonAsync(Route, new { document_id = id });

        Assert.Equal(HttpStatusCode.Conflict, missing.StatusCode);
        Assert.Equal("document_signing_not_configured", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, configured.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, expired.StatusCode);
        Assert.Equal("document_signing_certificate_expired", (await expired.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True(shown.GetProperty("certificate_expired").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, unreadable.StatusCode);
        Assert.Empty(await factory.StoredSignaturesAsync(id));
    }

    /// <summary>A signature needs a visible document with a file, the list needs the document, and the signatures of other companies stay private.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Signatures_ApplyTheRules()
    {
        var world = await factory.SeedPurchasesWorldAsync("TrustSignRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await owner.UploadedAsync("Visible", "trust-sign-rules");
        var empty = await factory.SeedDocumentAsync(world.Tenant, "Without a file");
        var foreign = await factory.SeedDocumentAsync(world.Foreign, "Foreign");
        var foreignSignature = await factory.SeedSignatureAsync(world.Foreign, foreign);
        using var signed = await owner.PostAsJsonAsync(Route, new { document_id = id });
        var signatureId = (await signed.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();

        var bad = new object[]
        {
            new { },
            new { document_id = Guid.Empty },
            new { document_id = "not-a-uuid" },
            new { document_id = id, document_type = "invoice" },
            new { document_id = id, document_type = 5 },
        };
        var statuses = new List<HttpStatusCode>();
        foreach (var body in bad)
        {
            using var response = await owner.PostAsJsonAsync(Route, body);
            statuses.Add(response.StatusCode);
        }

        using var noFile = await owner.PostAsJsonAsync(Route, new { document_id = empty });
        using var missing = await owner.PostAsJsonAsync(Route, new { document_id = Guid.NewGuid() });
        using var other = await owner.PostAsJsonAsync(Route, new { document_id = foreign });
        using var readOnly = await reader.PostAsJsonAsync(Route, new { document_id = id });
        using var denied = await member.PostAsJsonAsync(Route, new { document_id = id });
        using var unauthorized = await anonymous.PostAsJsonAsync(Route, new { document_id = id });
        using var noDocument = await reader.GetAtAsync(Route);
        using var invalid = await reader.GetAtAsync($"{Route}?document_id=nope");
        using var zero = await reader.GetAtAsync($"{Route}?document_id={Guid.Empty}");
        using var absent = await reader.GetAtAsync($"{Route}?document_id={Guid.NewGuid()}");
        using var foreignList = await owner.GetAtAsync($"{Route}?document_id={foreign}");
        using var readerList = await reader.GetAtAsync($"{Route}?document_id={id}");
        using var memberList = await member.GetAtAsync($"{Route}?document_id={id}");
        using var anonymousList = await anonymous.GetAtAsync($"{Route}?document_id={id}");
        using var verifyMissing = await owner.PostAtAsync($"{Route}/{Guid.NewGuid()}/verify");
        using var verifyForeign = await owner.PostAtAsync($"{Route}/{foreignSignature}/verify");
        using var verifyReader = await reader.PostAtAsync($"{Route}/{signatureId}/verify");
        using var verifyMember = await member.PostAtAsync($"{Route}/{signatureId}/verify");
        using var verifyAnonymous = await anonymous.PostAtAsync($"{Route}/{signatureId}/verify");

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.UnprocessableEntity, status));
        Assert.Equal(HttpStatusCode.NotFound, noFile.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noDocument.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, absent.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Single((await readerList.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList());
        Assert.Equal(HttpStatusCode.Forbidden, memberList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, verifyMissing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, verifyForeign.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, verifyReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, verifyMember.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, verifyAnonymous.StatusCode);
    }
}
