// <copyright file="ItalianVatAnnualTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatDeclarationTestSupport;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatAnnualTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Year = AnnualRoot + "/2025";

    [Fact]
    public async Task CalculateFinalizeAndExport_CloseAReconciledYear()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvaClose");
        using var other = await factory.SeedDeclarationWorldAsync("IvaForeign");
        await factory.AddMonthlySettlementsAsync(world, 1, 12);

        using var missing = await world.Client.GetAsync(new Uri(Year, UriKind.Relative));
        using var missingExport = await world.Client.GetAsync(new Uri(Year + "/export", UriKind.Relative));
        using var calculated = await world.Client.PostAsync(new Uri(Year + "/calculate", UriKind.Relative), null);
        var shown = await world.Client.ReadDataAsync(Year);
        var summary = await world.Client.ReadDataAsync(Year + "/export?format=json");
        using var xml = await world.Client.GetAsync(new Uri(Year + "/export", UriKind.Relative));
        using var pdf = await world.Client.GetAsync(new Uri(Year + "/export?format=pdf", UriKind.Relative));
        using var csv = await world.Client.GetAsync(new Uri(Year + "/export?format=csv", UriKind.Relative));
        using var foreign = await other.Client.GetAsync(new Uri(Year, UriKind.Relative));
        using var finalized = await world.Client.PostAsync(new Uri(Year + "/finalize", UriKind.Relative), null);
        using var recalculated = await world.Client.PostAsync(new Uri(Year + "/calculate", UriKind.Relative), null);
        using var again = await world.Client.PostAsync(new Uri(Year + "/finalize", UriKind.Relative), null);

        Assert.Equal((HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.NotFound), (missing.StatusCode, missingExport.StatusCode, foreign.StatusCode));
        Assert.Equal("italian_vat_annual_not_found", (await missing.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        Assert.Equal(("draft", "2640.00", "1320.00", "1320.00", "0.00"), (shown.Text("status"), shown.Text("total_output_vat"), shown.Text("annual_debit"), shown.Text("ledger_balance"), shown.Text("difference")));
        Assert.True(shown.GetProperty("is_reconciled").GetBoolean());
        Assert.Equal(12, shown.GetProperty("periods").GetArrayLength());
        Assert.Equal("IT12345678903", summary.GetProperty("taxpayer").Text("vat_number"));
        Assert.Equal("1320.00", summary.GetProperty("result").Text("annual_debit"));
        Assert.Equal(HttpStatusCode.OK, xml.StatusCode);
        Assert.Equal("application/xml", xml.Content.Headers.ContentType!.MediaType);
        Assert.Contains("riepilogo-iva-annuale-2025.xml", xml.Content.Headers.ContentDisposition!.ToString(), StringComparison.Ordinal);
        Assert.Equal("RiepilogoDichiarazioneIvaAnnuale", XDocument.Parse(await xml.Content.ReadAsStringAsync()).Root!.Name.LocalName);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, pdf.StatusCode);
        Assert.Equal("italian_vat_annual_pdf_unavailable", (await pdf.ReadJsonAsync()).Code());
        Assert.Equal(["format"], await UsTaxTestSupport.UsTaxErrorKeysAsync(csv));
        Assert.Equal(HttpStatusCode.OK, finalized.StatusCode);
        Assert.Equal("finalized", (await finalized.DataAsync()).Text("status"));
        Assert.Equal((HttpStatusCode.Conflict, HttpStatusCode.Conflict), (recalculated.StatusCode, again.StatusCode));
        Assert.Equal("italian_vat_annual_already_finalized", (await recalculated.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task Finalize_RefusesAnIncompleteYearButKeepsTheCalculation()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvaOpen");
        await factory.AddMonthlySettlementsAsync(world, 1, 3);
        var section = await world.Client.SectionIdAsync("ACQ");
        _ = await world.Client.CreateAsync(EntriesRoot, new { section_id = section, entry_date = "2025-02-10", taxable_amount = 100, vat_rate = 22, apply_pro_rata = true });
        using var keyed = new HttpRequestMessage(HttpMethod.Post, Year + "/finalize");
        keyed.Headers.Add("Idempotency-Key", "annual-open");

        using var refused = await world.Client.SendAsync(keyed);
        var stored = await world.Client.ReadDataAsync(Year);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("italian_vat_annual_not_reconciled", (await refused.ReadJsonAsync()).Code());
        Assert.False(stored.GetProperty("is_reconciled").GetBoolean());
        Assert.Equal(
            ["periods_missing", "pro_rata_not_definitive"],
            stored.GetProperty("diagnostics").EnumerateArray().Select(d => d.Text("code")));
        Assert.Equal("draft", stored.Text("status"));
    }

    [Fact]
    public async Task Calculate_ReplaysTheIdempotencyKey()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvaReplay");
        using var first = new HttpRequestMessage(HttpMethod.Post, Year + "/calculate");
        first.Headers.Add("Idempotency-Key", "annual-1");
        using var second = new HttpRequestMessage(HttpMethod.Post, Year + "/calculate");
        second.Headers.Add("Idempotency-Key", "annual-1");

        using var created = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (created.StatusCode, replay.StatusCode));
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Fact]
    public async Task ProRata_RecordsClosesAndReportsThePercentageInForce()
    {
        using var world = await factory.SeedDeclarationWorldAsync("IvaProRata");
        using var other = await factory.SeedDeclarationWorldAsync("IvaProRataOther");
        const string Route = ProRataRoot + "/2025";

        var empty = await world.Client.ReadDataAsync(Route);
        using var saved = await world.Client.PutAsJsonAsync(Route, new { deductible_operations = "100.00", total_operations = 300 });
        using var closed = await world.Client.PutAsJsonAsync(Route, new { deductible_operations = 200, total_operations = 300, definitive = true });
        using var locked = await world.Client.PutAsJsonAsync(Route, new { deductible_operations = 1, total_operations = 2 });
        using var missing = await world.Client.PutAsJsonAsync(Route, new { });
        using var types = await world.Client.PutAsJsonAsync(Route, new { deductible_operations = "x", total_operations = -1, definitive = "maybe" });
        using var inconsistent = await world.Client.PutAsJsonAsync(ProRataRoot + "/2026", new { deductible_operations = 3, total_operations = 2 });
        var current = await world.Client.ReadDataAsync(Route);
        var next = await world.Client.ReadDataAsync(ProRataRoot + "/2026");
        var foreign = await other.Client.ReadDataAsync(Route);

        Assert.Equal((JsonValueKind.Null, 100), (empty.GetProperty("rate").ValueKind, empty.GetProperty("percentage_in_force").GetInt32()));
        var provisional = await saved.DataAsync();
        Assert.Equal(("100.00", "300.00", 34), (provisional.Text("deductible_operations"), provisional.Text("total_operations"), provisional.GetProperty("provisional_percentage").GetInt32()));
        var definitive = await closed.DataAsync();
        Assert.Equal((34, 67, true), (definitive.GetProperty("provisional_percentage").GetInt32(), definitive.GetProperty("definitive_percentage").GetInt32(), definitive.GetProperty("is_definitive").GetBoolean()));
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("italian_vat_pro_rata_year_closed", (await locked.ReadJsonAsync()).Code());
        Assert.Equal(["deductible_operations", "total_operations"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(missing)).Order(StringComparer.Ordinal));
        Assert.Equal(["deductible_operations", "definitive", "total_operations"], (await UsTaxTestSupport.UsTaxErrorKeysAsync(types)).Order(StringComparer.Ordinal));
        Assert.Equal("italian_vat_pro_rata_operations_inconsistent", (await inconsistent.ReadJsonAsync()).Code());
        Assert.Equal(67, current.GetProperty("percentage_in_force").GetInt32());
        Assert.Equal((JsonValueKind.Null, 67), (next.GetProperty("rate").ValueKind, next.GetProperty("percentage_in_force").GetInt32()));
        Assert.Equal((JsonValueKind.Null, 100), (foreign.GetProperty("rate").ValueKind, foreign.GetProperty("percentage_in_force").GetInt32()));
    }
}
