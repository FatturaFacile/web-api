// <copyright file="ElectronicSignatureValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The trusted lists of the electronic signature module and the validator of signed documents.</summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureValidatorTests(SignatureTrustFactory factory) : IClassFixture<SignatureTrustFactory>
{
    private const string TrustLists = Root + "/trust-lists";
    private const string Validator = Root + "/validator";
    private static readonly byte[] Content = Encoding.ASCII.GetBytes("the signed content of the p7m");

    [Fact]
    public async Task TrustLists_AreSynchronisedAndReported_PerList()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTrust");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var one = SignatureCertificates.SelfSigned("Trust One");
        using var two = SignatureCertificates.SelfSigned("Trust Two");
        using var three = SignatureCertificates.SelfSigned("Trust Three");

        using var initial = await client.GetAtAsync(TrustLists);
        var initialData = (await initial.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, initial.StatusCode);
        Assert.Equal(["eu", "ch"], initialData.GetProperty("sources").EnumerateArray().Select(s => s.GetProperty("source").GetString()));
        Assert.Equal(0, initialData.GetProperty("total_anchors").GetInt32());
        Assert.All(initialData.GetProperty("sources").EnumerateArray(), s => Assert.Equal(JsonValueKind.Null, s.GetProperty("last_status").ValueKind));

        factory.Lists.Serve("eu", one.RawData);
        factory.Lists.Fail("ch");
        using var all = await client.PostAsJsonAsync($"{TrustLists}/sync", new { });
        var allData = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(1, allData.GetProperty("total_anchors").GetInt32());
        Assert.Equal("ok", SourceOf(allData, "eu").GetProperty("last_status").GetString());
        Assert.Equal(1, SourceOf(allData, "eu").GetProperty("anchor_count").GetInt32());
        Assert.Equal(JsonValueKind.String, SourceOf(allData, "eu").GetProperty("last_synced_at").ValueKind);
        Assert.Equal("failed", SourceOf(allData, "ch").GetProperty("last_status").GetString());
        Assert.Contains("down", SourceOf(allData, "ch").GetProperty("last_message").GetString(), StringComparison.Ordinal);

        using var failed = await client.PostAsJsonAsync($"{TrustLists}/sync", new { source = "ch" });
        Assert.Equal(HttpStatusCode.BadGateway, failed.StatusCode);
        Assert.Equal("signature_trust_list_sync_failed", await CodeOfAsync(failed));

        factory.Lists.Serve("ch", two.RawData, three.RawData);
        using var swiss = await client.PostAsJsonAsync($"{TrustLists}/sync", new { source = "ch" });
        var swissData = (await swiss.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, swiss.StatusCode);
        Assert.Equal(3, swissData.GetProperty("total_anchors").GetInt32());
        Assert.Equal(2, SourceOf(swissData, "ch").GetProperty("anchor_count").GetInt32());
        Assert.Equal("ok", SourceOf(swissData, "ch").GetProperty("last_status").GetString());

        factory.Lists.Serve("eu", two.RawData);
        using var replaced = await client.PostAsJsonAsync($"{TrustLists}/sync", new { source = "eu" });
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(1, SourceOf((await replaced.ReadJsonAsync()).GetProperty("data"), "eu").GetProperty("anchor_count").GetInt32());

        using var empty = await client.PostAsync($"{TrustLists}/sync", content: null);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
    }

    [Fact]
    public async Task TrustLists_AnUnknownSourceOrAWrongType_IsRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTrustBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await client.PostAsJsonAsync($"{TrustLists}/sync", new { source = "us" });
        using var number = await client.PostAsJsonAsync($"{TrustLists}/sync", new { source = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, number.StatusCode);
        Assert.True((await unknown.ReadJsonAsync()).HasError("source"));
    }

    [Fact]
    public async Task Routes_AreGuarded_AndEachCompanyKeepsItsOwnAnchors()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigTrustGuardA");
        var foreign = await factory.SeedPurchasesWorldAsync("SigTrustGuardB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var certificate = SignatureCertificates.SelfSigned("Guarded");
        factory.Lists.Serve("eu", certificate.RawData);
        factory.Lists.Serve("ch", certificate.RawData);
        using var synced = await client.PostAsJsonAsync($"{TrustLists}/sync", new { });
        Assert.Equal(HttpStatusCode.OK, synced.StatusCode);

        using var readerList = await reader.GetAtAsync(TrustLists);
        using var readerSync = await reader.PostAsJsonAsync($"{TrustLists}/sync", new { });
        using var readerValidate = await UploadAsync(reader, "plain.pdf", Encoding.ASCII.GetBytes("%PDF-1.4\n%%EOF"));
        using var anonymousList = await anonymous.GetAtAsync(TrustLists);
        using var anonymousSync = await anonymous.PostAsJsonAsync($"{TrustLists}/sync", new { });
        using var anonymousValidate = await UploadAsync(anonymous, "plain.pdf", Encoding.ASCII.GetBytes("%PDF-1.4\n%%EOF"));
        using var foreignList = await outsider.GetAtAsync(TrustLists);

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(2, (await readerList.ReadJsonAsync()).GetProperty("data").GetProperty("total_anchors").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, readerSync.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerValidate.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousSync.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousValidate.StatusCode);
        Assert.Equal(0, (await foreignList.ReadJsonAsync()).GetProperty("data").GetProperty("total_anchors").GetInt32());
    }

    [Fact]
    public async Task Validator_JudgesTheSignaturesAgainstTheAnchorsOfTheCompany()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigValidate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var signer = SignatureCertificates.SelfSigned("Validator Signer");
        var p7m = SignatureCertificates.SignP7m(Content, signer);
        var pdf = SignatureCertificates.SignPdf(signer);

        using var before = await UploadAsync(client, "contract.pdf.p7m", p7m);
        var beforeData = (await before.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, before.StatusCode);
        Assert.Equal("indeterminate", beforeData.GetProperty("status").GetString());
        Assert.Equal(0, beforeData.GetProperty("trust_anchors").GetInt32());
        Assert.Equal("valid", beforeData.GetProperty("signatures")[0].GetProperty("integrity").GetString());
        Assert.False(beforeData.GetProperty("signatures")[0].GetProperty("trusted").GetBoolean());

        factory.Lists.Serve("eu", signer.RawData);
        factory.Lists.Serve("ch", signer.RawData);
        using var synced = await client.PostAsJsonAsync($"{TrustLists}/sync", new { });
        Assert.Equal(HttpStatusCode.OK, synced.StatusCode);

        using var cades = await UploadAsync(client, "contract.pdf.p7m", p7m);
        var cadesData = (await cades.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("valid", cadesData.GetProperty("status").GetString());
        Assert.Equal("cades", cadesData.GetProperty("format").GetString());
        Assert.Equal("contract.pdf.p7m", cadesData.GetProperty("file_name").GetString());
        Assert.Equal(64, cadesData.GetProperty("sha256").GetString()!.Length);
        Assert.Equal(2, cadesData.GetProperty("trust_anchors").GetInt32());
        Assert.True(cadesData.GetProperty("signatures")[0].GetProperty("trusted").GetBoolean());
        Assert.Equal(signer.Subject, cadesData.GetProperty("signatures")[0].GetProperty("trusted_by").GetString());

        using var pades = await UploadAsync(client, "contract.pdf", pdf);
        var padesData = (await pades.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("valid", padesData.GetProperty("status").GetString());
        Assert.Equal("pades", padesData.GetProperty("format").GetString());

        var tampered = (byte[])pdf.Clone();
        tampered[12] ^= 0x01;
        using var broken = await UploadAsync(client, "contract.pdf", tampered);
        Assert.Equal("invalid", (await broken.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        using var unsigned = await UploadAsync(client, "plain.pdf", Encoding.ASCII.GetBytes("%PDF-1.4\n1 0 obj\n<< >>\nendobj\n%%EOF"));
        Assert.Equal("no_signature", (await unsigned.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        using var xml = await UploadAsync(client, "invoice.xml", Encoding.UTF8.GetBytes("<invoice/>"));
        Assert.Equal("no_signature", (await xml.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        using var garbage = await UploadAsync(client, "broken.p7m", Encoding.ASCII.GetBytes("this is not a signed message"));
        var garbageData = (await garbage.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("unreadable", garbageData.GetProperty("status").GetString());
        Assert.False(string.IsNullOrEmpty(garbageData.GetProperty("error").GetString()));
    }

    [Fact]
    public async Task Validator_NeedsAFileOfAnAcceptedType()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigValidateBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var withoutFile = await client.PostAsync(Validator, new MultipartFormDataContent { { new StringContent("x"), "other" } });
        using var wrongType = await UploadAsync(client, "notes.txt", Encoding.ASCII.GetBytes("text"));
        using var json = await client.PostAsJsonAsync(Validator, new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, withoutFile.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True((await wrongType.ReadJsonAsync()).HasError("file"));
        Assert.Equal(HttpStatusCode.UnsupportedMediaType, json.StatusCode);
    }

    private static JsonElement SourceOf(JsonElement data, string source) =>
        data.GetProperty("sources").EnumerateArray().Single(s => string.Equals(s.GetProperty("source").GetString(), source, StringComparison.Ordinal));

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;

    private static async Task<HttpResponseMessage> UploadAsync(HttpClient client, string fileName, byte[] content)
    {
        using var form = new MultipartFormDataContent();
        var file = new ByteArrayContent(content);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        form.Add(file, "file", fileName);
        return await client.PostAsync(Validator, form);
    }
}
