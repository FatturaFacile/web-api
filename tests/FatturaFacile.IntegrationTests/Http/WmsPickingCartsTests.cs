// <copyright file="WmsPickingCartsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class WmsPickingCartsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Carts = "/api/v1/wms/picking/carts";

    [Fact]
    public async Task Store_CreatesTheCartWithItsCompartments_AndCodeAndBarcodeAreUnique()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "North");

        using var plain = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "CART-1", slot_count = 3 });
        using var full = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "CART-2", barcode = "BC-2", slot_count = 1, status = "maintenance", notes = "Wheel" });
        using var sameCode = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "CART-1", slot_count = 1 });
        using var sameBarcode = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "CART-3", barcode = "BC-2", slot_count = 1 });

        Assert.Equal(HttpStatusCode.Created, plain.StatusCode);
        var created = await plain.ReportDataAsync();
        Assert.Equal(("CART-1", "CART-1", 3, "available", "NORTH"), (created.GetProperty("code").GetString(), created.GetProperty("barcode").GetString(), created.GetProperty("slot_count").GetInt32(), created.GetProperty("status").GetString(), created.GetProperty("warehouse").GetProperty("code").GetString()));
        var slots = created.GetProperty("slots");
        Assert.Equal(3, slots.GetArrayLength());
        Assert.Equal(("CART-1-02", "CART-1-02", 2), (slots[1].GetProperty("slot_code").GetString(), slots[1].GetProperty("barcode").GetString(), slots[1].GetProperty("slot_number").GetInt32()));
        var detailed = await full.ReportDataAsync();
        Assert.Equal(("BC-2", "maintenance", "Wheel", "BC-2-01"), (detailed.GetProperty("barcode").GetString(), detailed.GetProperty("status").GetString(), detailed.GetProperty("notes").GetString(), detailed.GetProperty("slots")[0].GetProperty("barcode").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameCode.StatusCode);
        (await sameCode.ReadJsonAsync()).AssertErrors("code");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameBarcode.StatusCode);
        (await sameBarcode.ReadJsonAsync()).AssertErrors("barcode");
    }

    [Fact]
    public async Task Store_RefusesMissingInvalidAndForeignValues()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcInvalid");
        var other = await factory.SeedInvoicingWorldAsync("WcInvalidOther");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var foreign = await factory.AddWarehouseAsync(other.Tenant, "Elsewhere");
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Own");

        using var empty = await client.PostAsJsonAsync(Carts, new { });
        using var invalid = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "bad code", barcode = new string('b', 81), slot_count = 61, status = "lost", notes = new string('n', 5001) });
        using var zero = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = new string('c', 41), slot_count = 0 });
        using var typed = await client.PostAsJsonAsync(Carts, new { warehouse_id = "nope", code = 5, slot_count = "many" });
        using var unknown = await client.PostAsJsonAsync(Carts, new { warehouse_id = Guid.NewGuid(), code = "X", slot_count = 1 });
        using var elsewhere = await client.PostAsJsonAsync(Carts, new { warehouse_id = foreign, code = "X", slot_count = 1 });

        (await empty.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "slot_count");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "barcode", "slot_count", "status", "notes");
        (await zero.ReadJsonAsync()).AssertErrors("code", "slot_count");
        (await typed.ReadJsonAsync()).AssertErrors("warehouse_id", "code", "slot_count");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("warehouse_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, elsewhere.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersSortsAndPagesTheCarts_AndRefusesBadFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var north = await factory.AddWarehouseAsync(world.Tenant, "North");
        var south = await factory.AddWarehouseAsync(world.Tenant, "South");
        _ = await CreateAsync(client, north, "AAA", 1);
        _ = await CreateAsync(client, north, "BBB", 1, "maintenance");
        _ = await CreateAsync(client, south, "CCC", 2);

        Assert.Equal(["AAA", "BBB", "CCC"], await CodesAsync(client, string.Empty));
        Assert.Equal(["AAA", "BBB"], await CodesAsync(client, "?warehouse_id=" + north));
        Assert.Equal(["BBB"], await CodesAsync(client, "?status=maintenance"));
        Assert.Equal(["CCC"], await CodesAsync(client, "?search=CC"));
        Assert.Equal(["CCC", "BBB", "AAA"], await CodesAsync(client, "?sort_by=code&sort_dir=desc"));
        using var paged = await client.GetAtAsync(Carts + "?per_page=1&page=3");
        using var values = await client.GetAtAsync(Carts + "?grid_values=status");
        using var invalid = await client.GetAtAsync(Carts + "?warehouse_id=x&status=lost&search=" + new string('s', 101));

        var page = await paged.ReadJsonAsync();
        Assert.Equal(("CCC", 3, 2), (page.GetProperty("data")[0].GetProperty("code").GetString(), page.GetProperty("meta").GetProperty("total").GetInt32(), page.GetProperty("data")[0].GetProperty("slots").GetArrayLength()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("warehouse_id", "status", "search");
    }

    [Fact]
    public async Task Update_ResizesAndRelabelsTheCompartments_AndKeepsTheRules()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "UPD-1", 2);
        _ = await CreateAsync(client, warehouse, "UPD-2", 1);

        using var bigger = await client.PutAsJsonAsync($"{Carts}/{id}", new { slot_count = 4 });
        using var smaller = await client.PutAsJsonAsync($"{Carts}/{id}", new { slot_count = 1 });
        using var renamed = await client.PutAsJsonAsync($"{Carts}/{id}", new { code = "UPD-9", barcode = "BC-9", notes = "Moved" });
        using var reset = await client.PutAsJsonAsync($"{Carts}/{id}", new { barcode = (string?)null, notes = (string?)null });
        using var untouched = await client.PutAsJsonAsync($"{Carts}/{id}", new { });
        using var maintenance = await client.PutAsJsonAsync($"{Carts}/{id}", new { status = "maintenance" });
        using var managed = await client.PutAsJsonAsync($"{Carts}/{id}", new { status = "in_use" });
        using var taken = await client.PutAsJsonAsync($"{Carts}/{id}", new { code = "UPD-2" });
        using var invalid = await client.PutAsJsonAsync($"{Carts}/{id}", new { code = "no way", slot_count = 0 });
        using var nulls = await client.PutAsJsonAsync($"{Carts}/{id}", new { code = (string?)null, slot_count = (int?)null });
        using var unknown = await client.PutAsJsonAsync($"{Carts}/{Guid.NewGuid()}", new { notes = "x" });

        Assert.Equal(4, (await bigger.ReportDataAsync()).GetProperty("slots").GetArrayLength());
        Assert.Equal(1, (await smaller.ReportDataAsync()).GetProperty("slots").GetArrayLength());
        var changed = await renamed.ReportDataAsync();
        Assert.Equal(("UPD-9", "BC-9", "UPD-9-01", "BC-9-01", "Moved"), (changed.GetProperty("code").GetString(), changed.GetProperty("barcode").GetString(), changed.GetProperty("slots")[0].GetProperty("slot_code").GetString(), changed.GetProperty("slots")[0].GetProperty("barcode").GetString(), changed.GetProperty("notes").GetString()));
        var cleared = await reset.ReportDataAsync();
        Assert.Equal(("UPD-9", "UPD-9-01", System.Text.Json.JsonValueKind.Null), (cleared.GetProperty("barcode").GetString(), cleared.GetProperty("slots")[0].GetProperty("barcode").GetString(), cleared.GetProperty("notes").ValueKind));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal("maintenance", (await maintenance.ReportDataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, managed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        (await taken.ReadJsonAsync()).AssertErrors("code");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "slot_count");
        (await nulls.ReadJsonAsync()).AssertErrors("code", "slot_count");
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ACartInUse_CannotBeRelabelledSentToMaintenanceOrRemoved()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcInUse");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "USE-1", 2, "in_use");

        using var resize = await client.PutAsJsonAsync($"{Carts}/{id}", new { slot_count = 3 });
        using var rename = await client.PutAsJsonAsync($"{Carts}/{id}", new { code = "USE-2" });
        using var maintenance = await client.PutAsJsonAsync($"{Carts}/{id}", new { status = "maintenance" });
        using var delete = await client.DeleteAtAsync($"{Carts}/{id}");
        using var notes = await client.PutAsJsonAsync($"{Carts}/{id}", new { notes = "still fine", status = "in_use" });
        using var release = await client.PutAsJsonAsync($"{Carts}/{id}", new { status = "available" });
        using var deleted = await client.DeleteAtAsync($"{Carts}/{id}");

        foreach (var refused in new[] { resize, rename, maintenance, delete })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        }

        Assert.Equal(HttpStatusCode.OK, notes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, release.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
    }

    [Fact]
    public async Task Show_AndDestroy_ReadAndRemoveACart()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcShow");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "SHW-1", 2);

        using var shown = await client.GetAtAsync($"{Carts}/{id}");
        using var deleted = await client.DeleteAtAsync($"{Carts}/{id}");
        using var again = await client.DeleteAtAsync($"{Carts}/{id}");
        using var gone = await client.GetAtAsync($"{Carts}/{id}");
        using var reused = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "SHW-1", slot_count = 1 });

        Assert.Equal(2, (await shown.ReportDataAsync()).GetProperty("slots").GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Carts_AreIsolatedBetweenCompanies_AndNeedAccessToTheWmsModule()
    {
        var world = await factory.SeedInvoicingWorldAsync("WcAccess");
        var other = await factory.SeedInvoicingWorldAsync("WcAccessOther");
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "WcDenied", TenantRoles.Member, "deny:wms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreign = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var warehouse = await factory.AddWarehouseAsync(world.Tenant, "Main");
        var id = await CreateAsync(client, warehouse, "ACC-1", 1);

        using var crossShow = await foreign.GetAtAsync($"{Carts}/{id}");
        using var crossUpdate = await foreign.PutAsJsonAsync($"{Carts}/{id}", new { notes = "Hijack" });
        using var crossDelete = await foreign.DeleteAtAsync($"{Carts}/{id}");
        using var crossList = await foreign.GetAtAsync(Carts);
        using var deniedList = await denied.GetAtAsync(Carts);
        using var readerList = await reader.GetAtAsync(Carts);
        using var readerStore = await reader.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code = "RDR", slot_count = 1 });
        using var readerUpdate = await reader.PutAsJsonAsync($"{Carts}/{id}", new { });
        using var readerDelete = await reader.DeleteAtAsync($"{Carts}/{id}");
        using var anonymousList = await anonymous.GetAtAsync(Carts);

        Assert.Equal(HttpStatusCode.NotFound, crossShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, crossDelete.StatusCode);
        Assert.Empty((await crossList.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, Guid warehouse, string code, int slots, string status = "available")
    {
        using var response = await client.PostAsJsonAsync(Carts, new { warehouse_id = warehouse, code, slot_count = slots, status });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return Guid.Parse((await response.ReportDataAsync()).GetProperty("id").GetString()!);
    }

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Carts + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(c => c.GetProperty("code").GetString()!)];
    }
}
