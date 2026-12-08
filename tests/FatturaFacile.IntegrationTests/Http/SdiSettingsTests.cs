// <copyright file="SdiSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SdiSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Channel = "/api/v1/settings/sdi-channel";
    private const string Settings = "/api/v1/settings/sdi";
    private const string Webhooks = "/api/v1/webhooks/sdi/gateways/";
    private const string Secret = "0123456789abcdef";

    [Fact]
    public async Task Channel_StoresItsSecretsEncrypted_AndNeverReturnsThem()
    {
        var world = await factory.SeedSdiWorldAsync("SdiChannel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await client.PutAsJsonAsync(Channel, new
        {
            channel = "acube",
            environment = "sandbox",
            pec_email = "company@pec.it",
            pec_smtp_host = "8.8.8.8",
            pec_smtp_port = 465,
            pec_username = "user",
            pec_password = "mail-password",
            pec_address = "SDI24@pec.fatturapa.it",
            credentials = new { email = "api@example.com", password = "api-password" },
            webhook_secret = Secret,
            zero_rate_nature = "N2.2",
            sign_outgoing = true,
            ade_telematic_address_registered = 1,
            ade_conservation_agreement_at = "2026-01-02",
        });
        using var read = await client.GetAtAsync(Channel);

        var body = await read.Content.ReadAsStringAsync();
        var data = (await read.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Tenants.AsNoTracking().SingleAsync(t => t.Id == world.Tenant));
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal("acube", data.GetProperty("channel").GetString());
        Assert.Equal("sandbox", data.GetProperty("environment").GetString());
        Assert.True(data.GetProperty("pec_password_set").GetBoolean());
        Assert.Equal("sdi24@pec.fatturapa.it", data.GetProperty("pec_address").GetString());
        Assert.Equal(["email", "password"], data.GetProperty("credentials_set").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal("N2.2", data.GetProperty("zero_rate_nature").GetString());
        Assert.Equal("2026-01-02", data.GetProperty("ade_conservation_agreement_at").GetString());
        Assert.EndsWith(Webhooks + world.Tenant, data.GetProperty("webhook_url").GetString(), StringComparison.Ordinal);
        Assert.DoesNotContain("mail-password", body, StringComparison.Ordinal);
        Assert.DoesNotContain("api-password", body, StringComparison.Ordinal);
        Assert.DoesNotContain(Secret, body, StringComparison.Ordinal);
        Assert.NotEqual("mail-password", stored.SdiPecPassword);
        Assert.DoesNotContain("api-password", stored.SdiApiCredentials, StringComparison.Ordinal);
        Assert.NotEqual(Secret, stored.SdiWebhookSecret);
    }

    [Fact]
    public async Task Channel_ValidatesItsFields_AndIsForOwnersAndAdministrators()
    {
        var world = await factory.SeedSdiWorldAsync("SdiChannelInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var invalid = await client.PutAsJsonAsync(Channel, new { channel = "pec", pec_smtp_host = "127.0.0.1", pec_smtp_port = 26, sign_outgoing = "yes" });
        using var empty = await client.PutAsJsonAsync(Channel, new { });
        using var forbiddenRead = await reader.GetAtAsync(Channel);
        using var forbiddenWrite = await reader.PutAsJsonAsync(Channel, new { channel = "manual" });
        using var forbiddenPoll = await reader.PostAsync(new Uri(Channel + "/poll", UriKind.Relative), null);
        using var forbiddenList = await reader.GetAtAsync(Channel + "/quarantine");
        using var unauthenticated = await anonymous.GetAtAsync(Channel);

        var errors = await invalid.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "pec_email", "pec_imap_host", "pec_username", "pec_smtp_host", "pec_smtp_port", "sign_outgoing" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.True((await empty.ReadJsonAsync()).HasError("channel"));
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPoll.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    [Fact]
    public async Task Channel_ReplaysAnIdempotentUpdate()
    {
        var world = await factory.SeedSdiWorldAsync("SdiChannelIdempotent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await SendKeyedAsync(client, new { channel = "local" });
        using var replay = await SendKeyedAsync(client, new { channel = "local" });
        using var reused = await SendKeyedAsync(client, new { channel = "manual" });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal("idempotency_key_reused", (await reused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Poll_AnswersAcceptedAndRecordsTheRead()
    {
        var world = await factory.SeedSdiWorldAsync("SdiPoll");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var poll = await client.PostAsync(new Uri(Channel + "/poll", UriKind.Relative), null);
        using var read = await client.GetAtAsync(Channel);

        Assert.Equal(HttpStatusCode.Accepted, poll.StatusCode);
        Assert.Equal(JsonValueKind.String, (await read.ReadJsonAsync()).GetProperty("data").GetProperty("last_poll_at").ValueKind);
    }

    [Fact]
    public async Task Quarantine_IsListedPerTenant_AndCannotBeReadAgain()
    {
        var world = await factory.SeedSdiWorldAsync("SdiQuarantine");
        var own = await AddQuarantinedAsync(world.Tenant);
        var foreign = await AddQuarantinedAsync(world.Foreign);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var list = await client.GetAtAsync(Channel + "/quarantine");
        using var retry = await client.PostAsync(new Uri($"{Channel}/quarantine/{own}/retry", UriKind.Relative), null);
        using var other = await client.PostAsync(new Uri($"{Channel}/quarantine/{foreign}/retry", UriKind.Relative), null);

        var entry = Assert.Single((await list.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(own.ToString(), entry.GetProperty("id").GetString());
        Assert.Equal("bad", entry.GetProperty("payload").GetProperty("reasons")[0].GetString());
        Assert.False(entry.TryGetProperty("raw_content", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, retry.StatusCode);
        Assert.True((await retry.ReadJsonAsync()).HasError("log"));
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Webhook_AcceptsTheProviderSecretOnly()
    {
        var world = await factory.SeedSdiWorldAsync("SdiWebhook");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = Webhooks + world.Tenant;

        using var offline = await anonymous.PostAsync(new Uri(path, UriKind.Relative), null);
        using var configured = await client.PutAsJsonAsync(Channel, new { channel = "openapi", webhook_secret = Secret });
        using var genuine = await anonymous.PostAsync(new Uri(path + "?token=" + Secret, UriKind.Relative), new StringContent("<x/>", Encoding.UTF8, "application/xml"));
        using var forged = await anonymous.PostAsync(new Uri(path + "?token=wrong", UriKind.Relative), null);
        using var unknown = await anonymous.PostAsync(new Uri(Webhooks + Guid.CreateVersion7(), UriKind.Relative), null);

        Assert.Equal(HttpStatusCode.NotFound, offline.StatusCode);
        Assert.Equal(HttpStatusCode.OK, configured.StatusCode);
        Assert.Equal(HttpStatusCode.Accepted, genuine.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, forged.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Configuration_SavesJsonAndACertificateUpload()
    {
        var world = await factory.SeedSdiWorldAsync("SdiSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var defaults = await client.GetAtAsync(Settings);
        using var saved = await client.PutAsJsonAsync(Settings, new { default_codice_destinatario = "ABC1234", signature_mode = "local_pkcs12", sandbox_simulator_enabled = true });
        using var upload = await client.PutAsync(new Uri(Settings, UriKind.Relative), new MultipartFormDataContent
        {
            { new ByteArrayContent([1, 2, 3]), "certificate", "company.p12" },
            { new StringContent("pw"), "certificate_password" },
            { new StringContent("1"), "legal_archiving_enabled" },
        });
        using var read = await client.GetAtAsync(Settings);
        using var forbidden = await reader.PutAsJsonAsync(Settings, new { });

        Assert.False((await defaults.ReadJsonAsync()).GetProperty("data").GetProperty("has_certificate").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, upload.StatusCode);
        var data = (await read.ReadJsonAsync()).GetProperty("data");
        Assert.True(data.GetProperty("has_certificate").GetBoolean());
        Assert.True(data.GetProperty("legal_archiving_enabled").GetBoolean());
        Assert.True(data.GetProperty("sandbox_simulator_enabled").GetBoolean());
        Assert.Equal("ABC1234", data.GetProperty("default_codice_destinatario").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var certificate = await factory.InGlobalScopeAsync(ctx => ctx.Set<SdiConfiguration>().IgnoreQueryFilters().Where(c => c.TenantId == world.Tenant).Select(c => c.EncryptedCertificate).SingleAsync());
        Assert.DoesNotContain("pkcs12", certificate, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Configuration_RefusesInvalidBodies()
    {
        var world = await factory.SeedSdiWorldAsync("SdiSettingsInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var fields = await client.PutAsJsonAsync(Settings, new { transmitter_country_code = "ITA", auto_sign_on_send = "maybe" });
        using var text = await client.PutAsJsonAsync(Settings, new { certificate = "abc" });
        using var textField = await client.PutAsync(new Uri(Settings, UriKind.Relative), new MultipartFormDataContent { { new StringContent("abc"), "certificate" } });
        using var noPassword = await client.PutAsync(new Uri(Settings, UriKind.Relative), new MultipartFormDataContent { { new ByteArrayContent([1]), "certificate", "c.p12" } });
        using var big = await client.PutAsync(new Uri(Settings, UriKind.Relative), new MultipartFormDataContent { { new ByteArrayContent(new byte[600 * 1024]), "certificate", "c.p12" } });
        using var broken = await client.PutAsync(new Uri(Settings, UriKind.Relative), new StringContent("{", Encoding.UTF8, "application/json"));

        var errors = await fields.ReadJsonAsync();
        Assert.True(errors.HasError("transmitter_country_code"));
        Assert.True(errors.HasError("auto_sign_on_send"));
        Assert.True((await text.ReadJsonAsync()).HasError("certificate"));
        Assert.True((await textField.ReadJsonAsync()).HasError("certificate"));
        Assert.True((await noPassword.ReadJsonAsync()).HasError("certificate_password"));
        Assert.True((await big.ReadJsonAsync()).HasError("certificate"));
        Assert.Equal(HttpStatusCode.BadRequest, broken.StatusCode);
    }

    private static Task<HttpResponseMessage> SendKeyedAsync(HttpClient client, object body)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, Channel) { Content = System.Net.Http.Json.JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", "sdi-channel-1");
        return client.SendAsync(request);
    }

    private Task<Guid> AddQuarantinedAsync(Guid tenant) => factory.InGlobalScopeAsync(async ctx =>
    {
        var log = new SdiInboundLog("pec", "QUARANTINED", Guid.NewGuid().ToString("N"), SdiInboundStatuses.Quarantined);
        log.AssignTenant(tenant);
        log.KeepOriginal("uid:1", "AAAA", "bad", signatureVerified: false, new Dictionary<string, JsonElement>(StringComparer.Ordinal)
        {
            ["reasons"] = JsonSerializer.SerializeToElement(new[] { "bad" }),
        });
        ctx.Add(log);
        await ctx.SaveChangesAsync();
        return log.Id;
    });
}
