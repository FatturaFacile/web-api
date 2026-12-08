// <copyright file="SwissVatBezugsteuerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatReturnTestSupport;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatBezugsteuerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_RecordsAConfirmedEntry()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbStore");

        using var response = await world.Client.PostAsJsonAsync(BezugsteuerRoot, EntryBody());
        var json = await response.ReadJsonAsync();

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal("Reverse-charge entry created successfully", Text(json, "message"));
        Assert.Equal(("ACME GmbH", "DE", "CHF", "1000.00", "1.000000", "8.10", "81.00", "81.00", "383", "manual", "confirmed"), (Text(data, "supplier_name"), Text(data, "supplier_country"), Text(data, "currency"), Text(data, "net_amount_chf"), Text(data, "exchange_rate"), Text(data, "vat_rate_percent"), Text(data, "tax_amount_chf"), Text(data, "deductible_input_tax_chf"), Text(data, "afc_box"), Text(data, "detection_source"), Text(data, "status")));
        Assert.Equal(JsonValueKind.Null, data.GetProperty("swiss_vat_return_id").ValueKind);
        Assert.NotNull(Text(data, "confirmed_at"));
    }

    [Fact]
    public async Task Store_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbInvalid");

        using var empty = await world.Client.PostAsJsonAsync(BezugsteuerRoot, new { });
        using var domestic = await world.Client.PostAsJsonAsync(BezugsteuerRoot, new { supplier_name = "x", supplier_country = "CH", invoice_date = "2026-01-01", description = "x", original_net_amount = 1 });
        using var currency = await world.Client.PostAsJsonAsync(BezugsteuerRoot, new { supplier_name = "x", supplier_country = "DE", invoice_date = "2026-01-01", description = "x", original_net_amount = 1, currency = "EUR" });
        using var types = await world.Client.PostAsJsonAsync(BezugsteuerRoot, new { supplier_id = "nope", supplier_name = 5, invoice_date = "nope", original_net_amount = "x" });

        Assert.All(new[] { empty, domestic, currency, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["description", "invoice_date", "original_net_amount", "supplier_country", "supplier_name"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Equal(["supplier_country"], await UsTaxTestSupport.UsTaxErrorKeysAsync(domestic));
        Assert.Equal(["exchange_rate"], await UsTaxTestSupport.UsTaxErrorKeysAsync(currency));
        Assert.Contains("supplier_id", await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
    }

    [Fact]
    public async Task Store_ReplaysWithTheSameIdempotencyKey()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbReplay");
        var key = Guid.NewGuid().ToString();

        using var first = await world.Client.PostIdempotentAsync(BezugsteuerRoot, EntryBody(), key);
        using var second = await world.Client.PostIdempotentAsync(BezugsteuerRoot, EntryBody(), key);
        var list = await world.Client.ReadDataAsync(BezugsteuerRoot);

        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await second.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Index_FiltersByStatusAndPeriod()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbList");
        var january = await world.Client.PostForDataAsync(BezugsteuerRoot, EntryBody("2026-01-10"));
        _ = await world.Client.PostForDataAsync(BezugsteuerRoot, EntryBody("2026-03-10"));
        _ = await world.Client.PostForDataAsync($"{BezugsteuerRoot}/{january.Id()}/exclude", new { });

        var all = await world.Client.ReadDataAsync(BezugsteuerRoot);
        var excluded = await world.Client.ReadDataAsync(BezugsteuerRoot + "?status=excluded");
        var march = await world.Client.ReadDataAsync(BezugsteuerRoot + "?period_from=2026-03-01&period_to=2026-03-31");
        using var invalid = await world.Client.GetAtAsync(BezugsteuerRoot + "?period_from=nope");

        Assert.Equal(["2026-03-10", "2026-01-10"], all.EnumerateArray().Select(e => Text(e, "invoice_date")));
        Assert.Equal(["2026-01-10"], excluded.EnumerateArray().Select(e => Text(e, "invoice_date")));
        Assert.Equal(["2026-03-10"], march.EnumerateArray().Select(e => Text(e, "invoice_date")));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    [Fact]
    public async Task Detect_CreatesOneEntryPerForeignInvoice_ThenItIsReviewed()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbDetect");
        await factory.SeedSwissDocumentsAsync(world.Tenant);
        var invoice = await factory.SeedForeignSupplierInvoiceAsync(world.Tenant);
        var period = new { period_from = "2026-01-01", period_to = "2026-03-31" };

        using var detected = await world.Client.PostAsJsonAsync(BezugsteuerRoot + "/detect", period);
        var json = await detected.ReadJsonAsync();
        var again = await world.Client.PostForDataAsync(BezugsteuerRoot + "/detect", period);
        var found = json.GetProperty("data");
        var id = found[0].Id();
        using var excluded = await world.Client.PostAsJsonAsync($"{BezugsteuerRoot}/{id}/exclude", new { });
        var excludedJson = await excluded.ReadJsonAsync();
        using var confirmed = await world.Client.PostAsJsonAsync($"{BezugsteuerRoot}/{id}/confirm", new { });
        var confirmedJson = await confirmed.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, detected.StatusCode);
        Assert.Equal("Reverse-charge detection completed successfully", Text(json, "message"));
        Assert.Equal(1, found.GetArrayLength());
        Assert.Equal(("passive_invoice", invoice.ToString(), "auto_detected", "detected", "200.00", "16.20", "consulting"), (Text(found[0], "source_document_type"), Text(found[0], "source_document_id"), Text(found[0], "detection_source"), Text(found[0], "status"), Text(found[0], "net_amount_chf"), Text(found[0], "tax_amount_chf"), Text(found[0], "service_category")));
        Assert.Equal(0, again.GetArrayLength());
        Assert.Equal("Reverse-charge entry excluded successfully", Text(excludedJson, "message"));
        Assert.Equal("excluded", Text(excludedJson.GetProperty("data"), "status"));
        Assert.Equal("Reverse-charge entry confirmed successfully", Text(confirmedJson, "message"));
        Assert.Equal("confirmed", Text(confirmedJson.GetProperty("data"), "status"));
    }

    [Fact]
    public async Task Detect_RejectsAnInvalidPeriodWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbDetectInvalid");

        using var empty = await world.Client.PostAsJsonAsync(BezugsteuerRoot + "/detect", new { });
        using var inverted = await world.Client.PostAsJsonAsync(BezugsteuerRoot + "/detect", new { period_from = "2026-02-01", period_to = "2026-01-01" });

        Assert.Equal(["period_from", "period_to"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Equal(["period_to"], await UsTaxTestSupport.UsTaxErrorKeysAsync(inverted));
    }

    [Fact]
    public async Task MissingOrForeignEntries_Answer404()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvbMissing");
        using var other = await factory.SeedSwissVatWorldAsync("SvbMissingOther");
        var theirs = await other.Client.PostForDataAsync(BezugsteuerRoot, EntryBody());

        foreach (var id in new[] { Guid.NewGuid().ToString(), theirs.Id() })
        {
            foreach (var action in new[] { "confirm", "exclude" })
            {
                using var response = await world.Client.PostAsJsonAsync($"{BezugsteuerRoot}/{id}/{action}", new { });
                Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
                Assert.Equal("swiss_vat_bezugsteuer_not_found", Text(await response.ReadJsonAsync(), "code"));
            }
        }

        Assert.Equal(0, (await world.Client.ReadDataAsync(BezugsteuerRoot)).GetArrayLength());
    }

    private static string? Text(JsonElement element, string name) => element.GetProperty(name).GetString();
}
