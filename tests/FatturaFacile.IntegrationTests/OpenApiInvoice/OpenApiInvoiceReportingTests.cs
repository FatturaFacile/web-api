// <copyright file="OpenApiInvoiceReportingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>Store actions, their journal and the French reporting over HTTP, against a fake provider.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OpenApiInvoiceReportingTests(OpenApiInvoiceApiFactory factory) : IClassFixture<OpenApiInvoiceApiFactory>
{
    private const string Root = "/api/v1/openapi-invoice";
    private const string Token = "sandbox-token-1234";

    /// <summary>A store is activated and discarded, and the configuration keeps the answer.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Stores_ActivateAndDiscard()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiStoreState");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var company = new { country = "IT", fiscal_id = "33333333333", name = "It", email = "it3@alpha.example", stores = new[] { new { store_id = "store-7", label = "Shop" } } };
        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/configurations", company), HttpStatusCode.Created);
        var configuration = $"{Root}/configurations/{created.GetProperty("id").GetGuid()}";

        var activated = await DataAsync(await owner.PatchJsonAsync($"{Root}/stores/store-7/activate", new { years = 2 }));
        var active = await DataAsync(await owner.GetAtAsync(configuration));
        using var tooLong = await owner.PatchJsonAsync($"{Root}/stores/store-7/activate", new { years = 11 });
        using var badReason = await owner.PostJsonAsync($"{Root}/stores/store-7/actions/emergency-report", new { reason = "nope" });
        using var forbidden = await reader.PatchJsonAsync($"{Root}/stores/store-7/activate", new { });
        var discarded = await DataAsync(await owner.DeleteAtAsync($"{Root}/stores/store-7"));
        var after = await DataAsync(await owner.GetAtAsync(configuration));

        Assert.Equal(2, activated.GetProperty("years").GetInt32());
        Assert.Equal("active", active.GetProperty("stores")[0].GetProperty("status").GetString());
        Assert.Equal("Shop", active.GetProperty("stores")[0].GetProperty("label").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badReason.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("discarded", discarded.GetProperty("status").GetString());
        Assert.Equal("discarded", after.GetProperty("stores")[0].GetProperty("status").GetString());
        Assert.Contains("DELETE /IT-store/store-7", factory.Provider.Requests);
    }

    /// <summary>Store actions are journaled, mirrored once and stay inside their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StoreActions_AreJournaled()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiJournalA");
        var other = await factory.SeedCatalogWorldAsync("OaiJournalB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var offline = new { fiscal_id = "01234567890", start_at = "2026-03-01T10:00:00Z", end_at = "2026-03-01T11:00:00Z" };

        var journaled = await DataAsync(await owner.PostJsonAsync($"{Root}/stores/store-1/actions/offline-communication", offline));
        var closed = await DataAsync(await owner.PostJsonAsync($"{Root}/stores/store-1/actions/close", new { }));
        using var reversed = await owner.PostJsonAsync($"{Root}/stores/store-1/actions/offline-communication", new { start_at = "2026-03-02", end_at = "2026-03-01" });
        using var unknown = await owner.PostJsonAsync($"{Root}/stores/store-1/actions/explode", new { });
        factory.Provider.AddStoreEvent("remote-event-1", "store-2");
        var first = await DataAsync(await owner.PostJsonAsync($"{Root}/store-events/sync", new { store_id = "store-2" }));
        var query = factory.Provider.LastQuery;
        _ = await DataAsync(await owner.PostJsonAsync($"{Root}/store-events/sync", new { }));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/store-events"));
        var filtered = await DataAsync(await owner.GetAtAsync($"{Root}/store-events?store_id=store-2"));
        var path = $"{Root}/store-events/{journaled.GetProperty("id").GetGuid()}";
        var shown = await DataAsync(await owner.GetAtAsync(path));
        using var hidden = await stranger.GetAtAsync(path);
        var none = await DataAsync(await stranger.GetAtAsync($"{Root}/store-events"));

        Assert.Equal("offline-communication", journaled.GetProperty("action").GetString());
        Assert.Equal("event-store-1-offline-communication", journaled.GetProperty("remote_id").GetString());
        Assert.False(journaled.GetProperty("request_data").TryGetProperty("fiscal_id", out _));
        Assert.Equal("close", closed.GetProperty("action").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(1, first.GetProperty("synced").GetInt32());
        Assert.Equal("?store_id=store-2&skip=0&limit=100", query);
        Assert.Equal(3, listed.GetArrayLength());
        Assert.Equal("PEM-1", filtered[0].GetProperty("pem_serial").GetString());
        Assert.Equal("01234567890", shown.GetProperty("fiscal_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
        Assert.Equal(0, none.GetArrayLength());
    }

    /// <summary>Reports and payment notifications are submitted, refreshed, mirrored and listed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Ereports_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiReportA");
        var other = await factory.SeedCatalogWorldAsync("OaiReportB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var report = new
        {
            fiscal_id = "FR-1",
            type_code = "IN",
            document_id = "DOC-1",
            transaction_report = new { b2c_transactions = new[] { new { date = "2026-03-01", category = "TLB1", amount_including_tax = 12, amount_excluding_tax = 10, vat_amount = 2 } } },
        };

        using var invalid = await owner.PostJsonAsync($"{Root}/ereports", new { type_code = "XX" });
        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/ereports", report), HttpStatusCode.Created);
        var path = $"{Root}/ereports/{created.GetProperty("id").GetGuid()}";
        var refreshed = await DataAsync(await owner.PostJsonAsync($"{path}/refresh", new { }));
        using var unnamed = await owner.PostJsonAsync($"{Root}/payment-notifications", new { });
        var notified = await DataAsync(await owner.PostJsonAsync($"{Root}/payment-notifications", new { document_number = "INV-9" }), HttpStatusCode.Created);
        var synced = await DataAsync(await owner.PostJsonAsync($"{Root}/ereports/sync", new { }));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/ereports"));
        var reports = await DataAsync(await owner.GetAtAsync($"{Root}/ereports?kind=report&state=DONE"));
        var shown = await DataAsync(await owner.GetAtAsync(path));
        using var hidden = await stranger.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("report", created.GetProperty("kind").GetString());
        Assert.Equal("NEW", created.GetProperty("state").GetString());
        Assert.Equal("DONE", refreshed.GetProperty("state").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unnamed.StatusCode);
        Assert.Equal("payment_notification", notified.GetProperty("kind").GetString());
        Assert.Equal("INV-9", notified.GetProperty("document_id").GetString());
        Assert.Equal("accepted", notified.GetProperty("state").GetString());
        Assert.Equal(1, synced.GetProperty("synced").GetInt32());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal(1, reports.GetArrayLength());
        Assert.Equal("DOC-1", shown.GetProperty("document_id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, hidden.StatusCode);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
