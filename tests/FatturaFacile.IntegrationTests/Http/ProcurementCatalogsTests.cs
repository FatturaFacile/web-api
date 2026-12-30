// <copyright file="ProcurementCatalogsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementCatalogsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheEntryWithItsDefaults()
    {
        var world = await factory.SeedProcurementWorldAsync("CatCreate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = supplier, supplier_part_number = " PN-1 ", name = "Bolt" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(("PN-1", "Bolt", "PCE", 7, "1.0000", true), (data.GetProperty("supplier_part_number").GetString(), data.GetProperty("name").GetString(), data.GetProperty("uom").GetString(), data.GetProperty("lead_time_days").GetInt32(), data.GetProperty("minimum_order_quantity").GetString(), data.GetProperty("is_active").GetBoolean()));
    }

    [Fact]
    public async Task Create_StoresTheOptionalFields()
    {
        var world = await factory.SeedProcurementWorldAsync("CatFields");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = supplier, supplier_part_number = "PN-2", name = "Nut", internal_sku = "SKU-9", description = "M8", uom = "BOX", lead_time_days = 14, minimum_order_quantity = 12.5, is_active = false });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("SKU-9", "M8", "BOX", 14, "12.5000", false), (data.GetProperty("internal_sku").GetString(), data.GetProperty("description").GetString(), data.GetProperty("uom").GetString(), data.GetProperty("lead_time_days").GetInt32(), data.GetProperty("minimum_order_quantity").GetString(), data.GetProperty("is_active").GetBoolean()));
    }

    [Fact]
    public async Task Create_RejectsInvalidDuplicateAndMistypedPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("CatInvalid");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        _ = await factory.AddCatalogAsync(world.Tenant, supplier, "DUP");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(CatalogsRoot, new { });
        using var unknownSupplier = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = Guid.NewGuid(), supplier_part_number = "X", name = "X" });
        using var duplicate = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = supplier, supplier_part_number = "DUP", name = "X" });
        using var range = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = supplier, supplier_part_number = "R", name = "X", lead_time_days = 99999, minimum_order_quantity = 0 });
        using var wrongType = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = supplier, supplier_part_number = 5, name = "X", is_active = "yes" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownSupplier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, range.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("supplier_part_number", out _));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheEntryOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("CatIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "cat-" + Guid.NewGuid().ToString("N");
        var body = new { supplier_id = supplier, supplier_part_number = "IDEM", name = "Idem" };

        using var first = await http.PostIdempotentAsync(CatalogsRoot, body, key);
        using var replay = await http.PostIdempotentAsync(CatalogsRoot, body, key);
        var list = await http.ReadDataAsync(CatalogsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsTheEntryOr404()
    {
        var world = await factory.SeedProcurementWorldAsync("CatShow");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier, "SHOW", "Shown");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{CatalogsRoot}/{catalog}");
        using var missing = await http.GetAtAsync($"{CatalogsRoot}/{Guid.NewGuid()}");

        Assert.Equal(("SHOW", "Shown", supplier.ToString()), (data.GetProperty("supplier_part_number").GetString(), data.GetProperty("name").GetString(), data.GetProperty("supplier_id").GetString()));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task List_FiltersSortsAndPages()
    {
        var world = await factory.SeedProcurementWorldAsync("CatList");
        var one = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var two = await factory.AddSupplierAsync(world.Tenant, "SUP-2");
        _ = await factory.AddCatalogAsync(world.Tenant, one, "A-1", "Alpha", c => c.SetInternalSku("SKU-A"));
        _ = await factory.AddCatalogAsync(world.Tenant, one, "B-1", "Beta");
        _ = await factory.AddCatalogAsync(world.Tenant, two, "C-1", "Gamma");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(CatalogsRoot);
        var bySupplier = await http.ReadDataAsync($"{CatalogsRoot}?supplier_id={two}");
        var bySku = await http.ReadDataAsync($"{CatalogsRoot}?internal_sku=SKU-A");
        var sorted = await http.ReadDataAsync(CatalogsRoot + "?sort_by=supplier_part_number&sort_dir=desc");
        var paged = await http.ReadDataAsync(CatalogsRoot + "?per_page=1&page=2");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal("Gamma", Assert.Single(bySupplier.EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal("Alpha", Assert.Single(bySku.EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal("C-1", sorted[0].GetProperty("supplier_part_number").GetString());
        Assert.Equal(1, paged.GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesTheEntryAndRejectsBadInput()
    {
        var world = await factory.SeedProcurementWorldAsync("CatUpdate");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier, "UPD", "Before");
        _ = await factory.AddCatalogAsync(world.Tenant, supplier, "TAKEN", "Other");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var update = await http.PutAsJsonAsync($"{CatalogsRoot}/{catalog}", new { name = "After", lead_time_days = 3 });
        using var same = await http.PutAsJsonAsync($"{CatalogsRoot}/{catalog}", new { supplier_part_number = "UPD" });
        using var taken = await http.PutAsJsonAsync($"{CatalogsRoot}/{catalog}", new { supplier_part_number = "TAKEN" });
        using var nullName = await http.PutAsJsonAsync($"{CatalogsRoot}/{catalog}", new { name = (string?)null });
        using var missing = await http.PutAsJsonAsync($"{CatalogsRoot}/{Guid.NewGuid()}", new { name = "X" });

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        var updated = (await update.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("After", 3), (updated.GetProperty("name").GetString(), updated.GetProperty("lead_time_days").GetInt32()));
        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullName.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Price_ResolvesTheBestTierForTheQuantityAndTheDate()
    {
        var world = await factory.SeedProcurementWorldAsync("CatPrice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 10m, -30);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 8m, -30, minQuantity: 100m);
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 7m, 60, minQuantity: 1m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var small = await http.ReadDataAsync($"{CatalogsRoot}/{catalog}/price");
        var bulk = await http.ReadDataAsync($"{CatalogsRoot}/{catalog}/price?quantity=150");
        var future = await http.ReadDataAsync($"{CatalogsRoot}/{catalog}/price?date={DateText(90)}");

        Assert.Equal("10.0000", small.GetProperty("unit_price").GetString());
        Assert.Equal("8.0000", bulk.GetProperty("unit_price").GetString());
        Assert.Equal("7.0000", future.GetProperty("unit_price").GetString());
    }

    [Fact]
    public async Task Price_WithoutAMatchingTierReturnsNoPrice()
    {
        var world = await factory.SeedProcurementWorldAsync("CatNoPrice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync($"{CatalogsRoot}/{catalog}/price");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(!body.TryGetProperty("data", out var data) || data.ValueKind == JsonValueKind.Null);
    }

    [Fact]
    public async Task Price_RejectsBadQueryAndUnknownEntries()
    {
        var world = await factory.SeedProcurementWorldAsync("CatPriceBad");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var quantity = await http.GetAtAsync($"{CatalogsRoot}/{catalog}/price?quantity=abc");
        using var zero = await http.GetAtAsync($"{CatalogsRoot}/{catalog}/price?quantity=0");
        using var date = await http.GetAtAsync($"{CatalogsRoot}/{catalog}/price?date=01-02-2026");
        using var missing = await http.GetAtAsync($"{CatalogsRoot}/{Guid.NewGuid()}/price");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, quantity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, date.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task AddPrice_StoresTheTierAndRefusesAnOverlap()
    {
        var world = await factory.SeedProcurementWorldAsync("CatAddPrice");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{CatalogsRoot}/{catalog}/prices";

        using var created = await http.PostAsJsonAsync(path, new { unit_price = 12.5, valid_from = DateText(-10), valid_to = DateText(10), currency = "chf" });
        using var overlap = await http.PostAsJsonAsync(path, new { unit_price = 11, valid_from = DateText(0), currency = "CHF" });
        using var otherTier = await http.PostAsJsonAsync(path, new { unit_price = 9, valid_from = DateText(0), min_quantity = 50 });
        using var invalid = await http.PostAsJsonAsync(path, new { unit_price = -1, valid_from = "nope" });
        using var wrongOrder = await http.PostAsJsonAsync(path, new { unit_price = 1, valid_from = DateText(5), valid_to = DateText(1) });
        using var missing = await http.PostAsJsonAsync($"{CatalogsRoot}/{Guid.NewGuid()}/prices", new { unit_price = 1, valid_from = DateText(0) });

        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("CHF", "12.5000", "1.0000"), (data.GetProperty("currency").GetString(), data.GetProperty("unit_price").GetString(), data.GetProperty("min_quantity").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.Created, otherTier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongOrder.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task AddPrice_WithAnIdempotencyKey_StoresTheTierOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("CatPriceIdem");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "price-" + Guid.NewGuid().ToString("N");
        var body = new { unit_price = 3, valid_from = DateText(0) };

        using var first = await http.PostIdempotentAsync($"{CatalogsRoot}/{catalog}/prices", body, key);
        using var replay = await http.PostIdempotentAsync($"{CatalogsRoot}/{catalog}/prices", body, key);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedProcurementWorldAsync("CatAccess");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { supplier_id = supplier, supplier_part_number = "X", name = "X" };

        using var anonymousList = await anonymous.GetAtAsync(CatalogsRoot);
        using var deniedList = await denied.GetAtAsync(CatalogsRoot);
        using var deniedPrice = await denied.GetAtAsync($"{CatalogsRoot}/{catalog}/price");
        using var deniedCreate = await denied.PostAsJsonAsync(CatalogsRoot, body);
        using var readerList = await reader.GetAtAsync(CatalogsRoot);
        using var readerShow = await reader.GetAtAsync($"{CatalogsRoot}/{catalog}");
        using var readerCreate = await reader.PostAsJsonAsync(CatalogsRoot, body);
        using var readerUpdate = await reader.PutAsJsonAsync($"{CatalogsRoot}/{catalog}", new { name = "X" });
        using var readerPrice = await reader.PostAsJsonAsync($"{CatalogsRoot}/{catalog}/prices", new { unit_price = 1, valid_from = DateText(0) });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPrice.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPrice.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(CatalogsRoot, new { });
        using var update = await client.PutAsJsonAsync($"{CatalogsRoot}/{id}", new { });
        using var price = await client.PostAsJsonAsync($"{CatalogsRoot}/{id}/prices", new { });

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)price.StatusCode);
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("CatTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("CatForeign");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignCatalog = await factory.AddCatalogAsync(foreignWorld.Tenant, foreignSupplier, "FOR");
        var ownSupplier = await factory.AddSupplierAsync(world.Tenant, "OWN-1");
        _ = await factory.AddCatalogAsync(world.Tenant, ownSupplier, "OWN");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{CatalogsRoot}/{foreignCatalog}");
        using var update = await http.PutAsJsonAsync($"{CatalogsRoot}/{foreignCatalog}", new { name = "X" });
        using var price = await http.GetAtAsync($"{CatalogsRoot}/{foreignCatalog}/price");
        using var addPrice = await http.PostAsJsonAsync($"{CatalogsRoot}/{foreignCatalog}/prices", new { unit_price = 1, valid_from = DateText(0) });
        using var foreignSupplierCreate = await http.PostAsJsonAsync(CatalogsRoot, new { supplier_id = foreignSupplier, supplier_part_number = "X", name = "X" });
        var own = await http.ReadDataAsync(CatalogsRoot);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, price.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, addPrice.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignSupplierCreate.StatusCode);
        Assert.Equal(1, own.GetArrayLength());
    }
}
