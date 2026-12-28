// <copyright file="OpenApiInvoiceServicesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>Stores, cash registers, Annuaire, cashiers and the webhook over HTTP, against a fake provider.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OpenApiInvoiceServicesTests(OpenApiInvoiceApiFactory factory) : IClassFixture<OpenApiInvoiceApiFactory>
{
    private const string Root = "/api/v1/openapi-invoice";
    private const string Token = "sandbox-token-1234";

    /// <summary>Cash registers exist for Italian companies only and every change is mirrored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task StoresAndCashRegisters_AreItalianOnly()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiStores");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var italian = await ConfigurationAsync(owner, new { country = "IT", fiscal_id = "11111111111", name = "It", email = "it@alpha.example" });
        var german = await ConfigurationAsync(owner, new { country = "DE", fiscal_id = "DE-1", name = "De", email = "de@alpha.example", address = new { street_address = "S 1", zip_code = "10115", city = "Berlin" } });

        var updated = await DataAsync(await owner.PatchJsonAsync($"{italian}/stores/store-1", new { cash_registers = new[] { new { cr_id = "cr-1", label = "Till 1" } } }));
        var renamed = await DataAsync(await owner.PatchJsonAsync($"{italian}/stores/store-1/cash-registers/cr-1", new { label = "Till A" }));
        using var empty = await owner.PatchJsonAsync($"{italian}/stores/store-1", new { cash_registers = Array.Empty<object>() });
        using var unlabelled = await owner.PatchJsonAsync($"{italian}/stores/store-1/cash-registers/cr-1", new { label = string.Empty });
        using var foreign = await owner.PatchJsonAsync($"{german}/stores/store-1", new { cash_registers = new[] { new { label = "x" } } });
        using var foreignRegister = await owner.PatchJsonAsync($"{german}/stores/store-1/cash-registers/cr-1", new { label = "x" });
        using var missing = await owner.PatchJsonAsync($"{Root}/configurations/{Guid.NewGuid()}/stores/store-1/cash-registers/cr-1", new { label = "x" });
        using var forbidden = await reader.PatchJsonAsync($"{italian}/stores/store-1/cash-registers/cr-1", new { label = "x" });

        Assert.Equal(1, updated.GetProperty("stores").GetArrayLength());
        Assert.Equal("Till A", renamed.GetProperty("stores")[0].GetProperty("label").GetString());
        Assert.Contains("PATCH /IT-configurations/11111111111/stores/store-1/cash_registers/cr-1", factory.Provider.Requests);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unlabelled.StatusCode);
        Assert.Equal("italian_only", (await foreign.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignRegister.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>The Annuaire registration is mirrored without the mandate, updated by the webhook and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Annuaire_AndWebhook()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiAnnuaire");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var french = await ConfigurationAsync(owner, new { country = "FR", fiscal_id = "FR-9", vat_id = "FR9", name = "Fr", email = "fr@alpha.example", address = new { street_address = "R 1", zip_code = "75001", city = "Paris" } });
        var italian = await ConfigurationAsync(owner, new { country = "IT", fiscal_id = "22222222222", name = "It", email = "it2@alpha.example" });
        var registration = new
        {
            company = new { name = "Fr", legal_form = "SAS", registered_address = "Rue 1, Paris" },
            signatory = new { name = "Ann", surname = "Lee", title = "CEO", email = "ann@alpha.example" },
            proof_of_authority = "TUFOREFURQ==",
        };

        using var invalid = await owner.PatchJsonAsync($"{french}/annuaire", new { start_date = "tomorrow", signatory = new { email = "x" }, previous_platform = new { name = "P" } });
        using var notFrench = await owner.GetAtAsync($"{italian}/annuaire");
        var registered = await DataAsync(await owner.PatchJsonAsync($"{french}/annuaire", registration));
        var read = await DataAsync(await owner.GetAtAsync($"{french}/annuaire"));

        var rotated = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/rotate-webhook-secret", new { }));
        var secret = rotated.GetProperty("webhook_secret").GetString()!;
        var hook = new Uri(rotated.GetProperty("webhook_url").GetString()!).AbsolutePath;
        using var anonymous = factory.CreateClient();
        const string agreement = /*lang=json,strict*/ """{"event":"formal-agreement","data":{"fiscal_id":"FR-9","formal_agreement":{"status":"accepted"}}}""";
        const string invoice = /*lang=json,strict*/ """{"event":"customer-invoice","data":{"id":"inv-1","state":"sent","x-webhook-secret":"leak-me"}}""";

        using var unknown = await SendAsync(anonymous, "/api/v1/webhooks/openapi-invoice/nobody", secret, agreement);
        using var unsigned = await SendAsync(anonymous, hook, secret: null, agreement);
        using var wrong = await SendAsync(anonymous, hook, "wrong-secret", agreement);
        using var malformed = await SendAsync(anonymous, hook, secret, "[1]");
        var applied = await DataAsync(await SendAsync(anonymous, hook, secret, agreement));
        var stored = await DataAsync(await SendAsync(anonymous, hook, secret, invoice));
        var replayed = await DataAsync(await SendAsync(anonymous, hook, secret, invoice, bearer: true));
        var events = await DataAsync(await owner.GetAtAsync($"{Root}/webhook-events?per_page=50"));
        var pending = await DataAsync(await owner.GetAtAsync($"{Root}/webhook-events?status=received&event=customer-invoice"));
        var shown = await (await owner.GetAtAsync($"{Root}/webhook-events/{stored.GetProperty("event_id").GetGuid()}")).Content.ReadAsStringAsync();
        using var noEvent = await owner.GetAtAsync($"{Root}/webhook-events/{Guid.NewGuid()}");
        var after = await DataAsync(await owner.GetAtAsync(french));
        using var removed = await owner.DeleteAtAsync($"{french}/annuaire");
        var cleared = await DataAsync(await owner.GetAtAsync(french));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notFrench.StatusCode);
        Assert.Equal("pending", registered.GetProperty("status").GetString());
        Assert.False(read.TryGetProperty("proof_of_authority", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unsigned.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, wrong.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.False(applied.GetProperty("duplicate").GetBoolean());
        Assert.False(stored.GetProperty("duplicate").GetBoolean());
        Assert.True(replayed.GetProperty("duplicate").GetBoolean());
        Assert.Equal(stored.GetProperty("event_id").GetGuid(), replayed.GetProperty("event_id").GetGuid());
        Assert.Equal(2, events.GetArrayLength());
        Assert.Equal(1, pending.GetArrayLength());
        Assert.DoesNotContain("leak-me", shown, StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, noEvent.StatusCode);
        Assert.Equal("accepted", after.GetProperty("annuaire").GetProperty("formal_agreement").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(JsonValueKind.Null, cleared.GetProperty("annuaire").ValueKind);
    }

    /// <summary>Cashiers are created, mirrored, refreshed and deleted, and stay inside their tenant.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Cashiers_Lifecycle()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiCashA");
        var other = await factory.SeedCatalogWorldAsync("OaiCashB");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var body = new { email = "till@alpha.example", name = "Till", fiscal_id = "01234567890" };

        using var unconfigured = await owner.PostJsonAsync($"{Root}/cashiers", body);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        using var invalid = await owner.PostJsonAsync($"{Root}/cashiers", new { email = "nope" });
        var created = await DataAsync(await owner.PostJsonAsync($"{Root}/cashiers", body), HttpStatusCode.Created);
        var path = $"{Root}/cashiers/{created.GetProperty("id").GetGuid()}";
        var shown = await DataAsync(await owner.GetAtAsync(path));
        var refreshed = await DataAsync(await owner.PostJsonAsync($"{path}/refresh", new { }));
        using var strangerShow = await stranger.GetAtAsync(path);
        using var strangerDelete = await stranger.DeleteAtAsync(path);
        factory.Provider.AddCashier("remote-2", "Zed");
        var synced = await DataAsync(await owner.PostJsonAsync($"{Root}/cashiers/sync", new { }));
        var listed = await DataAsync(await owner.GetAtAsync($"{Root}/cashiers"));
        using var deleted = await owner.DeleteAtAsync(path);
        factory.Provider.ForgetCashiers();
        var emptied = await DataAsync(await owner.PostJsonAsync($"{Root}/cashiers/sync", new { }));
        var none = await DataAsync(await owner.GetAtAsync($"{Root}/cashiers"));

        Assert.Equal(HttpStatusCode.Conflict, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal("active", shown.GetProperty("status").GetString());
        Assert.Equal("Till", refreshed.GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, strangerShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerDelete.StatusCode);
        Assert.Equal(2, synced.GetProperty("synced").GetInt32());
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(1, emptied.GetProperty("removed").GetInt32());
        Assert.Equal(0, none.GetArrayLength());
    }

    private static async Task<string> ConfigurationAsync(HttpClient client, object body)
    {
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/configurations", body), HttpStatusCode.Created);
        return $"{Root}/configurations/{created.GetProperty("id").GetGuid()}";
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string? secret, string body, bool bearer = false)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, new Uri(path, UriKind.Relative))
        {
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
        if (bearer)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
        }
        else if (secret is not null)
        {
            request.Headers.Add("X-Webhook-Secret", secret);
        }

        return await client.SendAsync(request);
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
