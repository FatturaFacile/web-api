// <copyright file="MultiBranchGeoPricingApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.TaxEngine;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Geographic price lists and branch profit and loss of the multi-branch module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class MultiBranchGeoPricingApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/multi-branch";
    private const string Lists = Root + "/geo-price-lists";
    private const string Report = Root + "/reports/branch-profit-and-loss";

    /// <summary>Price lists are created, listed, changed and deleted, with their item prices.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PriceLists_AreManaged()
    {
        var (client, world) = await StartAsync("GeoCrud", "CH");
        using var http = client;
        var product = await ProductAsync(world.Tenant, 100m);
        var request = new
        {
            code = "ti-zone",
            name = "Ticino",
            currency_code = "chf",
            regional_markup_or_discount_pct = 10,
            region_canton_or_branch_list = new { cantons = new[] { "ti", "TI" } },
            overrides = new[] { new { product_id = product, override_unit_price = 90, min_quantity = 10 } },
        };

        var created = await DataAsync(await client.PostJsonAsync(Lists, request), HttpStatusCode.Created);
        var id = created.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync(Lists, request);
        using var empty = await client.PostJsonAsync(Lists, new { });
        using var badReferences = await client.PostJsonAsync(Lists, new { code = "x", name = "X", currency_code = "CHF", base_price_list_id = Guid.NewGuid(), region_canton_or_branch_list = new { branch_ids = new[] { Guid.NewGuid() } } });
        using var noTiers = await client.PostJsonAsync(Lists, new { code = "y", name = "Y", currency_code = "CHF", transport_zone_surcharge_type = "PerWeightTier" });
        using var tooHigh = await client.PutJsonAsync($"{Lists}/{id}", new { transport_zone_surcharge_type = "Percentage", transport_zone_surcharge_value = 101 });
        using var window = await client.PutJsonAsync($"{Lists}/{id}", new { valid_from = "2026-05-01", valid_to = "2026-04-01" });
        using var twice = await client.PutJsonAsync($"{Lists}/{id}/overrides", new { overrides = new[] { new { product_id = product, override_unit_price = 1 }, new { product_id = product, override_unit_price = 2 } } });
        using var unknownProduct = await client.PutJsonAsync($"{Lists}/{id}/overrides", new { overrides = new[] { new { product_id = Guid.NewGuid(), override_unit_price = 1 } } });
        using var absent = await client.PutJsonAsync($"{Lists}/{id}/overrides", new { });
        var changed = await DataAsync(await client.PutJsonAsync($"{Lists}/{id}", new { name = "Ticino 2" }));
        var synced = await DataAsync(await client.PutJsonAsync($"{Lists}/{id}/overrides", new { overrides = new[] { new { product_id = product, override_unit_price = 85.5, min_quantity = 10 } } }));
        var listed = await DataAsync(await client.GetAtAsync($"{Lists}?search=ti-&is_active=true&currency_code=CHF"));
        var none = await DataAsync(await client.GetAtAsync($"{Lists}?is_active=false"));
        var shown = await DataAsync(await client.GetAtAsync($"{Lists}/{id}"));
        var branch = await BranchAsync(client, new { branch_code = "lu", name = "Lugano", branch_type = "RetailStore", canton_code = "ti", default_language = "it", default_geo_price_list_id = id });
        using var inUse = await client.DeleteAtAsync($"{Lists}/{id}");
        using var released = await client.PutJsonAsync($"{Root}/branches/{branch}", new { default_geo_price_list_id = (string?)null });
        using var deleted = await client.DeleteAtAsync($"{Lists}/{id}");
        using var gone = await client.GetAtAsync($"{Lists}/{id}");

        Assert.Equal("TI-ZONE", created.GetProperty("code").GetString());
        Assert.Equal(1, created.GetProperty("region_canton_or_branch_list").GetProperty("cantons").GetArrayLength());
        Assert.Equal(1, created.GetProperty("overrides_count").GetInt32());
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        Assert.True((await empty.ReadJsonAsync()).HasError("name"));
        var references = await badReferences.ReadJsonAsync();
        Assert.True(references.HasError("base_price_list_id"));
        Assert.True(references.HasError("region_canton_or_branch_list.branch_ids.0"));
        Assert.Equal("weight_tiers_required", await CodeAsync(noTiers, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("surcharge_percentage_invalid", await CodeAsync(tooHigh, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("validity_window_invalid", await CodeAsync(window, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("override_duplicate", await CodeAsync(twice, HttpStatusCode.UnprocessableEntity));
        Assert.True((await unknownProduct.ReadJsonAsync()).HasError("overrides.0.product_id"));
        Assert.True((await absent.ReadJsonAsync()).HasError("overrides"));
        Assert.Equal("Ticino 2", changed.GetProperty("name").GetString());
        Assert.Equal(1, changed.GetProperty("overrides_count").GetInt32());
        Assert.Equal(85.5m, synced.GetProperty("overrides")[0].GetProperty("override_unit_price").GetDecimal());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(JsonValueKind.Null, listed[0].GetProperty("overrides").ValueKind);
        Assert.Equal(0, none.GetArrayLength());
        Assert.Equal(10m, shown.GetProperty("regional_markup_or_discount_pct").GetDecimal());
        Assert.Equal("price_list_in_use", await CodeAsync(inUse, HttpStatusCode.Conflict));
        Assert.Equal(HttpStatusCode.OK, released.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("price_list_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The price follows the zone, the item price, the default list of the branch and the exchange rate.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Prices_AreResolved()
    {
        var (client, world) = await StartAsync("GeoPrice", "CH");
        using var http = client;
        var product = await ProductAsync(world.Tenant, 100m);
        var unpriced = await ProductAsync(world.Tenant, 0m);
        var zone = await DataAsync(
            await client.PostJsonAsync(Lists, new
            {
                code = "zone",
                name = "Zone",
                currency_code = "CHF",
                regional_markup_or_discount_pct = 10,
                transport_zone_surcharge_type = "PerWeightTier",
                transport_zone_weight_tiers = new[] { new { up_to_kg = (decimal?)10, amount = 5 }, new { up_to_kg = (decimal?)null, amount = 20 } },
                region_canton_or_branch_list = new { cantons = new[] { "TI" } },
                overrides = new[] { new { product_id = product, override_unit_price = 80, min_quantity = 10 } },
            }),
            HttpStatusCode.Created);
        var fallback = await DataAsync(
            await client.PostJsonAsync(Lists, new { code = "fallback", name = "Fallback", currency_code = "CHF", region_canton_or_branch_list = new { countries = new[] { "LI" } } }),
            HttpStatusCode.Created);
        var fallbackId = fallback.GetProperty("id").GetString();
        var branch = await BranchAsync(client, new { branch_code = "zh", name = "Zurich", branch_type = "RetailStore", canton_code = "zh", default_language = "de", default_geo_price_list_id = fallbackId });

        var marked = await DataAsync(await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 2, canton = "TI", weight_kg = 25, date = "2026-03-01" }));
        var item = await DataAsync(await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 10, canton = "ti", weight_kg = 1 }));
        var byBranch = await DataAsync(await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 1, branch_id = branch }));
        var explicitList = await DataAsync(await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 1, price_list_id = fallbackId }));
        using var noList = await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 1, canton = "GE" });
        using var noPrice = await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = unpriced, quantity = 1, canton = "TI" });
        using var noProduct = await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = Guid.NewGuid(), quantity = 1 });
        using var noRate = await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 1, canton = "TI", currency = "EUR", date = "2026-03-01" });
        using var badInput = await client.PostJsonAsync($"{Lists}/resolve-price", new { quantity = 0 });
        await RateAsync(world.Tenant, "CHF", new DateOnly(2026, 2, 27), 2m);
        var converted = await DataAsync(await client.PostJsonAsync($"{Lists}/resolve-price", new { product_id = product, quantity = 1, canton = "TI", currency = "EUR", weight_kg = 1, date = "2026-03-01" }));

        Assert.Equal("base_price_list_markup", marked.GetProperty("source").GetString());
        Assert.Equal(zone.GetProperty("id").GetString(), marked.GetProperty("price_list_id").GetString());
        Assert.Equal((110m, 220m, 20m, 240m), (Money(marked, "unit_price"), Money(marked, "line_subtotal"), Money(marked, "transport_surcharge"), Money(marked, "line_total")));
        Assert.Equal("item_override", item.GetProperty("source").GetString());
        Assert.Equal((80m, 805m), (Money(item, "unit_price"), Money(item, "line_total")));
        Assert.Equal("FALLBACK", byBranch.GetProperty("price_list_code").GetString());
        Assert.Equal("FALLBACK", explicitList.GetProperty("price_list_code").GetString());
        Assert.Equal("price_list_not_found", await CodeAsync(noList, HttpStatusCode.NotFound));
        Assert.Equal("price_not_found", await CodeAsync(noPrice, HttpStatusCode.NotFound));
        Assert.Equal("product_not_found", await CodeAsync(noProduct, HttpStatusCode.NotFound));
        Assert.Equal("exchange_rate_missing", await CodeAsync(noRate, HttpStatusCode.UnprocessableEntity));
        Assert.True((await badInput.ReadJsonAsync()).HasError("product_id"));
        Assert.Equal("EUR", converted.GetProperty("currency").GetString());
        Assert.Equal((55m, 2.5m), (Money(converted, "unit_price"), Money(converted, "transport_surcharge")));
    }

    /// <summary>Invoices and ledger costs are attributed to the active branch and reported by branch.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ProfitAndLoss_IsReportedByBranch()
    {
        var (client, world) = await StartAsync("GeoPnl", "IT");
        using var http = client;
        // The invoicing world already has its ledger open
        var accounts = (await factory.PostingAccountsAsync(world.Tenant))
            .ToDictionary(a => a.Key, a => a.Value.ToString("D"), StringComparer.Ordinal);
        var cogs = (await client.CreateAccountAsync("5000", type: "cogs")).GetProperty("id").GetString()!;
        var customer = await factory.AddContactAsync(world.Tenant, "Acme");
        var branch = await BranchAsync(client, new { branch_code = "mi", name = "Milano", branch_type = "RetailStore" });
        var other = await BranchAsync(client, new { branch_code = "to", name = "Torino", branch_type = "RetailStore" });
        client.DefaultRequestHeaders.Add("X-Branch-Id", branch);
        var invoice = Guid.Parse((await client.CreateInvoiceAsync(customer)).GetProperty("id").GetString()!);
        await ApproveAsync(invoice);
        await JournalAsync(client, cogs, accounts["bank"], 30m);
        await JournalAsync(client, accounts[PostingAccountRoles.PurchaseExpense], accounts["bank"], 10m);
        _ = client.DefaultRequestHeaders.Remove("X-Branch-Id");
        await JournalAsync(client, cogs, accounts["bank"], 7m);

        var all = await DataAsync(await client.GetAtAsync($"{Report}?from=2026-01-01&to=2026-12-31"));
        var narrowed = await DataAsync(await client.GetAtAsync($"{Report}?from=2026-01-01&to=2026-12-31&branch_ids={branch},{other}"));
        using var noPeriod = await client.GetAtAsync(Report);
        using var unknown = await client.GetAtAsync($"{Report}?from=2026-01-01&to=2026-12-31&branch_ids[]={Guid.NewGuid()}");
        using var invalid = await client.GetAtAsync($"{Report}?from=2026-01-01&to=2026-12-31&branch_ids=x");
        using var usedBranch = await client.DeleteAtAsync($"{Root}/branches/{branch}");

        var milan = all.GetProperty("rows").EnumerateArray().Single(r => string.Equals(r.GetProperty("branch_code").GetString(), "MI", StringComparison.Ordinal));
        Assert.Equal((100m, 30m, 10m, 70m, 60m), (Money(milan, "revenue"), Money(milan, "cogs"), Money(milan, "direct_expenses"), Money(milan, "gross_margin"), Money(milan, "net_margin")));
        Assert.Contains(all.GetProperty("rows").EnumerateArray(), r => r.GetProperty("branch_id").ValueKind == JsonValueKind.Null);
        Assert.Equal(37m, Money(all.GetProperty("consolidated"), "cogs"));
        Assert.Equal(2, narrowed.GetProperty("rows").GetArrayLength());
        Assert.Equal(30m, Money(narrowed.GetProperty("consolidated"), "cogs"));
        Assert.True((await noPeriod.ReadJsonAsync()).HasError("from"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("branch_ids.0"));
        Assert.True((await invalid.ReadJsonAsync()).HasError("branch_ids.0"));
        Assert.Equal("branch_has_documents", await CodeAsync(usedBranch, HttpStatusCode.Conflict));
    }

    private static decimal Money(JsonElement row, string name) => row.GetProperty(name).GetDecimal();

    private static async Task JournalAsync(HttpClient client, string debit, string credit, decimal amount)
    {
        using var response = await client.PostJsonAsync("/api/v1/general-ledger/journals", new
        {
            posting_date = "2026-03-31",
            description = string.Create(CultureInfo.InvariantCulture, $"Cost {amount}"),
            status = "posted",
            lines = new object[] { new { account_id = debit, debit_amount = amount }, new { account_id = credit, credit_amount = amount } },
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<string> BranchAsync(HttpClient client, object body) =>
        (await DataAsync(await client.PostJsonAsync($"{Root}/branches", body), HttpStatusCode.Created)).GetProperty("id").GetString()!;

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private Task<Guid> ProductAsync(Guid tenant, decimal salePrice) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var product = new CatalogProduct("GEO-" + Guid.NewGuid().ToString("N")[..8], "Zone part");
            product.AssignTenant(tenant);
            product.SetPricing(0m, salePrice, 8.1m);
            _ = context.Set<CatalogProduct>().Add(product);
            _ = await context.SaveChangesAsync();
            return product.Id;
        });

    private Task<bool> RateAsync(Guid tenant, string currency, DateOnly day, decimal perEuro) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var rate = new TaxEngineExchangeRate { Currency = currency, RateDate = day, RatePerEur = perEuro };
            rate.AssignTenant(tenant);
            _ = context.Set<TaxEngineExchangeRate>().Add(rate);
            _ = await context.SaveChangesAsync();
            return true;
        });

    private Task<bool> ApproveAsync(Guid invoiceId) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var invoice = await context.Set<Invoice>().IgnoreQueryFilters().SingleAsync(i => i.Id == invoiceId);
            context.Entry(invoice).Property(i => i.Status).CurrentValue = InvoiceStatuses.Approved;
            _ = await context.SaveChangesAsync();
            return true;
        });

    private async Task<(HttpClient Client, CatalogWorld World)> StartAsync(string label, string country)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, country);
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}
