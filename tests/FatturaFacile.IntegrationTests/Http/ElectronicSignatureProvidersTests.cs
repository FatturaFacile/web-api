// <copyright file="ElectronicSignatureProvidersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SignatureTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The provider configurations of the electronic signature module: the credentials that are sealed and never returned, the
/// certificate, the default, the test, the delete and the way an envelope picks its provider.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class ElectronicSignatureProvidersTests(SignatureFactory factory) : IClassFixture<SignatureFactory>
{
    private const string Providers = Root + "/providers";

    [Fact]
    public async Task Provider_IsCreatedListedChangedTestedAndDeleted_WithoutEverReturningTheCredentials()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Providers, Body("Main", ("is_default", true), ("credentials", new { api_key = "k1-secret", region = "eu" }), ("settings", new { base_url = "https://sign.example.test", endpoints = new { sign = "/v1/sign" } })));
        var text = await created.Content.ReadAsStringAsync();
        var data = JsonSerializer.Deserialize<JsonElement>(text).GetProperty("data");
        var id = data.GetProperty("id").GetString()!;

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.DoesNotContain("k1-secret", text, StringComparison.Ordinal);
        Assert.Equal(["api_key", "region"], data.GetProperty("configured_credentials").EnumerateArray().Select(n => n.GetString()));
        Assert.Equal("https://sign.example.test", data.GetProperty("settings").GetProperty("base_url").GetString());
        Assert.Equal("/v1/sign", data.GetProperty("settings").GetProperty("endpoints").GetProperty("sign").GetString());
        Assert.True(data.GetProperty("is_default").GetBoolean());
        Assert.False(data.GetProperty("has_certificate").GetBoolean());
        Assert.Equal(JsonValueKind.String, data.GetProperty("created_at").ValueKind);
        Assert.Equal("native", data.GetProperty("provider").GetString());

        using var changed = await client.PutAsJsonAsync($"{Providers}/{id}", Body("Renamed", ("credentials", new { api_key = string.Empty, token = "t2-secret" }), ("provider", null)));
        var changedData = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("Renamed", changedData.GetProperty("name").GetString());
        Assert.Equal(["api_key", "region", "token"], changedData.GetProperty("configured_credentials").EnumerateArray().Select(n => n.GetString()));
        Assert.True(IsNull(changedData, "settings"));
        Assert.False(changedData.GetProperty("is_default").GetBoolean());

        using var tested = await client.PostAsJsonAsync($"{Providers}/{id}/test", new { });
        var testedData = (await tested.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, tested.StatusCode);
        Assert.Equal("ok", testedData.GetProperty("last_test_status").GetString());
        Assert.Equal(JsonValueKind.String, testedData.GetProperty("last_tested_at").ValueKind);
        Assert.False(string.IsNullOrEmpty(testedData.GetProperty("last_test_message").GetString()));

        using var list = await client.GetAtAsync(Providers);
        Assert.Contains((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));

        using var deleted = await client.DeleteAtAsync($"{Providers}/{id}");
        using var gone = await client.DeleteAtAsync($"{Providers}/{id}");
        using var afterList = await client.GetAtAsync(Providers);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.DoesNotContain((await afterList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
    }

    [Fact]
    public async Task Provider_OnlyOneConfigurationIsTheDefault_AndTheDefaultMustBeActive()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvDefault");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var first = await CreateAsync(client, Body("First", ("is_default", true)));
        var second = await CreateAsync(client, Body("Second", ("is_default", true)));
        using var list = await client.GetAtAsync(Providers);
        var rows = (await list.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();

        Assert.False(rows.Single(r => string.Equals(r.Id(), first, StringComparison.Ordinal)).GetProperty("is_default").GetBoolean());
        Assert.True(rows.Single(r => string.Equals(r.Id(), second, StringComparison.Ordinal)).GetProperty("is_default").GetBoolean());
        Assert.Equal(second, rows[0].Id());

        using var inactive = await client.PostAsJsonAsync(Providers, Body("Off", ("is_default", true), ("is_active", false)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal("signature_default_provider_inactive", await CodeOfAsync(inactive));
    }

    [Fact]
    public async Task Provider_TestOfAnotherProvider_ChecksTheSettingsButNeverCallsOut()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvTest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var noUrl = await CreateAsync(client, Body("No url", ("provider", "swisscom")));
        var noCredentials = await CreateAsync(client, Body("No credentials", ("provider", "swisscom"), ("settings", new { base_url = "https://sign.example.test" })));
        var complete = await CreateAsync(client, Body("Complete", ("provider", "namirial"), ("credentials", new { token = "t" }), ("settings", new { base_url = "https://sign.example.test" })));

        foreach (var (id, expected) in new[] { (noUrl, "base URL"), (noCredentials, "credentials"), (complete, "no adapter") })
        {
            using var response = await client.PostAsJsonAsync($"{Providers}/{id}/test", new { });
            var data = (await response.ReadJsonAsync()).GetProperty("data");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Equal("failed", data.GetProperty("last_test_status").GetString());
            Assert.Contains(expected, data.GetProperty("last_test_message").GetString(), StringComparison.Ordinal);
        }
    }

    [Fact]
    public async Task Provider_StoresTheCertificate_AfterOpeningItWithItsPassword()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvCert");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var certificate = Pkcs12("pw-1");

        using var created = await SendFormAsync(client, HttpMethod.Post, Providers, Form("Signing", certificate, "pw-1"));
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        var id = data.GetProperty("id").GetString()!;
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.True(data.GetProperty("has_certificate").GetBoolean());
        Assert.True(data.GetProperty("is_sandbox").GetBoolean());
        Assert.Equal(["api_key"], data.GetProperty("configured_credentials").EnumerateArray().Select(n => n.GetString()));
        Assert.Equal("https://sign.example.test", data.GetProperty("settings").GetProperty("base_url").GetString());

        using var wrongPassword = await SendFormAsync(client, HttpMethod.Post, Providers, Form("Wrong", certificate, "other"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongPassword.StatusCode);
        Assert.Equal("signature_certificate_unreadable", await CodeOfAsync(wrongPassword));

        using var noKey = await SendFormAsync(client, HttpMethod.Post, Providers, Form("No key", CertificateWithoutKey(), "pw-1"));
        Assert.Equal("signature_certificate_unreadable", await CodeOfAsync(noKey));

        using var noPassword = await SendFormAsync(client, HttpMethod.Post, Providers, Form("No password", certificate, password: null));
        Assert.True((await noPassword.ReadJsonAsync()).HasError("certificate_password"));

        using var badExtension = await SendFormAsync(client, HttpMethod.Post, Providers, Form("Pem", certificate, "pw-1", fileName: "cert.pem"));
        Assert.True((await badExtension.ReadJsonAsync()).HasError("certificate"));

        using var replaced = await SendFormAsync(client, HttpMethod.Put, $"{Providers}/{id}", Form("Signing 2", Pkcs12("pw-2"), "pw-2"));
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal("Signing 2", (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());

        using var kept = await client.PutAsJsonAsync($"{Providers}/{id}", Body("Signing 3"));
        Assert.True((await kept.ReadJsonAsync()).GetProperty("data").GetProperty("has_certificate").GetBoolean());

        using var deleted = await client.DeleteAtAsync($"{Providers}/{id}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Provider_RefusesInvalidBodies_WithTheFieldErrors()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Providers, new { });
        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        foreach (var key in new[] { "provider", "jurisdiction", "name", "is_sandbox", "is_active", "is_default" })
        {
            Assert.True(emptyBody.HasError(key), key);
        }

        using var bad = await client.PostAsJsonAsync(Providers, new
        {
            provider = "carrier",
            jurisdiction = "MARS",
            name = new string('n', 161),
            credentials = new { token = new string('c', 8001) },
            settings = new { base_url = "http://insecure.test", endpoints = new { sign = new string('e', 201) } },
            is_sandbox = "maybe",
            is_active = true,
            is_default = false,
        });
        var badBody = await bad.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var key in new[] { "provider", "jurisdiction", "name", "credentials.token", "settings.base_url", "settings.endpoints.sign", "is_sandbox" })
        {
            Assert.True(badBody.HasError(key), key);
        }

        using var typed = await client.PostAsJsonAsync(Providers, new { provider = "native", jurisdiction = "BOTH", name = "T", credentials = new { token = 5 }, is_sandbox = true, is_active = true, is_default = false });
        Assert.True((await typed.ReadJsonAsync()).HasError("credentials.token"));
        using var missing = await client.PutAsJsonAsync($"{Providers}/{Guid.NewGuid()}", Body("Missing"));
        using var missingTest = await client.PostAsJsonAsync($"{Providers}/{Guid.NewGuid()}/test", new { });
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingTest.StatusCode);
        Assert.Equal("signature_provider_not_found", await CodeOfAsync(missing));
    }

    [Fact]
    public async Task Provider_Create_WithAnIdempotencyKey_ReplaysTheFirstResult()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "sigprov-" + Guid.NewGuid().ToString("N");

        using var first = await client.SendIdempotentAsync(HttpMethod.Post, Providers, Body("Once"), key);
        using var replay = await client.SendIdempotentAsync(HttpMethod.Post, Providers, Body("Once"), key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(
            (await first.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString(),
            (await replay.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString());
    }

    [Fact]
    public async Task Envelope_UsesTheProviderAsked_OrTheDefault_AndRefusesTheOnesItCannotRun()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvEnvelope");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var standard = await CreateAsync(client, Body("Standard", ("is_default", true)));
        var europe = await CreateAsync(client, Body("Europe", ("jurisdiction", "EU"), ("is_sandbox", false)));
        var off = await CreateAsync(client, Body("Off", ("is_active", false)));
        var remote = await CreateAsync(client, Body("Remote", ("provider", "swisscom")));

        var byDefault = await client.CreateEnvelopeAsync(Recipient(0, "Default", Mail("default")), send: false);
        Assert.Equal(standard, byDefault.GetProperty("provider_config_id").GetString());
        Assert.True(byDefault.GetProperty("sandbox").GetBoolean());

        using var asked = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Asked", Mail("asked")), send: false, extra: ("provider_config_id", europe)));
        var askedData = (await asked.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, asked.StatusCode);
        Assert.Equal(europe, askedData.GetProperty("provider_config_id").GetString());
        Assert.False(askedData.GetProperty("sandbox").GetBoolean());

        using var mismatch = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Swiss", Mail("swiss")), send: false, extra: [("provider_config_id", europe), ("jurisdiction", "ZertES")]));
        Assert.Equal("signature_provider_jurisdiction_mismatch", await CodeOfAsync(mismatch));

        using var inactive = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Off", Mail("off")), send: false, extra: ("provider_config_id", off)));
        Assert.Equal("signature_provider_inactive", await CodeOfAsync(inactive));

        using var unsupported = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Remote", Mail("remote")), send: false, extra: ("provider_config_id", remote)));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal("signature_provider_not_supported", await CodeOfAsync(unsupported));

        using var unknown = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Ghost", Mail("ghost")), send: false, extra: ("provider_config_id", Guid.NewGuid().ToString())));
        Assert.Equal("signature_provider_not_found", await CodeOfAsync(unknown));
    }

    [Fact]
    public async Task Provider_CannotBeDeletedWhileAnOpenEnvelopeUsesIt()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvInUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var config = await CreateAsync(client, Body("Busy"));
        using var created = await client.PostEnvelopeAsync(UploadFields(Recipient(0, "Busy", Mail("busy")), send: false, extra: ("provider_config_id", config)));
        var envelopeId = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;

        using var blocked = await client.DeleteAtAsync($"{Providers}/{config}");
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal("signature_provider_in_use", await CodeOfAsync(blocked));

        using var voided = await client.PostAsJsonAsync($"{Root}/envelopes/{envelopeId}/void", new { });
        Assert.Equal(HttpStatusCode.OK, voided.StatusCode);
        using var deleted = await client.DeleteAtAsync($"{Providers}/{config}");
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
    }

    [Fact]
    public async Task Routes_AreGuarded_AndOtherTenantsCannotSeeTheProviders()
    {
        var world = await factory.SeedPurchasesWorldAsync("SigProvGuardA");
        var foreign = await factory.SeedPurchasesWorldAsync("SigProvGuardB");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var outsider = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var id = await CreateAsync(client, Body("Guarded"));

        using var readerList = await reader.GetAtAsync(Providers);
        using var readerCreate = await reader.PostAsJsonAsync(Providers, Body("Reader"));
        using var readerUpdate = await reader.PutAsJsonAsync($"{Providers}/{id}", Body("Reader"));
        using var readerDelete = await reader.DeleteAtAsync($"{Providers}/{id}");
        using var readerTest = await reader.PostAsJsonAsync($"{Providers}/{id}/test", new { });
        using var anonymousList = await anonymous.GetAtAsync(Providers);
        using var foreignUpdate = await outsider.PutAsJsonAsync($"{Providers}/{id}", Body("Foreign"));
        using var foreignDelete = await outsider.DeleteAtAsync($"{Providers}/{id}");
        using var foreignTest = await outsider.PostAsJsonAsync($"{Providers}/{id}/test", new { });
        using var foreignList = await outsider.GetAtAsync(Providers);

        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerTest.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTest.StatusCode);
        Assert.DoesNotContain((await foreignList.ReadJsonAsync()).GetProperty("data").EnumerateArray(), row => string.Equals(row.Id(), id, StringComparison.Ordinal));
    }

    private static string Mail(string tag) => $"{tag}-{Guid.NewGuid():N}@sign.test";

    private static bool IsNull(JsonElement element, string name) =>
        !element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null;

    private static Dictionary<string, object?> Body(string name, params (string Key, object? Value)[] overrides)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["provider"] = "native",
            ["jurisdiction"] = "BOTH",
            ["name"] = name,
            ["credentials"] = null,
            ["settings"] = null,
            ["is_sandbox"] = true,
            ["is_active"] = true,
            ["is_default"] = false,
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return body;
    }

    private static async Task<string> CreateAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Providers, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetString()!;
    }

    private static async Task<string> CodeOfAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;

    private static Task<HttpResponseMessage> SendFormAsync(HttpClient client, HttpMethod method, string path, MultipartFormDataContent form) =>
        client.SendAsync(new HttpRequestMessage(method, path) { Content = form });

    private static MultipartFormDataContent Form(string name, byte[] certificate, string? password, string fileName = "signing.p12")
    {
        var form = new MultipartFormDataContent
        {
            { new StringContent("native"), "provider" },
            { new StringContent("BOTH"), "jurisdiction" },
            { new StringContent(name), "name" },
            { new StringContent("secret-key"), "credentials[api_key]" },
            { new StringContent("https://sign.example.test"), "settings[base_url]" },
            { new StringContent("true"), "is_sandbox" },
            { new StringContent("1"), "is_active" },
            { new StringContent("0"), "is_default" },
        };
        if (password is not null)
        {
            form.Add(new StringContent(password), "certificate_password");
        }

        var file = new ByteArrayContent(certificate);
        file.Headers.ContentType = new MediaTypeHeaderValue("application/x-pkcs12");
        form.Add(file, "certificate", fileName);
        return form;
    }

    private static byte[] Pkcs12(string password)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Test signer", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));
        return certificate.Export(X509ContentType.Pfx, password);
    }

    private static byte[] CertificateWithoutKey()
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=Public only", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        using var certificate = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddDays(-1), DateTimeOffset.UtcNow.AddDays(30));
        using var publicOnly = X509CertificateLoader.LoadCertificate(certificate.Export(X509ContentType.Cert));
        return publicOnly.Export(X509ContentType.Pkcs12, "pw-1");
    }
}
