// <copyright file="ItalianVatRegisterBridgeTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatRegisterBridgeTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly object February = new { from = "2025-02-01", to = "2025-02-28" };

    [Fact]
    public async Task Corrispettivi_AreRecordedOnceAndWhatCannotBeRecordedIsReported()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvbRun");
        using var other = await factory.SeedItalianVatWorldAsync("IvbOther");
        _ = await factory.AddCorrispettivoAsync(world.Tenant, 1, 22m, 100m);
        _ = await factory.AddCorrispettivoAsync(world.Tenant, 2, 10m, 50m);
        var withoutNature = await factory.AddCorrispettivoAsync(world.Tenant, 3, 0m, 10m);
        using var first = new HttpRequestMessage(HttpMethod.Post, BridgeRoute) { Content = JsonContent.Create(February) };
        first.Headers.Add("Idempotency-Key", "iv-bridge-1");
        using var second = new HttpRequestMessage(HttpMethod.Post, BridgeRoute) { Content = JsonContent.Create(February) };
        second.Headers.Add("Idempotency-Key", "iv-bridge-1");

        using var run = await world.Client.SendAsync(first);
        using var replay = await world.Client.SendAsync(second);
        using var rerun = await world.Client.PostAsJsonAsync(BridgeRoute, February);
        using var foreign = await other.Client.PostAsJsonAsync(BridgeRoute, February);

        var result = await run.DataAsync();
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (run.StatusCode, replay.StatusCode));
        Assert.Equal((2, 0), (result.GetProperty("recorded").GetInt32(), result.GetProperty("existing").GetInt32()));
        Assert.Equal(2, (await replay.DataAsync()).GetProperty("recorded").GetInt32());
        var skipped = Assert.Single(result.GetProperty("skipped").EnumerateArray().ToArray());
        Assert.Equal("vat_nature_required", skipped.Text("code"));
        var parameters = skipped.GetProperty("params");
        Assert.Equal(("daily_corrispettivo", withoutNature.ToString(), "0.00"), (parameters.Text("source"), parameters.Text("id"), parameters.Text("rate")));
        var again = await rerun.DataAsync();
        Assert.Equal((0, 2), (again.GetProperty("recorded").GetInt32(), again.GetProperty("existing").GetInt32()));
        Assert.Equal(0, (await foreign.DataAsync()).GetProperty("recorded").GetInt32());

        var section = await world.Client.SectionIdAsync("COR");
        var register = await world.Client.ReadDataAsync($"{RegistersRoot}/{section}?from=2025-02-01&to=2025-02-28");
        Assert.Equal(["COR-2025-02-01", "COR-2025-02-02"], register.GetProperty("entries").EnumerateArray().Select(e => e.Text("document_number")));
        Assert.Equal("150.00", register.GetProperty("totals").Text("taxable"));
    }

    [Fact]
    public async Task Corrispettivi_ReportAClosedPeriod()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvbClosed");
        _ = await factory.AddCorrispettivoAsync(world.Tenant, 5, 22m, 100m);
        var section = await world.Client.SectionIdAsync("COR");
        _ = await world.Client.RecordEntryAsync(section);
        _ = await world.Client.PrintAsync(section);

        using var response = await world.Client.PostAsJsonAsync(BridgeRoute, February);

        var result = await response.DataAsync();
        Assert.Equal(0, result.GetProperty("recorded").GetInt32());
        Assert.Equal("period_locked", result.GetProperty("skipped")[0].Text("code"));
    }

    [Fact]
    public async Task Corrispettivi_RejectAnInvalidPeriodWith422()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvbInvalid");

        using var empty = await world.Client.PostAsJsonAsync(BridgeRoute, new { });
        using var reversed = await world.Client.PostAsJsonAsync(BridgeRoute, new { from = "2025-02-02", to = "2025-02-01" });

        Assert.Equal((HttpStatusCode.UnprocessableEntity, HttpStatusCode.UnprocessableEntity), (empty.StatusCode, reversed.StatusCode));
        Assert.Equal(["to"], await UsTaxTestSupport.UsTaxErrorKeysAsync(reversed));
    }
}
