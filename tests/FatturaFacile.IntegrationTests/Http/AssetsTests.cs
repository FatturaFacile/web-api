// <copyright file="AssetsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The registration of assets from purchases, the pending lines, the tags and the asset changes.</summary>
/// <param name="factory">The API host.</param>
public sealed class AssetsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/eam";

    private const string Assets = Root + "/assets";

    [Fact]
    public async Task Asset_IsRegisteredFromAnInvoiceLine_AndLeavesThePendingList()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamAcquireLine");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-EAM-1", Net = 1000m, Lines = 2 });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var category = await client.CreateAsync(Root + "/categories", new { code = "MACH", name = "Machinery", useful_life_years = 5, statutory_rate_percent = 20m, salvage_value_percent = 10m });
        using var before = await client.GetAtAsync(Assets + "/pending-invoice-lines");

        using var acquired = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = invoice.LineIds[0], category_id = category.Id(), name = "Hydraulic press", serial_number = "SN-1", warranty_expiry_date = "2030-01-31" });
        using var after = await client.GetAtAsync(Assets + "/pending-invoice-lines");

        Assert.Equal(HttpStatusCode.Created, acquired.StatusCode);
        var asset = (await acquired.ReadJsonAsync()).GetProperty("data");
        Assert.Matches(@"^AST-\d{4}-00001$", Text(asset, "asset_number"));
        Assert.Equal(("registered", "Hydraulic press", "SN-1", "500.00", "50.00", "450.00", "500.00", "2030-01-31"), (Text(asset, "status"), Text(asset, "name"), Text(asset, "serial_number"), Text(asset, "acquisition_cost"), Text(asset, "salvage_value"), Text(asset, "depreciable_base"), Text(asset, "carrying_amount"), Text(asset, "warranty_expiry_date")));
        Assert.Equal(("20.00", 5, 60), (Text(asset, "depreciation_rate_percent"), asset.GetProperty("useful_life_years").GetInt32(), asset.GetProperty("useful_life_months").GetInt32()));
        Assert.Equal("TAG-" + Text(asset, "asset_number"), Text(asset, "barcode_tag"));
        Assert.Equal(2, PendingIds(await before.ReadJsonAsync()).Intersect(invoice.LineIds).Count());
        Assert.Equal([invoice.LineIds[1]], PendingIds(await after.ReadJsonAsync()).Intersect(invoice.LineIds));
    }

    [Fact]
    public async Task Asset_IsRegisteredFromAnOrderItem_WithTheOptionsOfTheForm()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamAcquireItem");
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-EAM-" + Guid.NewGuid().ToString("N")[..6], true, ("Lathe", 1m, 2000m));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var category = await client.CreateAsync(Root + "/categories", new { code = "LATHE", name = "Lathes", useful_life_years = 10 });
        var assetClass = await client.CreateAsync(Root + "/classes", new { code = "CNC", name = "CNC" });
        var location = await client.CreateAsync(Root + "/locations", new { code = "WS", name = "Workshop" });

        using var acquired = await client.PostAsJsonAsync(Assets + "/acquire", new
        {
            source_type = "purchase_order_item",
            source_id = order.ItemIds[0],
            category_id = category.Id(),
            asset_class_id = assetClass.Id(),
            location_id = location.Id(),
            salvage_value = 200.5m,
            useful_life_years = 8,
            fiscal_jurisdiction = "CH",
            incentive_regime = "super_ammortamento",
            incentive_rate_percent = 40m,
            incentive_installment_years = 2,
        });
        using var again = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "purchase_order_item", source_id = order.ItemIds[0], category_id = category.Id() });

        Assert.Equal(HttpStatusCode.Created, acquired.StatusCode);
        var asset = (await acquired.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Lathe", "2000.00", "200.50", 8, 96, "CH", assetClass.Id(), location.Id()), (Text(asset, "name"), Text(asset, "acquisition_cost"), Text(asset, "salvage_value"), asset.GetProperty("useful_life_years").GetInt32(), asset.GetProperty("useful_life_months").GetInt32(), Text(asset, "fiscal_jurisdiction"), Text(asset, "asset_class_id"), Text(asset, "location_id")));
        Assert.Equal(("40.0000", 2), (Text(asset, "incentive_rate_percent"), asset.GetProperty("incentive_installment_years").GetInt32()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        (await again.ReadJsonAsync()).AssertErrors("source_id");
    }

    [Fact]
    public async Task Acquire_RefusesWrongInput_AndForbiddenUsers()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamAcquireRules");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-EAM-2", Net = 100m, Lines = 1 });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var category = await client.CreateAsync(Root + "/categories", new { code = "CAT", name = "Category" });
        var line = invoice.LineIds[0];

        using var empty = await client.PostAsJsonAsync(Assets + "/acquire", new { });
        using var wrong = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "journal", source_id = line, category_id = category.Id(), fiscal_jurisdiction = "FR", incentive_regime = "magic", useful_life_years = 0 });
        using var unknownCategory = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = line, category_id = Guid.NewGuid() });
        using var unknownLine = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = Guid.NewGuid(), category_id = category.Id() });
        using var salvage = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = line, category_id = category.Id(), salvage_value = 100.01m });
        // Last: an acquisition that succeeds takes the line
        using var capitalize = await client.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = line, category_id = category.Id(), capitalize = true });
        using var forbidden = await reader.PostAsJsonAsync(Assets + "/acquire", new { source_type = "passive_invoice_line", source_id = line, category_id = category.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("source_type", "source_id", "category_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("source_type", "fiscal_jurisdiction", "incentive_regime", "useful_life_years");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCategory.StatusCode);
        (await unknownCategory.ReadJsonAsync()).AssertErrors("category_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownLine.StatusCode);
        (await unknownLine.ReadJsonAsync()).AssertErrors("source_id");
        Assert.Equal(HttpStatusCode.Created, capitalize.StatusCode);
        Assert.Equal("capitalized", (await capitalize.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, salvage.StatusCode);
        (await salvage.ReadJsonAsync()).AssertErrors("salvage_value");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task PendingInvoiceLines_AreFilteredSearchedAndScopedToTheTenant()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamPending");
        var mine = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-EAM-3", Net = 300m, Lines = 3 });
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var capital = await ctx.Set<PassiveInvoiceLine>().IgnoreQueryFilters().SingleAsync(l => l.Id == mine.LineIds[2]);
            ctx.Entry(capital).Property(nameof(PassiveInvoiceLine.IsCapitalAsset)).CurrentValue = true;
            _ = await ctx.SaveChangesAsync();
            return true;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var all = await client.GetAtAsync(Assets + "/pending-invoice-lines?per_page=100");
        using var capitalOnly = await client.GetAtAsync(Assets + "/pending-invoice-lines?only_capital=true&per_page=100");
        using var searched = await client.GetAtAsync(Assets + "/pending-invoice-lines?search=Line 2&per_page=100");
        using var values = await client.GetAtAsync(Assets + "/pending-invoice-lines?distinct=description");
        using var memberReads = await member.GetAtAsync(Assets + "/pending-invoice-lines");

        var body = await all.ReadJsonAsync();
        Assert.Equal(3, PendingIds(body).Intersect(mine.LineIds).Count());
        var row = body.GetProperty("data").EnumerateArray().Single(r => string.Equals(r.Id(), mine.LineIds[2].ToString(), StringComparison.Ordinal));
        Assert.Equal(("INV-EAM-3", "100.00", "EUR", true), (Text(row, "invoice_number"), Text(row, "line_total"), Text(row, "currency"), row.GetProperty("is_capital_asset").GetBoolean()));
        Assert.Equal(world.Supplier.ToString(), Text(row, "supplier_id"));
        Assert.False(string.IsNullOrWhiteSpace(Text(row, "supplier_name")));
        Assert.Equal([mine.LineIds[2]], PendingIds(await capitalOnly.ReadJsonAsync()).Intersect(mine.LineIds));
        Assert.Equal([mine.LineIds[1]], PendingIds(await searched.ReadJsonAsync()).Intersect(mine.LineIds));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.OK, memberReads.StatusCode);
    }

    [Fact]
    public async Task Tags_AreReadOneByOne_AndInBatches()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamTags");
        var (first, second, foreign) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var press = Asset("AST-TAG-2", "Press", world.Tenant);
            var lathe = Asset("AST-TAG-1", "Lathe", world.Tenant);
            lathe.Asset.SerialNumber = "SN-9";
            var other = Asset("AST-TAG-3", "Foreign", world.Foreign);
            ctx.Set<AssetCategory>().AddRange(press.Category, lathe.Category, other.Category);
            ctx.Set<ManagedAsset>().AddRange(press.Asset, lathe.Asset, other.Asset);
            _ = await ctx.SaveChangesAsync();
            return (press.Asset.Id, lathe.Asset.Id, other.Asset.Id);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var one = await client.GetAtAsync($"{Assets}/{first}/tag");
        using var batch = await client.GetAtAsync($"{Assets}/tags?asset_ids[]={first}&asset_ids[]={second}");
        using var plain = await client.GetAtAsync($"{Assets}/tags?asset_ids={second}");
        using var none = await client.GetAtAsync(Assets + "/tags");
        using var malformed = await client.GetAtAsync(Assets + "/tags?asset_ids[]=nope");
        using var unknown = await client.GetAtAsync($"{Assets}/tags?asset_ids[]={Guid.NewGuid()}");
        using var foreignTag = await client.GetAtAsync($"{Assets}/{foreign}/tag");
        using var missing = await client.GetAtAsync($"{Assets}/{Guid.NewGuid()}/tag");

        var tag = (await one.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("AST-TAG-2", "TAG-AST-TAG-2", "code128"), (Text(tag, "asset_number"), Text(tag, "barcode_value"), Text(tag, "barcode_symbology")));
        Assert.Equal(["Press", "AST-TAG-2"], tag.GetProperty("label_lines").EnumerateArray().Select(l => l.GetString()));
        using var payload = JsonDocument.Parse(Text(tag, "qr_payload"));
        Assert.Equal(("eam_asset", first.ToString(), "AST-TAG-2"), (Text(payload.RootElement, "type"), Text(payload.RootElement, "id"), Text(payload.RootElement, "number")));
        Assert.Equal(["AST-TAG-1", "AST-TAG-2"], (await batch.ReadJsonAsync()).Strings("asset_number"));
        Assert.Contains("S/N SN-9", (await plain.ReadJsonAsync()).GetProperty("data")[0].GetProperty("label_lines").EnumerateArray().Select(l => l.GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, none.StatusCode);
        (await none.ReadJsonAsync()).AssertErrors("asset_ids");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, malformed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignTag.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Asset_IsChangedPartially_AndLockedAssetsAreRefused()
    {
        var world = await factory.SeedPurchasesWorldAsync("EamPatch");
        var (open, locked, foreign) = await factory.InGlobalScopeAsync(async ctx =>
        {
            var press = Asset("AST-PATCH-1", "Press", world.Tenant);
            press.Asset.Description = "Keep me";
            var frozen = Asset("AST-PATCH-2", "Locked", world.Tenant);
            frozen.Asset.IsLocked = true;
            var other = Asset("AST-PATCH-3", "Foreign", world.Foreign);
            ctx.Set<AssetCategory>().AddRange(press.Category, frozen.Category, other.Category);
            ctx.Set<ManagedAsset>().AddRange(press.Asset, frozen.Asset, other.Asset);
            _ = await ctx.SaveChangesAsync();
            return (press.Asset.Id, frozen.Asset.Id, other.Asset.Id);
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var assetClass = await client.CreateAsync(Root + "/classes", new { code = "PATCH-CLASS", name = "Class" });

        using var changed = await client.PatchAsJsonAsync($"{Assets}/{open}", new { name = "Press 2", condition = "good", replacement_cost = 12.35m, serial_number = "SN-1", asset_class_id = assetClass.Id(), insurance_provider = "Safe", insured_value = 100m, warranty_expiry_date = "2031-05-06", specifications = new { power = "5kW" } });
        using var untouched = await client.PatchAsJsonAsync($"{Assets}/{open}", new { });
        using var cleared = await client.PatchAsJsonAsync($"{Assets}/{open}", new { description = (string?)null, insured_value = (string?)null, specifications = (string?)null });
        using var wrong = await client.PatchAsJsonAsync($"{Assets}/{open}", new { name = string.Empty, condition = "ruined", replacement_cost = -1, asset_class_id = Guid.NewGuid() });
        using var lockedPatch = await client.PatchAsJsonAsync($"{Assets}/{locked}", new { name = "Nope" });
        using var missing = await client.PatchAsJsonAsync($"{Assets}/{Guid.NewGuid()}", new { name = "Ghost" });
        using var foreignPatch = await client.PatchAsJsonAsync($"{Assets}/{foreign}", new { name = "Hijack" });
        using var forbidden = await reader.PatchAsJsonAsync($"{Assets}/{open}", new { name = "Nope" });

        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var asset = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Press 2", "good", "12.35", "SN-1", assetClass.Id(), "Safe", "100.00", "2031-05-06", "Keep me"), (Text(asset, "name"), Text(asset, "condition"), Text(asset, "replacement_cost"), Text(asset, "serial_number"), Text(asset, "asset_class_id"), Text(asset, "insurance_provider"), Text(asset, "insured_value"), Text(asset, "warranty_expiry_date"), Text(asset, "description")));
        Assert.Equal("5kW", Text(asset.GetProperty("specifications"), "power"));
        var same = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("Press 2", "SN-1"), (Text(same, "name"), Text(same, "serial_number")));
        var empty = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((JsonValueKind.Null, JsonValueKind.Null, JsonValueKind.Null), (empty.GetProperty("description").ValueKind, empty.GetProperty("insured_value").ValueKind, empty.GetProperty("specifications").ValueKind));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrong.StatusCode);
        (await wrong.ReadJsonAsync()).AssertErrors("name", "condition", "replacement_cost", "asset_class_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, lockedPatch.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPatch.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static List<Guid> PendingIds(JsonElement body) => [.. body.GetProperty("data").EnumerateArray().Select(row => Guid.Parse(row.Id()))];

    private static string Text(JsonElement row, string property) => row.GetProperty(property).GetString()!;

    private static (ManagedAsset Asset, AssetCategory Category) Asset(string number, string name, Guid tenant)
    {
        var category = new AssetCategory { Code = "CAT-" + number, Name = "Category " + number };
        category.AssignTenant(tenant);
        var asset = new ManagedAsset { AssetNumber = number, Name = name, CategoryId = category.Id, BarcodeTag = "TAG-" + number };
        asset.AssignTenant(tenant);
        return (asset, category);
    }
}
