// <copyright file="ArubaWebhookTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The public webhook Aruba calls, over HTTP: who may call it, what each call does, and how a repeated or failed call is kept.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaWebhookTests(ApiFactory factory) : IClassFixture<ApiFactory>, IDisposable
{
    private const string Webhooks = "/api/v1/webhooks/aruba/";
    private const string Settings = "/api/v1/settings/aruba";
    private const string SecretHeader = "X-Aruba-Webhook-Secret";

    private readonly List<HttpClient> _clients = [];
    private readonly HttpClient _anonymous = factory.CreateHttpsClient(handleCookies: false);

    /// <summary>A received invoice announced by Aruba is kept with its file and metadata; a repeated call is acknowledged and applied once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CreateInvoice_KeepsTheReceivedInvoiceOnce()
    {
        var setup = await ConfigureAsync("ArubaWhInvoice");
        var body = NewInvoice(setup.User, "IT09876543210_WH001.xml", "SDI-WH1", Invoice("WH-1"));

        using var accepted = await PostAsync(setup.Secret, "createInvoice", body);
        using var repeated = await PostAsync(setup.Secret, "createInvoice", body);
        var other = NewInvoice(setup.User, "IT09876543210_WH001.xml", "SDI-WH1", Invoice("WH-1-bis"));
        using var sameFile = await PostAsync(setup.Secret, "createInvoice", other);
        using var listed = await setup.Client.GetAtAsync(ArubaTestSupport.Root + "/invoices-in");
        var row = Assert.Single((await listed.DataAsync()).EnumerateArray());
        using var notifications = await setup.Client.GetAtAsync($"{ArubaTestSupport.Root}/invoices-in/{row.GetProperty("id").GetGuid()}/notifications");
        using var file = await setup.Client.GetAtAsync($"{ArubaTestSupport.Root}/invoices-in/{row.GetProperty("id").GetGuid()}/xml");

        var first = await accepted.DataAsync();
        Assert.Equal("processed", first.GetProperty("state").GetString());
        Assert.False(first.GetProperty("duplicate").GetBoolean());
        var second = await repeated.DataAsync();
        Assert.Equal("duplicate", second.GetProperty("state").GetString());
        Assert.True(second.GetProperty("duplicate").GetBoolean());
        Assert.Equal("processed", (await sameFile.DataAsync()).GetProperty("state").GetString());
        Assert.Equal("webhook", row.GetProperty("source").GetString());
        Assert.Equal("received", row.GetProperty("status").GetString());
        Assert.Equal("WH-1", row.GetProperty("invoice_number").GetString());
        Assert.Equal("SDI-WH1", row.GetProperty("sdi_id").GetString());
        Assert.Equal(JsonValueKind.Null, row.GetProperty("sync_error_code").ValueKind);
        var metadata = Assert.Single((await notifications.DataAsync()).EnumerateArray());
        Assert.Equal("MT", metadata.GetProperty("notify_type").GetString());
        Assert.Contains("FatturaElettronica", await file.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        var logs = await LogsAsync(setup.Tenant);
        Assert.Equal(2, logs.Count);
        Assert.All(logs, log => Assert.True(log.SignatureValid));
        Assert.All(logs, log => Assert.DoesNotContain(SecretHeader, log.Headers.Keys));
        Assert.Contains(logs, log => log.Payload!.Contains("SDI-WH1", StringComparison.Ordinal) && string.Equals(log.State, ArubaWebhookStates.Processed, StringComparison.Ordinal) && log.ProcessedAt is not null);
    }

    /// <summary>A file that is not an invoice is still kept, with the reason.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CreateInvoice_KeepsAFileThatCannotBeReadWithTheReason()
    {
        var setup = await ConfigureAsync("ArubaWhBroken");
        var body = NewInvoice(setup.User, "IT09876543210_WH002.xml.p7m", "SDI-WH2", "<not-an-invoice/>");

        using var accepted = await PostAsync(setup.Secret, "createInvoice", body);
        using var listed = await setup.Client.GetAtAsync(ArubaTestSupport.Root + "/invoices-in");

        Assert.Equal("processed", (await accepted.DataAsync()).GetProperty("state").GetString());
        var row = Assert.Single((await listed.DataAsync()).EnumerateArray());
        Assert.Equal("invalid_invoice_file", row.GetProperty("sync_error_code").GetString());
        Assert.True(row.GetProperty("is_signed").GetBoolean());
        Assert.Equal("01234567890", row.GetProperty("receiver").GetProperty("vat_code").GetString());
    }

    /// <summary>A notification is attached to the invoice it is about, and moves the state of an issued one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CreateNotification_AttachesTheNotificationToTheInvoice()
    {
        var setup = await ConfigureAsync("ArubaWhNotification");
        var invoice = await factory.AddTransmissionAsync(setup.Tenant, ArubaDirections.Out, t =>
        {
            t.SdiId = "SDI-WN1";
            t.Status = ArubaInvoiceStatuses.Sent;
        });
        var body = new Dictionary<string, object?>
        {
            ["username"] = setup.User,
            ["countryCode"] = "IT",
            ["vatCode"] = "01234567890",
            ["fiscalCode"] = "RSSMRA80A01H501U",
            ["inOut"] = "out",
            ["notifyType"] = "rc",
            ["sdiIdentification"] = "SDI-WN1",
            ["notifyFileName"] = "IT01_RC_001.xml",
            ["notifyXmlBase64"] = Base64("<RC/>"),
            ["notificationDate"] = "2026-03-02T10:00:00Z",
        };

        using var accepted = await PostAsync(setup.Secret, "createNotification", body);
        body["notifyFileName"] = "IT01_MC_001.xml";
        body["notifyType"] = "MC";
        body["inOut"] = "IN";
        body["notificationDate"] = null;
        using var unknownInvoice = await PostAsync(setup.Secret, "createNotification", body);
        using var detail = await setup.Client.GetAtAsync($"{ArubaTestSupport.Root}/invoices-out/{invoice.Id}");

        Assert.Equal("processed", (await accepted.DataAsync()).GetProperty("state").GetString());
        var shown = await detail.DataAsync();
        Assert.Equal("delivered", shown.GetProperty("status").GetString());
        var notification = Assert.Single(shown.GetProperty("notifications").EnumerateArray());
        Assert.Equal("RC", notification.GetProperty("notify_type").GetString());
        Assert.StartsWith("2026-03-02T10:00:00", notification.GetProperty("notified_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, unknownInvoice.StatusCode);
        var failed = Assert.Single(await LogsAsync(setup.Tenant), log => string.Equals(log.State, ArubaWebhookStates.Failed, StringComparison.Ordinal));
        Assert.Equal("Aruba invoice not found.", failed.Error);
        Assert.NotNull(failed.ProcessedAt);
    }

    /// <summary>The new state of an issued invoice is applied by its file name.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UpdateInvoiceStatus_MovesTheIssuedInvoice()
    {
        var setup = await ConfigureAsync("ArubaWhStatus");
        var sent = await factory.AddTransmissionAsync(setup.Tenant, ArubaDirections.Out, t =>
        {
            t.Filename = "OUT-SENT.xml";
            t.Status = ArubaInvoiceStatuses.Processing;
        });
        var broken = await factory.AddTransmissionAsync(setup.Tenant, ArubaDirections.Out, t =>
        {
            t.Filename = "OUT-BROKEN.xml";
            t.Status = ArubaInvoiceStatuses.Processing;
        });
        var account = new Dictionary<string, object?> { ["username"] = setup.User, ["countryCode"] = "IT", ["vatCode"] = "01234567890", ["fiscalCode"] = "RSSMRA80A01H501U" };

        using var ok = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?>(account) { ["invoiceFileName"] = "OUT-SENT.xml", ["sdiIdentification"] = "SDI-OK", ["status"] = "Inviata", ["updateDate"] = "2026-03-03T08:00:00Z" });
        using var repeated = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?>(account) { ["invoiceFileName"] = "OUT-SENT.xml", ["sdiIdentification"] = null, ["status"] = "Inviata" });
        using var failure = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?>(account) { ["invoiceFileName"] = "OUT-BROKEN.xml", ["sdiIdentification"] = null, ["status"] = "Errore Elaborazione", ["errorDescription"] = "Invalid file." });
        using var unknown = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?>(account) { ["invoiceFileName"] = "OUT-NONE.xml", ["sdiIdentification"] = null, ["status"] = "Inviata" });

        Assert.Equal("processed", (await ok.DataAsync()).GetProperty("state").GetString());
        Assert.Equal("processed", (await repeated.DataAsync()).GetProperty("state").GetString());
        Assert.Equal("processed", (await failure.DataAsync()).GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        var first = await factory.ReadRowAsync<ArubaTransmission>(sent.Id);
        Assert.Equal(ArubaInvoiceStatuses.Sent, first.Status);
        Assert.Equal("SDI-OK", first.SdiId);
        var second = await factory.ReadRowAsync<ArubaTransmission>(broken.Id);
        Assert.Equal(ArubaInvoiceStatuses.ProcessingError, second.Status);
        Assert.Equal("Invalid file.", second.StatusDescription);
    }

    /// <summary>The used space is rounded and kept on the configuration.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UpdateUsage_KeepsTheUsedSpace()
    {
        var setup = await ConfigureAsync("ArubaWhUsage");

        using var accepted = await PostAsync(setup.Secret, "updateUsage", new Dictionary<string, object?> { ["username"] = setup.User, ["maxSpaceKB"] = 1000, ["usedSpaceKB"] = 512.5 });
        using var configuration = await setup.Client.GetAtAsync(Settings);

        Assert.Equal("processed", (await accepted.DataAsync()).GetProperty("state").GetString());
        var data = await configuration.DataAsync();
        Assert.Equal(1000, data.GetProperty("max_space_kb").GetInt32());
        Assert.Equal(513, data.GetProperty("used_space_kb").GetInt32());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("last_usage_update_at").ValueKind);
    }

    /// <summary>The secret may be sent as a header, as a bearer token or in the query string; anything else is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhook_AcceptsTheSecretOfTheCompanyOnly()
    {
        var setup = await ConfigureAsync("ArubaWhAuth");
        var body = new Dictionary<string, object?> { ["username"] = setup.User, ["maxSpaceKB"] = 10, ["usedSpaceKB"] = 1 };

        using var header = await PostAsync(setup.Secret, "updateUsage", body);
        using var bearer = await SendAsync(_anonymous, "updateUsage", body, request => request.Headers.Add("Authorization", "Bearer " + setup.Secret));
        using var query = await SendAsync(_anonymous, "updateUsage?token=" + setup.Secret, body, _ => { });
        using var none = await SendAsync(_anonymous, "updateUsage", body, _ => { });
        using var wrong = await PostAsync("wrong-secret", "updateUsage", body);
        using var otherUser = await PostAsync(setup.Secret, "updateUsage", new Dictionary<string, object?> { ["username"] = "someone-else", ["maxSpaceKB"] = 10, ["usedSpaceKB"] = 1 });
        using var unknownEndpoint = await PostAsync(setup.Secret, "deleteEverything", body);
        using var off = await setup.Client.PutAsJsonAsync(Settings, new { environment = "demo", enabled = false });
        using var disabled = await PostAsync(setup.Secret, "updateUsage", body);

        Assert.Equal(HttpStatusCode.OK, header.StatusCode);
        Assert.Equal(HttpStatusCode.OK, bearer.StatusCode);
        Assert.Equal(HttpStatusCode.OK, query.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, none.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, otherUser.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownEndpoint.StatusCode);
        Assert.Equal(HttpStatusCode.OK, off.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, disabled.StatusCode);
    }

    /// <summary>After the secret is rotated only the new one works.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhook_StopsAcceptingARotatedSecret()
    {
        var setup = await ConfigureAsync("ArubaWhRotate");
        var body = new Dictionary<string, object?> { ["username"] = setup.User, ["maxSpaceKB"] = 10, ["usedSpaceKB"] = 1 };

        using var rotated = await setup.Client.PostJsonAsync(Settings + "/webhook-secret/rotate", new { });
        var fresh = (await rotated.DataAsync()).GetProperty("webhook_secret").GetString()!;
        using var old = await PostAsync(setup.Secret, "updateUsage", body);
        using var current = await PostAsync(fresh, "updateUsage", body);

        Assert.Equal(HttpStatusCode.Unauthorized, old.StatusCode);
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
    }

    /// <summary>The fields of each endpoint are validated, and the body must be a JSON object.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Webhook_ValidatesTheFieldsOfEachEndpoint()
    {
        var setup = await ConfigureAsync("ArubaWhInvalid");

        using var invoice = await PostAsync(setup.Secret, "createInvoice", new Dictionary<string, object?> { ["username"] = setup.User, ["countryCode"] = "ITA", ["invoiceXmlBase64"] = "%%%", ["metadataXmlBase64"] = string.Empty });
        using var notification = await PostAsync(setup.Secret, "createNotification", new Dictionary<string, object?> { ["username"] = setup.User, ["inOut"] = "SIDEWAYS", ["notifyXmlBase64"] = "%%%", ["notificationDate"] = "yesterday-ish" });
        using var missingDirection = await PostAsync(setup.Secret, "createNotification", new Dictionary<string, object?> { ["username"] = setup.User });
        using var status = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?> { ["username"] = setup.User, ["status"] = "Sospesa", ["updateDate"] = "not a date" });
        using var missingStatus = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?> { ["username"] = setup.User });
        using var withoutDescription = await PostAsync(setup.Secret, "updateInvoiceStatus", new Dictionary<string, object?> { ["username"] = setup.User, ["status"] = "Errore Elaborazione", ["invoiceFileName"] = "x.xml", ["sdiIdentification"] = null });
        using var usage = await PostAsync(setup.Secret, "updateUsage", new Dictionary<string, object?> { ["maxSpaceKB"] = "plenty", ["usedSpaceKB"] = -1 });
        using var missingUsage = await PostAsync(setup.Secret, "updateUsage", new Dictionary<string, object?> { ["username"] = setup.User });
        using var array = await SendRawAsync(_anonymous, "updateUsage", setup.Secret, "[1,2]");
        using var broken = await SendRawAsync(_anonymous, "updateUsage", setup.Secret, "{not json");

        AssertErrors(await invoice.ReadJsonAsync(), "countryCode", "vatCode", "fiscalCode", "sdiIdentification", "sdiInvoiceFileName", "invoiceXmlBase64", "sdiMetadataFileName", "metadataXmlBase64");
        AssertErrors(await notification.ReadJsonAsync(), "inOut", "notifyType", "sdiIdentification", "notifyFileName", "notifyXmlBase64", "notificationDate");
        AssertErrors(await missingDirection.ReadJsonAsync(), "inOut");
        AssertErrors(await status.ReadJsonAsync(), "invoiceFileName", "sdiIdentification", "status", "updateDate");
        AssertErrors(await missingStatus.ReadJsonAsync(), "status");
        AssertErrors(await withoutDescription.ReadJsonAsync(), "errorDescription");
        AssertErrors(await usage.ReadJsonAsync(), "username", "maxSpaceKB", "usedSpaceKB");
        AssertErrors(await missingUsage.ReadJsonAsync(), "maxSpaceKB", "usedSpaceKB");
        AssertErrors(await array.ReadJsonAsync(), "body");
        AssertErrors(await broken.ReadJsonAsync(), "body");
        Assert.Empty(await LogsAsync(setup.Tenant));
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        _anonymous.Dispose();
        _clients.ForEach(client => client.Dispose());
    }

    private static string Base64(string text) => Convert.ToBase64String(Encoding.UTF8.GetBytes(text));

    private static string Invoice(string number) => ArubaSimulatedInvoiceXml.Build("IT", "01234567890", null, number, new DateOnly(2026, 3, 1));

    private static Dictionary<string, object?> NewInvoice(string user, string name, string sdiId, string xml) => new()
    {
        ["username"] = user,
        ["countryCode"] = "IT",
        ["vatCode"] = "01234567890",
        ["fiscalCode"] = "RSSMRA80A01H501U",
        ["sdiIdentification"] = sdiId,
        ["sdiInvoiceFileName"] = name,
        ["invoiceXmlBase64"] = Base64(xml),
        ["sdiMetadataFileName"] = name.Replace(".xml", "_MT_00001.xml", StringComparison.Ordinal),
        ["metadataXmlBase64"] = Base64("<Metadati/>"),
    };

    private static void AssertErrors(JsonElement body, params string[] fields)
    {
        var errors = body.GetProperty("errors");
        foreach (var field in fields)
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }
    }

    private static Task<HttpResponseMessage> SendAsync(HttpClient client, string path, object body, Action<HttpRequestMessage> configure)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Webhooks + path) { Content = JsonContent.Create(body) };
        configure(request);
        return client.SendAsync(request);
    }

    private static Task<HttpResponseMessage> SendRawAsync(HttpClient client, string endpoint, string secret, string body)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, Webhooks + endpoint) { Content = new StringContent(body, Encoding.UTF8, "application/json") };
        request.Headers.Add(SecretHeader, secret);
        return client.SendAsync(request);
    }

    private async Task<WebhookSetup> ConfigureAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _clients.Add(client);
        var user = $"user-{world.Tenant:N}";
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = user, password = "pw" });
        var secret = (await saved.DataAsync()).GetProperty("webhook_secret").GetString()!;
        return new WebhookSetup(client, world.Tenant, user, secret);
    }

    private Task<HttpResponseMessage> PostAsync(string secret, string endpoint, object body) =>
        SendAsync(_anonymous, endpoint, body, request => request.Headers.Add(SecretHeader, secret));

    private Task<List<ArubaWebhookLog>> LogsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<ArubaWebhookLog>().IgnoreQueryFilters().AsNoTracking().Where(l => l.TenantId == tenant).OrderBy(l => l.CreatedAt).ToListAsync());

    private sealed record WebhookSetup(HttpClient Client, Guid Tenant, string User, string Secret);
}
