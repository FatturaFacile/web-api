// <copyright file="ProcurementSuppliersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementSuppliersTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheSupplierWithItsContactIdentifier()
    {
        var world = await factory.SeedProcurementWorldAsync("PrCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(SuppliersRoot, new { supplier_code = "SUP-1", company_name = "Acme SA", currency = "chf", credit_limit = 100.5, is_approved_vendor = true });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.Equal(("SUP-1", "CHF", "active", true), (data.GetProperty("supplier_code").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("status").GetString(), data.GetProperty("is_approved_vendor").GetBoolean()));
    }

    [Fact]
    public async Task Create_RejectsDuplicatesAndInvalidPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("PrInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.CreateSupplierAsync("DUP");

        using var duplicate = await http.PostAsJsonAsync(SuppliersRoot, new { supplier_code = "DUP", company_name = "Other" });
        using var invalid = await http.PostAsJsonAsync(SuppliersRoot, new { rating = "Z", credit_limit = -1, status = "gone" });
        using var wrongType = await http.PostAsJsonAsync(SuppliersRoot, new { supplier_code = 5, company_name = "X" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheSupplierOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("PrIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "pr-" + Guid.NewGuid().ToString("N");
        var body = new { supplier_code = "IDEM-1", company_name = "Idem" };

        using var first = await http.PostIdempotentAsync(SuppliersRoot, body, key);
        using var replay = await http.PostIdempotentAsync(SuppliersRoot, body, key);
        var list = await http.ReadDataAsync(SuppliersRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsTheSupplierAndItsCategory()
    {
        var world = await factory.SeedProcurementWorldAsync("PrShow");
        var category = await factory.AddSupplierCategoryAsync(world.Tenant);
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SHOW-1", configure: s => s.SetCategory(category));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var data = await http.ReadDataAsync($"{SuppliersRoot}/{supplier}");
        using var missing = await http.GetAtAsync($"{SuppliersRoot}/{Guid.NewGuid()}");

        Assert.Equal(category.ToString(), data.GetProperty("category").GetProperty("id").GetString());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task List_FiltersSearchesSortsAndPages()
    {
        var world = await factory.SeedProcurementWorldAsync("PrList");
        var category = await factory.AddSupplierCategoryAsync(world.Tenant);
        _ = await factory.AddSupplierAsync(world.Tenant, "A-1", "Alpha", s => s.SetCategory(category));
        _ = await factory.AddSupplierAsync(world.Tenant, "B-1", "Beta", s => s.SetApprovedVendor(approved: true));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(SuppliersRoot + "?sort=-supplier_code");
        var search = await http.ReadDataAsync(SuppliersRoot + "?search=alp");
        var avl = await http.ReadDataAsync(SuppliersRoot + "?avl_only=1");
        var byCategory = await http.ReadDataAsync($"{SuppliersRoot}?category_id={category}");
        var paged = await http.ReadDataAsync(SuppliersRoot + "?per_page=1&page=2");

        Assert.Equal("B-1", all[0].GetProperty("supplier_code").GetString());
        Assert.Equal(1, search.GetArrayLength());
        Assert.Equal(1, avl.GetArrayLength());
        Assert.Equal(1, byCategory.GetArrayLength());
        Assert.Equal(1, paged.GetArrayLength());
    }

    [Fact]
    public async Task Update_ChangesTheSupplierThroughPutAndPatch()
    {
        var world = await factory.SeedProcurementWorldAsync("PrUpdate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateSupplierAsync("UPD-1");

        using var put = await http.PutAsJsonAsync($"{SuppliersRoot}/{id}", new { company_name = "Renamed", rating = "A" });
        using var patch = await http.PatchAsJsonAsync($"{SuppliersRoot}/{id}", new { status = "suspended", suspension_reason = "Audit" });
        using var invalid = await http.PutAsJsonAsync($"{SuppliersRoot}/{id}", new { rating = "Z" });
        using var missing = await http.PutAsJsonAsync($"{SuppliersRoot}/{Guid.NewGuid()}", new { company_name = "X" });

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("Renamed", (await put.ReadJsonAsync()).GetProperty("data").GetProperty("company_name").GetString());
        Assert.Equal("suspended", (await patch.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Update_AndDelete_AreForbiddenForALockedSupplier()
    {
        var world = await factory.SeedProcurementWorldAsync("PrLocked");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "LOCK-1", configure: s => s.SetLocked(locked: true));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var update = await http.PutAsJsonAsync($"{SuppliersRoot}/{supplier}", new { company_name = "X" });
        using var delete = await http.DeleteAsync($"{SuppliersRoot}/{supplier}");

        Assert.Equal(HttpStatusCode.Forbidden, update.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, delete.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheSupplierAndReturnsTheEnvelope()
    {
        var world = await factory.SeedProcurementWorldAsync("PrDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateSupplierAsync("DEL-1");

        using var delete = await http.DeleteAsync($"{SuppliersRoot}/{id}");
        using var show = await http.GetAtAsync($"{SuppliersRoot}/{id}");
        using var again = await http.DeleteAsync($"{SuppliersRoot}/{id}");

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedProcurementWorldAsync("PrAccess");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "ACC-1");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousList = await anonymous.GetAtAsync(SuppliersRoot);
        using var deniedList = await denied.GetAtAsync(SuppliersRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(SuppliersRoot, new { supplier_code = "X", company_name = "X" });
        using var readerList = await reader.GetAtAsync(SuppliersRoot);
        using var readerShow = await reader.GetAtAsync($"{SuppliersRoot}/{supplier}");
        using var readerCreate = await reader.PostAsJsonAsync(SuppliersRoot, new { supplier_code = "X", company_name = "X" });
        using var readerDelete = await reader.DeleteAsync($"{SuppliersRoot}/{supplier}");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(SuppliersRoot, new { });
        using var update = await client.PutAsJsonAsync($"{SuppliersRoot}/{id}", new { });
        using var delete = await client.DeleteAsync($"{SuppliersRoot}/{id}");
        using var settings = await client.PutAsJsonAsync(Root + "/settings", new { });

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)update.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
        Assert.Equal(419, (int)settings.StatusCode);
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("PrTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("PrForeign");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        _ = await factory.AddSupplierAsync(world.Tenant, "OWN-1");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{SuppliersRoot}/{foreignSupplier}");
        using var update = await http.PutAsJsonAsync($"{SuppliersRoot}/{foreignSupplier}", new { company_name = "X" });
        using var delete = await http.DeleteAsync($"{SuppliersRoot}/{foreignSupplier}");
        var own = await http.ReadDataAsync(SuppliersRoot);

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal(1, own.GetArrayLength());
        Assert.True(await factory.SupplierExistsAsync(foreignWorld.Tenant, foreignSupplier));
    }
}
