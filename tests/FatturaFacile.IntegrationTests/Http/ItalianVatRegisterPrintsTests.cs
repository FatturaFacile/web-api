// <copyright file="ItalianVatRegisterPrintsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatRegisterPrintsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Register_ShowsTheLinesAndTotalsOfThePeriod()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpShow");
        var section = await world.Client.SectionIdAsync("VEN");
        _ = await world.Client.RecordEntryAsync(section);
        _ = await world.Client.CreateAsync(EntriesRoot, new { section_id = section, entry_date = "2025-02-11", taxable_amount = 50, vat_nature = "N4" });
        _ = await world.Client.RecordEntryAsync(section, "2025-05-01");

        var register = await world.Client.ReadDataAsync($"{RegistersRoot}/{section}?from=2025-02-01&to=2025-02-28");
        using var noPeriod = await world.Client.GetAsync(new Uri($"{RegistersRoot}/{section}", UriKind.Relative));
        using var badPeriod = await world.Client.GetAsync(new Uri($"{RegistersRoot}/{section}?from=x&to=2025-02-28", UriKind.Relative));

        Assert.Equal("VEN", register.GetProperty("section").Text("code"));
        Assert.Equal(2, register.GetProperty("entries").GetArrayLength());
        var rate = Assert.Single(register.GetProperty("by_rate").EnumerateArray().ToArray());
        var nature = Assert.Single(register.GetProperty("by_nature").EnumerateArray().ToArray());
        Assert.Equal(("22.00", 1, "100.00", "22.00"), (rate.Text("rate"), rate.GetProperty("count").GetInt32(), rate.Text("taxable"), rate.Text("vat")));
        Assert.Equal(("N4", "50.00"), (nature.Text("nature"), nature.Text("taxable")));
        var totals = register.GetProperty("totals");
        Assert.Equal(("150.00", "22.00", "0.00", "0.00", "172.00"), (totals.Text("taxable"), totals.Text("vat"), totals.Text("deductible_vat"), totals.Text("non_deductible_vat"), totals.Text("gross")));
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (noPeriod.StatusCode, badPeriod.StatusCode));
    }

    [Fact]
    public async Task Print_LocksTheLinesAndVerifies()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpPrint");
        var section = await world.Client.SectionIdAsync("VEN");
        _ = await world.Client.RecordEntryAsync(section);
        _ = await world.Client.RecordEntryAsync(section);
        var path = $"{RegistersRoot}/{section}/prints";
        var body = new { year = 2025, period_to = "2025-03-31" };
        using var first = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        first.Headers.Add("Idempotency-Key", "iv-print-1");
        using var second = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        second.Headers.Add("Idempotency-Key", "iv-print-1");

        using var created = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);
        using var nothing = await world.Client.PostAsJsonAsync(path, body);

        var json = await created.ReadJsonAsync();
        var print = json.GetProperty("data");
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replay.StatusCode));
        Assert.Equal("Register printed", json.GetProperty("message").GetString());
        Assert.Equal((1, 2, 2, "200.00", "44.00", "VEN/2025/1-1"), (print.GetProperty("first_protocol").GetInt32(), print.GetProperty("last_protocol").GetInt32(), print.GetProperty("entries_count").GetInt32(), print.Text("total_taxable"), print.Text("total_vat"), print.Text("stamp_reference")));
        Assert.Equal(("2025-02-10", "2025-03-31", 64), (print.Text("period_from"), print.Text("period_to"), print.Text("content_hash")!.Length));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal("italian_vat_print_nothing_to_print", (await nothing.ReadJsonAsync()).Code());

        var verification = await world.Client.ReadDataAsync($"{PrintsRoot}/{print.Id()}/verify");
        var register = await world.Client.ReadDataAsync($"{RegistersRoot}/{section}?from=2025-01-01&to=2025-12-31");

        Assert.True(verification.GetProperty("intact").GetBoolean());
        Assert.Equal((print.Text("content_hash"), 2), (verification.Text("actual_hash"), verification.GetProperty("actual_count").GetInt32()));
        Assert.All(register.GetProperty("entries").EnumerateArray().ToArray(), e => Assert.Equal((print.Id(), true), (e.Text("print_id"), e.GetProperty("is_locked").GetBoolean())));
    }

    [Fact]
    public async Task Print_RefusesInvalidRequests()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpRefused");
        var section = await world.Client.SectionIdAsync("VEN");
        var entry = await world.Client.RecordEntryAsync(section);
        _ = await world.Client.RecordEntryAsync(section);
        using var deleted = await world.Client.DeleteAsync(new Uri($"{EntriesRoot}/{entry.Id()}", UriKind.Relative));
        var path = $"{RegistersRoot}/{section}/prints";

        using var empty = await world.Client.PostAsJsonAsync(path, new { });
        using var year = await world.Client.PostAsJsonAsync(path, new { year = 2024, period_to = "2025-03-31" });
        using var gap = await world.Client.PostAsJsonAsync(path, new { year = 2025, period_to = "2025-03-31" });
        using var unknown = await world.Client.PostAsJsonAsync($"{RegistersRoot}/{Guid.CreateVersion7()}/prints", new { year = 2025, period_to = "2025-03-31" });

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.All(new[] { empty, year, gap }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("italian_vat_print_period_invalid", (await year.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_print_protocol_gap", (await gap.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task IndexAndPdf_FilterAndStayInTheTenant()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvpList");
        using var other = await factory.SeedItalianVatWorldAsync("IvpForeign");
        var sales = await world.Client.SectionIdAsync("VEN");
        var purchases = await world.Client.SectionIdAsync("ACQ");
        _ = await world.Client.RecordEntryAsync(sales);
        _ = await world.Client.RecordEntryAsync(purchases);
        var print = await world.Client.PrintAsync(sales);
        _ = await world.Client.PrintAsync(purchases);

        var all = await world.Client.ReadDataAsync(PrintsRoot);
        var filtered = await world.Client.ReadDataAsync($"{PrintsRoot}?section_id={sales}&year=2025");
        var none = await world.Client.ReadDataAsync($"{PrintsRoot}?year=2024");
        var foreign = await other.Client.ReadDataAsync(PrintsRoot);
        using var badYear = await world.Client.GetAsync(new Uri(PrintsRoot + "?year=1999", UriKind.Relative));
        using var badSection = await world.Client.GetAsync(new Uri(PrintsRoot + "?section_id=x", UriKind.Relative));
        using var unavailable = await world.Client.GetAsync(new Uri($"{PrintsRoot}/{print.Id()}/pdf", UriKind.Relative));
        using var foreignPdf = await other.Client.GetAsync(new Uri($"{PrintsRoot}/{print.Id()}/pdf", UriKind.Relative));
        using var foreignVerify = await other.Client.GetAsync(new Uri($"{PrintsRoot}/{print.Id()}/verify", UriKind.Relative));
        using var foreignRegister = await other.Client.GetAsync(new Uri($"{RegistersRoot}/{sales}?from=2025-01-01&to=2025-12-31", UriKind.Relative));

        Assert.Equal((2, 1, 0, 0), (all.GetArrayLength(), filtered.GetArrayLength(), none.GetArrayLength(), foreign.GetArrayLength()));
        Assert.Equal(print.Id(), filtered[0].Id());
        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (badYear.StatusCode, badSection.StatusCode));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, unavailable.StatusCode);
        Assert.Equal("italian_vat_pdf_unavailable", (await unavailable.ReadJsonAsync()).Code());
        Assert.All(new[] { foreignPdf, foreignVerify, foreignRegister }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }
}
