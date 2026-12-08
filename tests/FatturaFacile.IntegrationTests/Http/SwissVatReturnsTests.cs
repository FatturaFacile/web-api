// <copyright file="SwissVatReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.SwissVatReturnTestSupport;
using static FatturaFacile.IntegrationTests.Support.SwissVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SwissVatReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Calculate_ReadsTheDocumentsOfThePeriod()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrDocuments");
        await factory.SeedSwissDocumentsAsync(world.Tenant);

        using var response = await world.Client.PostAsJsonAsync(ReturnsRoot + "/calculate", FirstQuarter());
        var json = await response.ReadJsonAsync();

        var data = json.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Swiss VAT return calculated successfully", json.GetProperty("message").GetString());
        Assert.Equal(("2026-Q1", "quarterly", "2026-01-01", "2026-03-31", "validated", "050", "CHF"), (Text(data, "period_label"), Text(data, "period_type"), Text(data, "period_from"), Text(data, "period_to"), Text(data, "status"), Text(data, "declaration_form"), Text(data, "currency")));
        Assert.Equal(("1000.00", "81.00", "40.50", "40.50", "0.00"), (Text(data, "box_200_total_turnover"), Text(data, "box_399_total_output_tax"), Text(data, "box_479_total_input_tax"), Text(data, "box_500_payable_amount"), Text(data, "box_510_credit_amount")));
        var report = data.GetProperty("quadratura_report");
        Assert.True(data.GetProperty("quadratura_passed").GetBoolean());
        Assert.Equal((1, 0, 1), (report.GetProperty("warnings_count").GetInt32(), report.GetProperty("blockers").GetArrayLength(), report.GetProperty("warnings").GetArrayLength()));
        var first = report.GetProperty("checks")[0];
        Assert.Equal(("Q1_TURNOVER_BALANCE", "swiss_vat.quadratura.q1_turnover_balance", "Turnover balance: Box 200 minus Box 289 must equal Box 299."), (Text(first, "code"), Text(first, "message_key"), Text(first, "message")));
        var sales = data.GetProperty("reconciliation_lines")[0];
        Assert.Equal(("sales", 1, "81.00"), (Text(sales, "source"), sales.GetProperty("count").GetInt32(), Text(sales, "invoiced_vat")));
    }

    [Fact]
    public async Task Calculate_TakesTheSentLinesAndOtherFlows_AndRecalculatesInPlace()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrLines");
        var body = new
        {
            fiscal_year = 2026,
            period_number = 3,
            period_type = "monthly",
            sales_lines = new[] { new { net_amount = 100, tax_rate = 2.6 } },
            purchase_lines = new[] { new { input_vat_amount = 1, afc_box = "405" } },
            other_flows = new { box_900 = 7, box_910 = 8 },
        };

        var first = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", body);
        var second = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", body);
        var reconciliation = await world.Client.ReadDataAsync($"{ReturnsRoot}/{first.Id()}/reconciliation");

        Assert.Equal(first.Id(), second.Id());
        Assert.Equal(("2026-03", "2.60", "1.00", "1.60"), (Text(first, "period_label"), Text(first, "box_399_total_output_tax"), Text(first, "box_479_total_input_tax"), Text(first, "box_500_payable_amount")));
        var schedule = reconciliation.GetProperty("box_schedule").EnumerateArray().ToDictionary(b => Text(b, "code")!, StringComparer.Ordinal);
        Assert.Equal(("7.00", "8.00", "1.00", "100.00"), (Text(schedule["900"], "amount"), Text(schedule["910"], "amount"), Text(schedule["405"], "amount"), Text(schedule["313"], "base_amount")));
        Assert.Equal("swiss_vat.boxes.313", Text(schedule["313"], "label_key"));
        Assert.StartsWith("Box 313", Text(schedule["313"], "label"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Calculate_RejectsInvalidBodiesWith422()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrInvalid");
        const string path = ReturnsRoot + "/calculate";

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var values = await world.Client.PostAsJsonAsync(path, new { fiscal_year = 2017, period_number = 13, period_type = "x", accounting_method = "x", consideration_basis = "x", reductions_box_235 = -1 });
        using var types = await world.Client.PostAsJsonAsync(path, new { fiscal_year = "x", period_number = 1, sales_lines = 5, other_flows = "x" });
        using var number = await world.Client.PostAsJsonAsync(path, new { fiscal_year = 2026, period_number = 5 });
        using var malformed = await world.Client.PostAsync(new Uri(path, UriKind.Relative), new StringContent("{ nope", Encoding.UTF8, "application/json"));

        Assert.All(new[] { empty, values, types, number, malformed }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["fiscal_year", "period_number"], await UsTaxTestSupport.UsTaxErrorKeysAsync(empty));
        Assert.Contains("reductions_box_235", await UsTaxTestSupport.UsTaxErrorKeysAsync(values));
        var typeKeys = await UsTaxTestSupport.UsTaxErrorKeysAsync(types);
        Assert.Contains("sales_lines", typeKeys);
        Assert.Contains("other_flows", typeKeys);
        Assert.Equal(["period_number"], await UsTaxTestSupport.UsTaxErrorKeysAsync(number));
    }

    [Fact]
    public async Task ListAndShow_FilterByYearNewestFirst()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrList");
        _ = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", new { fiscal_year = 2025, period_number = 4 });
        var latest = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", FirstQuarter());

        var all = await world.Client.ReadDataAsync(ReturnsRoot);
        var old = await world.Client.ReadDataAsync(ReturnsRoot + "?year=2025");
        var shown = await world.Client.ReadDataAsync($"{ReturnsRoot}/{latest.Id()}");
        using var invalid = await world.Client.GetAtAsync(ReturnsRoot + "?year=abc");
        using var missing = await world.Client.GetAtAsync($"{ReturnsRoot}/{Guid.NewGuid()}");

        Assert.Equal(["2026-Q1", "2025-Q4"], all.EnumerateArray().Select(r => Text(r, "period_label")));
        Assert.Equal(["2025-Q4"], old.EnumerateArray().Select(r => Text(r, "period_label")));
        Assert.Equal("2026-Q1", Text(shown, "period_label"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("swiss_vat_return_not_found", Text(await missing.ReadJsonAsync(), "code"));
    }

    [Fact]
    public async Task ValidateAndExport_NeedAUid_AndKeepEveryAttempt()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrExport");
        var created = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", FirstQuarter());
        var path = $"{ReturnsRoot}/{created.Id()}";

        var invalid = await world.Client.PostForDataAsync(path + "/validate", new { });
        using var refused = await world.Client.PostAsJsonAsync(path + "/export-xml", new { });
        await world.Client.ConfigureUidAsync();
        var valid = await world.Client.PostForDataAsync(path + "/validate", new { });
        using var exported = await world.Client.PostAsJsonAsync(path + "/export-xml", new { });
        var json = await exported.ReadJsonAsync();
        var history = await world.Client.ReadDataAsync(path + "/exports");
        using var download = await world.Client.GetAtAsync($"{ExportsRoot}/{json.GetProperty("data").Id()}/download");
        var xml = await download.Content.ReadAsStringAsync();

        Assert.False(invalid.GetProperty("valid").GetBoolean());
        Assert.True(invalid.GetProperty("xsd_valid").GetBoolean());
        Assert.Equal((0, 1, 1), (invalid.GetProperty("xsd_errors").GetArrayLength(), invalid.GetProperty("business_errors").GetArrayLength(), invalid.GetProperty("errors").GetArrayLength()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("swiss_vat_export_invalid", Text(await refused.ReadJsonAsync(), "code"));
        Assert.True(valid.GetProperty("valid").GetBoolean());
        Assert.Equal("eCH-0217-v2.0", Text(valid, "schema_version"));
        Assert.Equal(HttpStatusCode.OK, exported.StatusCode);
        Assert.Equal("Swiss VAT XML exported successfully", Text(json, "message"));
        Assert.Equal("suissetax-ech0217-2026-Q1.xml", Text(json.GetProperty("data"), "file_name"));
        Assert.Equal(2, history.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, download.StatusCode);
        Assert.Equal("application/xml", download.Content.Headers.ContentType?.MediaType);
        Assert.Equal("suissetax-ech0217-2026-Q1.xml", download.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.True(download.Headers.CacheControl?.NoStore);
        Assert.Contains(ValidUid, xml, StringComparison.Ordinal);
        Assert.Contains("eCH-0217:vatDeclaration", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Finalize_LocksTheReturnAndDeclaresWhatItUsed()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrFinalize");
        var entry = await world.Client.PostForDataAsync(BezugsteuerRoot, EntryBody());
        var adjustment = await world.Client.CreateAdjustmentAsync(AdjustmentBody(date: "2026-02-15"));
        _ = await world.Client.PostForDataAsync($"{AdjustmentsRoot}/{adjustment.Id()}/approve", new { });
        var created = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", FirstQuarter());
        var path = $"{ReturnsRoot}/{created.Id()}";
        var before = await world.Client.ReadDataAsync(path + "/flow");

        using var finalized = await world.Client.PostAsJsonAsync(path + "/finalize", new { });
        var json = await finalized.ReadJsonAsync();
        var after = await world.Client.ReadDataAsync(path + "/flow");
        using var again = await world.Client.PostAsJsonAsync(path + "/finalize", new { });
        using var recalculate = await world.Client.PostAsJsonAsync(ReturnsRoot + "/calculate", FirstQuarter());
        var entries = await world.Client.ReadDataAsync(BezugsteuerRoot);
        var adjustments = await world.Client.ReadDataAsync(AdjustmentsRoot);
        using var exclude = await world.Client.PostAsJsonAsync($"{BezugsteuerRoot}/{entry.Id()}/exclude", new { });

        Assert.Equal(("finalize", "finalize"), (Text(before, "current_step"), Text(before, "next_action")));
        Assert.Equal(["completed", "completed", "current", "pending"], before.GetProperty("steps").EnumerateArray().Select(s => Text(s, "status")));
        Assert.Equal(HttpStatusCode.OK, finalized.StatusCode);
        Assert.Equal("Swiss VAT return finalized successfully", Text(json, "message"));
        Assert.Equal("finalized", Text(json.GetProperty("data"), "status"));
        Assert.Equal(("export", "export-xml", created.Id()), (Text(after, "current_step"), Text(after, "next_action"), Text(after, "return_id")));
        Assert.All(new[] { again, recalculate, exclude }, r => Assert.Equal(HttpStatusCode.Conflict, r.StatusCode));
        Assert.Equal("swiss_vat_return_finalized", Text(await again.ReadJsonAsync(), "code"));
        Assert.Equal("swiss_vat_bezugsteuer_declared", Text(await exclude.ReadJsonAsync(), "code"));
        Assert.Equal(("declared", created.Id()), (Text(entries[0], "status"), Text(entries[0], "swiss_vat_return_id")));
        Assert.Equal("applied", Text(adjustments[0], "status"));
    }

    [Fact]
    public async Task Finalize_RefusesAFailedQuadratura()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrBlocked");
        var created = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", new { fiscal_year = 2026, period_number = 1, reductions_box_235 = 5 });

        using var response = await world.Client.PostAsJsonAsync($"{ReturnsRoot}/{created.Id()}/finalize", new { });

        Assert.Equal("calculated", Text(created, "status"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("swiss_vat_quadratura_failed", Text(await response.ReadJsonAsync(), "code"));
    }

    [Fact]
    public async Task CalculateAndExport_ReplayWithTheSameIdempotencyKey()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrReplay");
        await world.Client.ConfigureUidAsync();
        var key = Guid.NewGuid().ToString();

        using var first = await world.Client.PostIdempotentAsync(ReturnsRoot + "/calculate", FirstQuarter(), key);
        using var second = await world.Client.PostIdempotentAsync(ReturnsRoot + "/calculate", FirstQuarter(), key);
        var id = (await first.ReadJsonAsync()).GetProperty("data").Id();
        var exportKey = Guid.NewGuid().ToString();
        using var export = await world.Client.PostIdempotentAsync($"{ReturnsRoot}/{id}/export-xml", new { }, exportKey);
        using var replayed = await world.Client.PostIdempotentAsync($"{ReturnsRoot}/{id}/export-xml", new { }, exportKey);
        var history = await world.Client.ReadDataAsync($"{ReturnsRoot}/{id}/exports");

        Assert.Equal(id, (await second.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal((await export.ReadJsonAsync()).GetProperty("data").Id(), (await replayed.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, history.GetArrayLength());
    }

    [Fact]
    public async Task AnotherTenant_SeesNothing()
    {
        using var world = await factory.SeedSwissVatWorldAsync("SvrOwner");
        using var other = await factory.SeedSwissVatWorldAsync("SvrStranger");
        await factory.SeedSwissDocumentsAsync(world.Tenant);
        await world.Client.ConfigureUidAsync();
        var created = await world.Client.PostForDataAsync(ReturnsRoot + "/calculate", FirstQuarter());
        var export = await world.Client.PostForDataAsync($"{ReturnsRoot}/{created.Id()}/export-xml", new { });
        var path = $"{ReturnsRoot}/{created.Id()}";

        var list = await other.Client.ReadDataAsync(ReturnsRoot);
        var theirs = await other.Client.PostForDataAsync(ReturnsRoot + "/calculate", FirstQuarter());

        Assert.Equal(0, list.GetArrayLength());
        Assert.NotEqual(created.Id(), theirs.Id());
        Assert.Equal("0.00", Text(theirs, "box_200_total_turnover"));
        foreach (var route in new[] { path, path + "/flow", path + "/reconciliation", path + "/exports", $"{ExportsRoot}/{export.Id()}/download" })
        {
            using var response = await other.Client.GetAtAsync(route);
            Assert.True(response.StatusCode == HttpStatusCode.NotFound, route);
        }

        foreach (var action in new[] { "/validate", "/finalize", "/export-xml" })
        {
            using var response = await other.Client.PostAsJsonAsync(path + action, new { });
            Assert.True(response.StatusCode == HttpStatusCode.NotFound, action);
        }
    }

    private static string? Text(JsonElement element, string name) => element.GetProperty(name).GetString();
}
