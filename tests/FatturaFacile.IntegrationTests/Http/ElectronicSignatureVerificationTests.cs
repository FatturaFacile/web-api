// <copyright file="ElectronicSignatureVerificationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The public verification of signed documents: by the code printed on the certificate, by the SHA-256 of the document and by the
/// file itself, and the refusals of bad input.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureVerificationTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    [Fact]
    public async Task Verify_RecognisesASignedDocument_ByHashFileAndCode()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigVerify");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var email = $"verify-{Guid.NewGuid():N}@sign.test";
        var content = Document + Guid.NewGuid().ToString("N");
        using var created = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Verified Signer", email)), content);
        var envelope = (await created.ReadJsonAsync()).GetProperty("data");
        var code = envelope.GetProperty("verification_code").GetString()!;
        var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));

        using var pending = await anonymous.PostAsJsonAsync(Verify, new { sha256 = hash });
        var pendingBody = (await pending.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, pending.StatusCode);
        Assert.True(pendingBody.GetProperty("found").GetBoolean());
        Assert.Equal("original", pendingBody.GetProperty("matched").GetString());
        Assert.Equal("incomplete", pendingBody.GetProperty("assurance").GetString());

        using var signed = await anonymous.SignAsync(factory.Notifier.TokenFor(email));
        Assert.Equal(HttpStatusCode.OK, signed.StatusCode);

        using var byHash = await anonymous.PostAsJsonAsync(Verify, new { sha256 = hash.ToUpperInvariant() });
        var hashBody = (await byHash.ReadJsonAsync()).GetProperty("data");
        Assert.True(hashBody.GetProperty("found").GetBoolean());
        Assert.Equal("signed", hashBody.GetProperty("matched").GetString());
        Assert.Equal("simple", hashBody.GetProperty("assurance").GetString());
        Assert.Equal("completed", hashBody.GetProperty("status").GetString());
        Assert.Equal(code, hashBody.GetProperty("code").GetString());
        Assert.True(hashBody.GetProperty("audit_chain_valid").GetBoolean());
        Assert.Equal(1, hashBody.GetProperty("signers").GetArrayLength());
        Assert.Equal("Verified Signer", hashBody.GetProperty("signers")[0].GetProperty("full_name").GetString());

        using var byCode = await anonymous.PostAsJsonAsync(Verify, new { code = code.ToLowerInvariant().Replace('-', ' ') });
        var codeBody = (await byCode.ReadJsonAsync()).GetProperty("data");
        Assert.True(codeBody.GetProperty("found").GetBoolean());
        Assert.Equal("code", codeBody.GetProperty("matched").GetString());

        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(Encoding.UTF8.GetBytes(content));
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        form.Add(file, "file", "contract.pdf");
        using var byFile = await anonymous.PostAsync(new Uri(Verify, UriKind.Relative), form);
        var fileBody = (await byFile.ReadJsonAsync()).GetProperty("data");
        Assert.True(fileBody.GetProperty("found").GetBoolean());
        Assert.Equal("signed", fileBody.GetProperty("matched").GetString());
    }

    [Fact]
    public async Task Verify_AnswersNotFound_ForUnknownDocuments()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var hash = Convert.ToHexStringLower(SHA256.HashData(Guid.NewGuid().ToByteArray()));

        using var byHash = await anonymous.PostAsJsonAsync(Verify, new { sha256 = hash });
        using var byCode = await anonymous.PostAsJsonAsync(Verify, new { code = "AAAAA-BBBBB-CCCCC-DDDDD" });
        using var shortCode = await anonymous.PostAsJsonAsync(Verify, new { code = "123" });
        using var form = new MultipartFormDataContent { { new ByteArrayContent(Guid.NewGuid().ToByteArray()), "file", "other.bin" } };
        using var byFile = await anonymous.PostAsync(new Uri(Verify, UriKind.Relative), form);

        foreach (var response in new[] { byHash, byCode, shortCode })
        {
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.False(data.GetProperty("found").GetBoolean());
            Assert.Equal("unknown", data.GetProperty("assurance").GetString());
        }

        var fileData = (await byFile.ReadJsonAsync()).GetProperty("data");
        Assert.False(fileData.GetProperty("found").GetBoolean());
        Assert.Equal(64, fileData.GetProperty("uploaded_sha256").GetString()!.Length);
    }

    [Fact]
    public async Task Verify_RefusesRequestsWithoutAnythingToCheck()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await anonymous.PostAsJsonAsync(Verify, new { });
        using var badHash = await anonymous.PostAsJsonAsync(Verify, new { sha256 = "xyz" });
        using var longCode = await anonymous.PostAsJsonAsync(Verify, new { code = new string('A', 41) });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("code"));
        Assert.True(emptyBody.HasError("sha256"));
        Assert.True(emptyBody.HasError("file"));
        Assert.True((await badHash.ReadJsonAsync()).HasError("sha256"));
        Assert.True((await longCode.ReadJsonAsync()).HasError("code"));
    }
}
