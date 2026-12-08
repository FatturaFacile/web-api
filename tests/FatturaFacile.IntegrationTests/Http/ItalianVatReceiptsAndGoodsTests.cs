// <copyright file="ItalianVatReceiptsAndGoodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ItalianVatPlafondTestSupport;
using static FatturaFacile.IntegrationTests.Support.ItalianVatTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ItalianVatReceiptsAndGoodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Ventilation_IsPreviewedAndRegisteredOnce()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvrVent");

        var preview = await (await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/ventilation/preview", VentilationBody())).DataAsync();
        using var created = await PostWithKeyAsync(world.Client, $"{ReceiptsRoot}/ventilation", VentilationBody(), "iv-vent-1");
        using var replay = await PostWithKeyAsync(world.Client, $"{ReceiptsRoot}/ventilation", VentilationBody(), "iv-vent-1");
        using var byRate = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-11", lines = new[] { new { rate = 22, gross = 122 } } });

        Assert.Equal(("864.53", "135.47"), (preview.Text("total_taxable"), preview.Text("total_vat")));
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replay.StatusCode, byRate.StatusCode));
        var json = await created.ReadJsonAsync();
        Assert.Equal("Takings registered", json.GetProperty("message").GetString());
        var data = json.GetProperty("data");
        var ventilation = data.GetProperty("ventilation");
        Assert.Equal(ventilation.Id(), (await replay.DataAsync()).GetProperty("ventilation").Id());
        Assert.Equal(("1000.00", "864.53", "2025-02-10"), (ventilation.Text("gross_takings"), ventilation.Text("total_taxable"), ventilation.Text("entry_date")));
        Assert.Equal(3, ventilation.GetProperty("purchase_basis").GetArrayLength());
        var entries = data.GetProperty("entries").EnumerateArray().ToList();
        Assert.Equal(3, entries.Count);
        Assert.Equal(("COR-20250210", "Ventilation 60.00%", "vat_ventilation", ventilation.Id()), (entries[0].Text("document_number"), entries[0].Text("notes"), entries[0].Text("source_type"), entries[0].Text("source_id")));
        var line = Assert.Single((await byRate.DataAsync()).EnumerateArray());
        Assert.Equal(("100.00", "22.00", 4), (line.Text("taxable_amount"), line.Text("vat_amount"), line.GetProperty("protocol_number").GetInt32()));
    }

    [Fact]
    public async Task Receipts_RefuseInvalidTakings()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvrInvalid");
        var sales = await world.Client.SectionIdAsync("VEN");

        using var empty = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/ventilation", new { });
        using var preview = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/ventilation/preview", new { entry_date = "2025-02-10", gross_takings = 10, purchase_basis = new[] { new { rate = 22, amount = 0 } } });
        using var types = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-10", lines = new[] { new { rate = "x", gross = 1 } } });
        using var half = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-10", lines = new[] { new { rate = 22, gross = 10 }, new { rate = 0, gross = 5 } } });
        using var wrong = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-10", section_id = sales, lines = new[] { new { rate = 22, gross = 10 } } });
        using var unknown = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-10", section_id = Guid.CreateVersion7(), lines = new[] { new { rate = 22, gross = 10 } } });
        var next = await (await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", new { entry_date = "2025-02-10", lines = new[] { new { rate = 22, gross = 10 } } })).DataAsync();

        Assert.All(new[] { empty, preview, types, half, wrong }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Contains("lines.0.rate", await UsTaxTestSupport.UsTaxErrorKeysAsync(types));
        Assert.Equal("italian_vat_purchase_basis_empty", (await preview.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_vat_nature_required", (await half.ReadJsonAsync()).Code());
        Assert.Equal("italian_vat_section_not_receipts", (await wrong.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(1, next[0].GetProperty("protocol_number").GetInt32());
    }

    [Fact]
    public async Task Receipts_InAPrintedPeriod_Conflict()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvrLocked");
        var section = await world.Client.SectionIdAsync("COR");
        var body = new { entry_date = "2025-02-10", lines = new[] { new { rate = 22, gross = 10 } } };
        _ = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", body);
        _ = await world.Client.PrintAsync(section);

        using var byRate = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/by-rate", body);
        using var ventilation = await world.Client.PostAsJsonAsync($"{ReceiptsRoot}/ventilation", VentilationBody());

        Assert.Equal((HttpStatusCode.Conflict, HttpStatusCode.Conflict), (byRate.StatusCode, ventilation.StatusCode));
        Assert.Equal("italian_vat_period_locked", (await ventilation.ReadJsonAsync()).Code());
    }

    [Fact]
    public async Task Goods_AreRecordedListedAndBalanced()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvrGoods");
        using var other = await factory.SeedItalianVatWorldAsync("IvrGoodsOther");
        var contact = await factory.AddItalianContactAsync(world.Tenant);

        using var received = await PostWithKeyAsync(world.Client, MovementsRoot, MovementBody(contact), "iv-goods-1");
        using var replay = await PostWithKeyAsync(world.Client, MovementsRoot, MovementBody(contact), "iv-goods-1");
        var returned = await world.Client.CreateAsync(MovementsRoot, MovementBody(contact, "returned", 2m));
        using var tooMuch = await world.Client.PostAsJsonAsync(MovementsRoot, MovementBody(contact, "sold", 4m));
        using var foreignContact = await other.Client.PostAsJsonAsync(MovementsRoot, MovementBody(contact));
        var list = await world.Client.ReadDataAsync($"{MovementsRoot}?contact_id={contact}&from=2025-01-01&to=2025-12-31");
        var balances = await world.Client.ReadDataAsync($"{BalancesRoot}?as_of=2025-12-31");
        var foreignList = await other.Client.ReadDataAsync(MovementsRoot);
        var foreignBalances = await other.Client.ReadDataAsync(BalancesRoot);

        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (received.StatusCode, replay.StatusCode));
        var json = await received.ReadJsonAsync();
        Assert.Equal("Movement registered", json.GetProperty("message").GetString());
        var first = json.GetProperty("data");
        Assert.Equal(first.Id(), (await replay.DataAsync()).Id());
        Assert.Equal(("5.000", "10.00", "pz"), (first.Text("quantity"), first.Text("value"), first.Text("unit")));
        Assert.Equal(2, returned.GetProperty("protocol_number").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal("italian_vat_goods_insufficient_balance", (await tooMuch.ReadJsonAsync()).Code());
        Assert.Contains("contact_id", await UsTaxTestSupport.UsTaxErrorKeysAsync(foreignContact));
        Assert.Equal(2, list.GetArrayLength());
        var balance = Assert.Single(balances.EnumerateArray());
        Assert.Equal(("3.00", "0.00", "Bolts"), (balance.Text("held_quantity"), balance.Text("held_value"), balance.Text("description")));
        Assert.Equal((0, 0), (foreignList.GetArrayLength(), foreignBalances.GetArrayLength()));
    }

    [Fact]
    public async Task Goods_RefuseInvalidRequests()
    {
        using var world = await factory.SeedItalianVatWorldAsync("IvrGoodsInvalid");
        var contact = await factory.AddItalianContactAsync(world.Tenant);
        var sales = await world.Client.SectionIdAsync("VEN");

        using var empty = await world.Client.PostAsJsonAsync(MovementsRoot, new { });
        using var wrong = await world.Client.PostAsJsonAsync(MovementsRoot, new { section_id = sales, movement_date = "2025-02-10", movement_type = "received", contact_id = contact, description = "Bolts", quantity = 1 });
        using var unknown = await world.Client.PostAsJsonAsync(MovementsRoot, new { section_id = Guid.CreateVersion7(), movement_date = "2025-02-10", movement_type = "received", contact_id = contact, description = "Bolts", quantity = 1 });
        using var period = await world.Client.GetAsync(new Uri($"{MovementsRoot}?from=2025-02-01&to=2025-01-01", UriKind.Relative));
        using var filter = await world.Client.GetAsync(new Uri($"{BalancesRoot}?contact_id=x", UriKind.Relative));

        Assert.All(new[] { empty, wrong, period, filter }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal("italian_vat_section_not_goods_register", (await wrong.ReadJsonAsync()).Code());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
