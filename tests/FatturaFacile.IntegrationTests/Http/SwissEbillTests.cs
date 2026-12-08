// <copyright file="SwissEbillTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissEbillTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/swiss-ebill/settings";
    private const string Issuers = "/api/v1/swiss-ebill/issuers";
    private const string Lookup = "/api/v1/swiss-ebill/participants/lookup";
    private const string BillerId = "41000000000000004";

    [Fact]
    public async Task Settings_AreCreatedOnFirstRead_AndNeverReturnTheirSecrets()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unconfigured = await client.PostAsync(Relative(Settings + "/test-connection"), null);
        using var first = await client.GetAtAsync(Settings);
        using var saved = await client.PutAsJsonAsync(Settings, new { ebill_enabled = true, biller_id = "41 000.000-00000000 4", client_id = "client", client_secret = "top-secret" });
        using var tested = await client.PostAsync(Relative(Settings + "/test-connection"), null);
        using var read = await client.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unconfigured.StatusCode);
        Assert.Equal("not_configured", (await unconfigured.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var created = await DataAsync(first);
        Assert.True(created.GetProperty("is_default").GetBoolean());
        Assert.False(created.GetProperty("has_webhook_secret").GetBoolean());
        Assert.Equal("sandbox_simulator", created.GetProperty("provider").GetString());
        Assert.Contains("/api/v1/webhooks/swiss-ebill/", created.GetProperty("webhook_url").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(BillerId, (await DataAsync(saved)).GetProperty("biller_id").GetString());
        Assert.Equal(HttpStatusCode.OK, tested.StatusCode);
        var test = await DataAsync(tested);
        Assert.True(test.GetProperty("result").GetProperty("authenticated").GetBoolean());
        Assert.Equal("connected", test.GetProperty("settings").GetProperty("connection_status").GetString());
        var body = await read.Content.ReadAsStringAsync();
        Assert.DoesNotContain("top-secret", body, StringComparison.Ordinal);
        Assert.True((await DataAsync(read)).GetProperty("has_client_secret").GetBoolean());
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.EbillSettings.IgnoreQueryFilters().AsNoTracking().SingleAsync(s => s.TenantId == world.Tenant));
        Assert.NotEqual("top-secret", stored.ClientSecret);
        Assert.NotNull(stored.WebhookSecret);
    }

    [Fact]
    public async Task Settings_ValidateTheirFields()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var rules = await client.PutAsJsonAsync(Settings, new { ebill_enabled = true, provider = "six_paynet_direct", webhook_secret = "short" });
        using var types = await client.PutAsJsonAsync(Settings, new { ebill_enabled = "maybe", issuer_name = 5, api_base_url = "http://a.ch" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        var errors = await rules.ReadJsonAsync();
        Assert.True(errors.HasError("biller_id") && errors.HasError("api_base_url") && errors.HasError("webhook_secret"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        var typed = await types.ReadJsonAsync();
        Assert.True(typed.HasError("ebill_enabled") && typed.HasError("issuer_name") && typed.HasError("api_base_url"));
    }

    [Fact]
    public async Task Secret_IsRotatedAndShownOnce()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillRotate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var rotated = await client.PostAsync(Relative(Settings + "/rotate-webhook-secret"), null);
        var data = await DataAsync(rotated);
        using var again = await client.PostAsync(Relative($"{Issuers}/{data.Id()}/rotate-webhook-secret"), null);
        using var read = await client.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.OK, rotated.StatusCode);
        Assert.Equal(48, data.GetProperty("webhook_secret").GetString()!.Length);
        Assert.NotEqual(data.GetProperty("webhook_secret").GetString(), (await DataAsync(again)).GetProperty("webhook_secret").GetString());
        var shown = await DataAsync(read);
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("webhook_secret").ValueKind);
        Assert.True(shown.GetProperty("has_webhook_secret").GetBoolean());
    }

    [Fact]
    public async Task Issuers_AreAddedChangedAndDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillIssuers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Issuers, new { issuer_name = "First" });
        using var second = await client.PostAsJsonAsync(Issuers, new { issuer_name = "Second", provider = "postfinance_ebill", api_base_url = "https://127.0.0.1/ebill" });
        var firstId = (await DataAsync(first)).Id();
        var secondId = (await DataAsync(second)).Id();
        using var needsAddress = await client.PutAsJsonAsync($"{Issuers}/{secondId}", new { ebill_enabled = true, biller_id = BillerId });
        using var renamed = await client.PutAsJsonAsync($"{Issuers}/{secondId}", new { issuer_name = "Renamed" });
        using var unreachable = await client.PostAsync(Relative($"{Issuers}/{secondId}/test-connection"), null);
        using var deleteDefault = await client.DeleteAsync(Relative($"{Issuers}/{firstId}"));
        using var madeDefault = await client.PostAsync(Relative($"{Issuers}/{secondId}/make-default"), null);
        using var list = await client.GetAtAsync(Issuers);
        using var deleted = await client.DeleteAsync(Relative($"{Issuers}/{firstId}"));
        using var gone = await client.GetAtAsync($"{Issuers}/{firstId}");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.True((await DataAsync(first)).GetProperty("is_default").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.False((await DataAsync(second)).GetProperty("is_default").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, needsAddress.StatusCode);
        Assert.Equal("Renamed", (await DataAsync(renamed)).GetProperty("issuer_name").GetString());
        Assert.Equal(HttpStatusCode.OK, unreachable.StatusCode);
        Assert.False((await DataAsync(unreachable)).GetProperty("result").GetProperty("reachable").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, deleteDefault.StatusCode);
        Assert.Equal("issuer_is_default", (await deleteDefault.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, madeDefault.StatusCode);
        Assert.Equal([secondId, firstId], (await DataAsync(list)).EnumerateArray().Select(i => i.Id()));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal("issuer_not_found", (await gone.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Issuer_WithATransmissionCannotBeDeleted()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillInUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var main = await client.GetAtAsync(Settings);
        using var second = await client.PostAsJsonAsync(Issuers, new { issuer_name = "Used" });
        var issuer = Guid.Parse((await DataAsync(second)).Id());
        var contact = await factory.AddContactAsync(world.Tenant, "Debtor");
        var invoice = await client.CreateInvoiceAsync(contact);
        _ = await factory.InGlobalScopeAsync(ctx =>
        {
            var transmission = new EbillTransmission(Guid.Parse(invoice.Id()), issuer, "k-" + Guid.NewGuid().ToString("N"), BillerId, BillerId, 122m, "EUR");
            transmission.AssignTenant(world.Tenant);
            _ = ctx.EbillTransmissions.Add(transmission);
            return ctx.SaveChangesAsync();
        });

        using var refused = await client.DeleteAsync(Relative($"{Issuers}/{issuer}"));

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("issuer_in_use", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Lookup_AsksTheDirectoryAndCachesTheAnswer()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillLookup");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var disabled = await client.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "a.ebill@x.ch" });
        using var enabled = await client.PutAsJsonAsync(Settings, new { ebill_enabled = true, biller_id = BillerId });
        using var found = await client.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "A.EBILL@x.ch" });
        using var cached = await client.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "a.ebill@x.ch", force_refresh = false });
        using var missing = await client.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "nobody@x.ch", force_refresh = true });
        using var invalid = await client.PostAsJsonAsync(Lookup, new { lookup_type = "uid", lookup_value = "CHE-1", customer_id = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, disabled.StatusCode);
        Assert.Equal("ebill_disabled", (await disabled.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, enabled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, found.StatusCode);
        Assert.Equal("enrolled", (await DataAsync(found)).GetProperty("status").GetString());
        Assert.Equal((await DataAsync(found)).GetProperty("participant_id").GetString(), (await DataAsync(cached)).GetProperty("participant_id").GetString());
        Assert.Equal(JsonValueKind.Null, (await DataAsync(missing)).ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("lookup_value") && errors.HasError("customer_id"));
        var rows = await factory.InGlobalScopeAsync(ctx => ctx.EbillParticipantLookups.IgnoreQueryFilters().AsNoTracking().CountAsync(l => l.TenantId == world.Tenant));
        Assert.Equal(2, rows);
    }

    [Fact]
    public async Task Lookup_ReportsAnUnreachableGatewayAsBadGateway()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillGateway");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync(Settings, new { ebill_enabled = true, biller_id = BillerId, provider = "six_paynet_direct", api_base_url = "https://127.0.0.1" });

        using var response = await client.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "a@x.ch" });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("gateway_unavailable", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Access_FollowsTheModuleRules_AndStaysInsideTheTenant()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillAccess");
        var other = await factory.SeedInvoicingWorldAsync("EbillAccessOther");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var created = await owner.PostAsJsonAsync(Issuers, new { issuer_name = "Mine" });
        var id = (await DataAsync(created)).Id();

        using var read = await reader.GetAtAsync($"{Issuers}/{id}");
        var forbidden = new[]
        {
            await reader.PutAsJsonAsync(Settings, new { }),
            await reader.PostAsync(Relative(Settings + "/test-connection"), null),
            await reader.PostAsync(Relative(Settings + "/rotate-webhook-secret"), null),
            await reader.PostAsJsonAsync(Issuers, new { }),
            await reader.PutAsJsonAsync($"{Issuers}/{id}", new { }),
            await reader.DeleteAsync(Relative($"{Issuers}/{id}")),
            await reader.PostAsync(Relative($"{Issuers}/{id}/make-default"), null),
            await reader.PostAsync(Relative($"{Issuers}/{id}/test-connection"), null),
            await reader.PostAsync(Relative($"{Issuers}/{id}/rotate-webhook-secret"), null),
            await reader.PostAsJsonAsync(Lookup, new { lookup_type = "email", lookup_value = "a@x.ch" }),
            await denied.GetAtAsync(Settings),
            await denied.GetAtAsync(Issuers),
        };
        var hidden = new[]
        {
            await stranger.GetAtAsync($"{Issuers}/{id}"),
            await stranger.PutAsJsonAsync($"{Issuers}/{id}", new { }),
            await stranger.DeleteAsync(Relative($"{Issuers}/{id}")),
            await stranger.PostAsync(Relative($"{Issuers}/{id}/make-default"), null),
            await stranger.PostAsync(Relative($"{Issuers}/{id}/test-connection"), null),
            await stranger.PostAsync(Relative($"{Issuers}/{id}/rotate-webhook-secret"), null),
        };
        using var list = await stranger.GetAtAsync(Issuers);
        using var unauthenticated = await anonymous.GetAtAsync(Issuers);

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.All(forbidden, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(hidden, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(0, (await DataAsync(list)).GetArrayLength());
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        foreach (var response in forbidden.Concat(hidden))
        {
            response.Dispose();
        }
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_AddsOneIssuer()
    {
        var world = await factory.SeedInvoicingWorldAsync("EbillIdem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "ebill-" + Guid.NewGuid().ToString("N");

        using var first = await client.PostIdempotentAsync(Issuers, new { issuer_name = "Once" }, key);
        using var replay = await client.PostIdempotentAsync(Issuers, new { issuer_name = "Once" }, key);
        using var different = await client.PostIdempotentAsync(Issuers, new { issuer_name = "Twice" }, key);
        using var list = await client.GetAtAsync(Issuers);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, different.StatusCode);
        Assert.Equal(1, (await DataAsync(list)).GetArrayLength());
    }

    private static Uri Relative(string path) => new(path, UriKind.Relative);

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("data");
}
