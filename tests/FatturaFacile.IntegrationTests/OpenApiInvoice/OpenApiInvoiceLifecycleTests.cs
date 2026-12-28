// <copyright file="OpenApiInvoiceLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

#pragma warning disable JSON002 // The callback bodies are JSON literals on purpose.

/// <summary>Import, refresh, downloads, retry, responses, callbacks and dashboard over HTTP, against a fake provider.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OpenApiInvoiceLifecycleTests(OpenApiInvoiceApiFactory factory) : IClassFixture<OpenApiInvoiceApiFactory>
{
    private const string Root = "/api/v1/openapi-invoice";
    private const string Token = "sandbox-token-1234";
    private const string Xml = "<FatturaElettronica><FatturaElettronicaBody><DatiGenerali><DatiGeneraliDocumento><Data>2026-03-01</Data><Numero>R-1</Numero></DatiGeneraliDocumento></DatiGenerali></FatturaElettronicaBody></FatturaElettronica>";

    private OaiTransmissionRunner Runner => factory.Services.GetRequiredService<OaiTransmissionRunner>();

    /// <summary>An imported and a simulated invoice are recorded; the documents are downloaded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ImportSimulateAndDownload()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiLifeA");
        var other = await factory.SeedCatalogWorldAsync("OaiLifeB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));

        using var invalid = await owner.PostJsonAsync($"{Root}/invoices/import", new { details = new { sdi_status = "NOPE" } });
        using var forbidden = await reader.PostJsonAsync($"{Root}/invoices/import", new { invoice = Xml });
        using var noReceiver = await owner.PostJsonAsync($"{Root}/invoices/simulate-supplier", new { });
        var imported = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/import", new { invoice = Xml }), HttpStatusCode.Created);
        var simulated = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/simulate-supplier", new { fiscal_id = "01234567890" }), HttpStatusCode.Created);
        var path = $"{Root}/invoices/{imported.GetProperty("id").GetGuid()}";
        using var pdf = await owner.GetAtAsync($"{path}/download/pdf");
        using var xml = await owner.GetAtAsync($"{path}/download/xml");
        using var hidden = await stranger.GetAtAsync($"{path}/download/pdf");
        using var noAttachment = await owner.GetAtAsync($"{path}/attachments/0");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReceiver.StatusCode);
        Assert.Equal("outgoing", imported.GetProperty("direction").GetString());
        Assert.True(simulated.GetProperty("simulated").GetBoolean());
        Assert.Equal("incoming", simulated.GetProperty("direction").GetString());
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("%PDF", await pdf.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType?.MediaType);
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, noAttachment.StatusCode);
    }

    /// <summary>A refresh fetches the attachments once; a French invoice takes a lifecycle response.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RefreshAttachmentsAndResponse()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiLifeC");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        factory.Provider.AddInvoice("FR", "fr-life-1", "RECEIVED");
        _ = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/sync", new { country = "FR" }));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/invoices?country=FR"));
        var path = $"{Root}/invoices/{listed[0].GetProperty("id").GetGuid()}";

        var refreshed = await DataAsync(await owner.PostJsonAsync($"{path}/refresh", new { }));
        var calls = factory.Files.Calls;
        using var file = await owner.GetAtAsync($"{path}/attachments/0");
        using var badStatus = await owner.PostJsonAsync($"{path}/response", new { status = "maybe" });
        var answered = await DataAsync(await owner.PostJsonAsync($"{path}/response", new { status = "accepted", reason = string.Empty }));
        using var noPdf = await owner.GetAtAsync($"{path}/download/pdf");
        using var notFailed = await owner.PostJsonAsync($"{path}/retry", new { });

        Assert.True(refreshed.GetProperty("attachments")[0].GetProperty("stored").GetBoolean());
        Assert.Equal("abc", await file.Content.ReadAsStringAsync());
        Assert.Equal(calls, factory.Files.Calls);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Contains(answered.GetProperty("events").EnumerateArray(), e => string.Equals(e.GetProperty("external_status").GetString(), "accepted", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.NotFound, noPdf.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notFailed.StatusCode);
    }

    /// <summary>A refused transmission is retried; one that may have been delivered needs a confirmation.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Retry_NeverSendsTwiceUnasked()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiLifeD");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var queued = await DataAsync(await owner.PostJsonAsync($"{Root}/invoices/italian", new { xml = Xml }), HttpStatusCode.Accepted);
        var path = $"{Root}/invoices/{queued.GetProperty("id").GetGuid()}";
        _ = await Runner.RunAsync(CancellationToken.None);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));

        using var notSent = await owner.PostJsonAsync($"{path}/refresh", new { });
        var again = await DataAsync(await owner.PostJsonAsync($"{path}/retry", new { }), HttpStatusCode.Accepted);
        using var twice = await owner.PostJsonAsync($"{path}/retry", new { });
        factory.Provider.FailWith = HttpStatusCode.BadGateway;
        _ = await Runner.RunAsync(CancellationToken.None);
        factory.Provider.FailWith = null;
        using var unknown = await owner.PostJsonAsync($"{path}/retry", new { });
        var confirmed = await DataAsync(await owner.PostJsonAsync($"{path}/retry", new { confirm_not_delivered = true }), HttpStatusCode.Accepted);
        _ = await Runner.RunAsync(CancellationToken.None);
        var shown = await DataAsync(await owner.GetAtAsync(path));

        Assert.Equal(HttpStatusCode.Conflict, notSent.StatusCode);
        Assert.Equal("QUEUED", again.GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.Conflict, twice.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, unknown.StatusCode);
        Assert.Equal("QUEUED", confirmed.GetProperty("state").GetString());
        Assert.Equal("NEW", shown.GetProperty("state").GetString());
    }

    /// <summary>Stored callbacks are applied by the worker, can be applied again, and are counted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Callbacks_AreApplied()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiLifeE");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateClient();
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var rotated = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/rotate-webhook-secret", new { }));
        var secret = rotated.GetProperty("webhook_secret").GetString()!;
        var hook = new Uri(rotated.GetProperty("webhook_url").GetString()!).AbsolutePath;

        _ = await SendAsync(anonymous, hook, secret, """{"event":"supplier-invoice","data":{"id":"hook-1","state":"RECEIVED","document_number":"H-1"}}""");
        _ = await SendAsync(anonymous, hook, secret, """{"event":"receipt-error","data":{"id":"hook-2","fiscal_id":"01234567890"}}""");
        var applied = await Runner.ApplyCallbacksAsync(CancellationToken.None);
        var invoices = await DataAsync(await owner.GetAtAsync($"{Root}/invoices?document_number=H-1"));
        var receipts = await DataAsync(await owner.GetAtAsync($"{Root}/receipts/receipt"));
        var events = await DataAsync(await owner.GetAtAsync($"{Root}/webhook-events?status=processed"));
        var reprocessed = await DataAsync(await owner.PostJsonAsync($"{Root}/webhook-events/{events[0].GetProperty("id").GetGuid()}/reprocess", new { }));
        using var missing = await owner.PostJsonAsync($"{Root}/webhook-events/{Guid.NewGuid()}/reprocess", new { });
        var dashboard = await DataAsync(await owner.GetAtAsync($"{Root}/dashboard"));

        Assert.True(applied >= 2);
        Assert.Equal("incoming", invoices[0].GetProperty("direction").GetString());
        Assert.Equal("failed", receipts[0].GetProperty("status").GetString());
        Assert.Equal(2, events.GetArrayLength());
        Assert.Equal("processed", reprocessed.GetProperty("status").GetString());
        Assert.Equal(2, reprocessed.GetProperty("attempts").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(1, dashboard.GetProperty("invoices_by_state").GetProperty("RECEIVED").GetInt32());
        Assert.Equal(1, dashboard.GetProperty("receipts_by_status").GetProperty("failed").GetInt32());
        Assert.Equal(2, dashboard.GetProperty("webhooks_received").GetInt32());
        Assert.Equal(0, dashboard.GetProperty("api_calls_failed_24h").GetInt32());
    }

    private static async Task<HttpStatusCode> SendAsync(HttpClient client, string path, string secret, string json)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
        request.Headers.Add("X-Webhook-Secret", secret);
        using var response = await client.SendAsync(request);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return response.StatusCode;
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
