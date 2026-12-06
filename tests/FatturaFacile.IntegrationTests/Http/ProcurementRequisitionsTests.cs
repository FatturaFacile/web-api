// <copyright file="ProcurementRequisitionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementRequisitionsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementRequisitionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_Returns201WithTheDraftAndItsLines()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqStore");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(V1, Draft("Laptops", 50m, 2m));
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = body.GetProperty("data");
        Assert.Equal(("draft", 100m, "Laptops"), (data.GetProperty("status").GetString(), data.GetProperty("total_estimated_amount").AsDecimal(), data.GetProperty("title").GetString()));
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.StartsWith("PR-", data.GetProperty("requisition_number").GetString(), StringComparison.Ordinal);
        Assert.NotNull(response.Headers.Location);
    }

    [Fact]
    public async Task Store_WithAnIdempotencyKey_ReplaysTheFirstCreation()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(V1, Draft("Once"), key);
        using var second = await http.PostIdempotentAsync(V1, Draft("Once"), key);
        var list = await http.ReadDataAsync(V1);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await second.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task Store_RejectsInvalidPayloadsWithFieldErrors()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(V1, new { });
        using var noLines = await http.PostAsJsonAsync(V1, new { title = "x", lines = Array.Empty<object>() });
        using var badUrgency = await http.PostAsJsonAsync(V1, new { urgency = "emergency", lines = new[] { new { description = "d", quantity = 1, estimated_unit_price = 1 } } });
        using var badCurrency = await http.PostAsJsonAsync(V1, new { currency = "USD", lines = new[] { new { description = "d", quantity = 1, estimated_unit_price = 1 } } });
        using var badLine = await http.PostAsJsonAsync(V1, new { lines = new[] { new { item_type = "magic", quantity = 0, estimated_unit_price = -1 } } });
        using var notAnArray = await http.PostAsJsonAsync(V1, new { lines = "none" });
        using var badTypes = await http.PostAsJsonAsync(V1, new { title = 5, lines = new[] { new { description = "d", quantity = "many" } } });

        Assert.All([empty, noLines, badUrgency, badCurrency, badLine, notAnArray, badTypes], response => Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode));
        Assert.Equal(["lines"], await empty.ErrorKeysAsync());
        Assert.Equal(["lines"], await noLines.ErrorKeysAsync());
        Assert.Equal(["urgency"], await badUrgency.ErrorKeysAsync());
        Assert.Equal(["currency"], await badCurrency.ErrorKeysAsync());
        Assert.Contains("lines.0.quantity", await badLine.ErrorKeysAsync());
        Assert.Contains("lines.0.item_type", await badLine.ErrorKeysAsync());
        Assert.Contains("lines", await notAnArray.ErrorKeysAsync());
        Assert.Contains("lines.0.quantity", await badTypes.ErrorKeysAsync());
    }

    [Fact]
    public async Task Show_ReturnsTheRequisitionWithItsApprovalSteps()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRequisitionAsync(Draft("Visible"));

        using var response = await http.GetAtAsync($"{V1}/{id}");
        using var unknown = await http.GetAtAsync($"{V1}/{Guid.CreateVersion7()}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(id.ToString(), data.Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesADraftWithPutAndPatch()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqUpdate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await http.CreateRequisitionAsync(Draft("Before", 10m, 1m));

        using var put = await http.PutAsJsonAsync($"{V1}/{id}", new { title = "After put" });
        using var patch = await http.PatchAsJsonAsync($"{V1}/{id}", new { notes = "Patched", lines = new[] { new { description = "New line", quantity = 3, unit_of_measure = "PCS", estimated_unit_price = 10 } } });
        var patched = (await patch.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("After put", (await put.ReadJsonAsync()).GetProperty("data").GetProperty("title").GetString());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("Patched", 30m, 1), (patched.GetProperty("notes").GetString(), patched.GetProperty("total_estimated_amount").AsDecimal(), patched.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task Update_FailsWith404And422AndRefusesNonEditableAndForeignRequisitions()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqUpdateFail");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var draft = await factory.AddRequisitionAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddRoleUserAsync(world.Tenant, TenantRoles.Member);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var unknown = await owner.PutAsJsonAsync($"{V1}/{Guid.CreateVersion7()}", new { title = "x" });
        using var invalid = await owner.PutAsJsonAsync($"{V1}/{draft}", new { urgency = "nonsense" });
        using var notEditable = await owner.PutAsJsonAsync($"{V1}/{approved}", new { title = "x" });
        using var strangerDraft = await member.PutAsJsonAsync($"{V1}/{draft}", new { title = "x" });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(["urgency"], await invalid.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notEditable.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, strangerDraft.StatusCode);
        Assert.Equal("approved", (await factory.RequisitionStateAsync(approved)).Status);
    }

    [Fact]
    public async Task Destroy_DeletesADraftOnly()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqDestroy");
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = await http.CreateRequisitionAsync(Draft("Doomed"));

        using var refused = await http.DeleteAtAsync($"{V1}/{approved}");
        using var deleted = await http.DeleteAtAsync($"{V1}/{draft}");
        using var gone = await http.GetAtAsync($"{V1}/{draft}");
        using var unknown = await http.DeleteAtAsync($"{V1}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.False((await factory.RequisitionStateAsync(draft)).Exists);
        Assert.True((await factory.RequisitionStateAsync(approved)).Exists);
    }

    [Fact]
    public async Task Index_FiltersByStatusUrgencyCostCenterProjectAndRequester()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqFilters");
        var (costCenter, project, requester) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var plain = await factory.AddRequisitionAsync(world.Tenant);
        var approved = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved);
        var urgent = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Urgency = "critical" });
        var allocated = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { CostCenter = costCenter, Project = project });
        var mine = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Requester = requester });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var all = await http.ReadDataAsync(V1);
        var byStatus = await http.ReadDataAsync($"{V1}?status=approved");
        var byUrgency = await http.ReadDataAsync($"{V1}?urgency=critical");
        var byCostCenter = await http.ReadDataAsync($"{V1}?cost_center_id={costCenter}");
        var byProject = await http.ReadDataAsync($"{V1}?project_id={project}");
        var byRequester = await http.ReadDataAsync($"{V1}?requester_id={requester}");
        var gridFilter = await http.ReadDataAsync($"{V1}?filter[status][]=approved");

        Assert.Equal(5, all.GetArrayLength());
        Assert.Equal([approved.ToString()], byStatus.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([urgent.ToString()], byUrgency.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([allocated.ToString()], byCostCenter.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([allocated.ToString()], byProject.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([mine.ToString()], byRequester.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([approved.ToString()], gridFilter.EnumerateArray().Select(r => r.Id()));
        Assert.Contains(plain.ToString(), all.EnumerateArray().Select(r => r.Id()));
    }

    [Fact]
    public async Task Index_FiltersByCreationDatesAndSearch()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqDates");
        var zebra = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Description = "Zebra stripes" });
        _ = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Description = "Plain chairs" });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var today = DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var yesterday = DateTime.UtcNow.AddDays(-1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
        var tomorrow = DateTime.UtcNow.AddDays(1).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        var inRange = await http.ReadDataAsync($"{V1}?date_from={yesterday}&date_to={tomorrow}");
        var future = await http.ReadDataAsync($"{V1}?date_from={tomorrow}");
        var past = await http.ReadDataAsync($"{V1}?date_to={yesterday}");
        var todayOnly = await http.ReadDataAsync($"{V1}?date_from={today}&date_to={today}");
        var search = await http.ReadDataAsync($"{V1}?search=zebra");
        var byNumber = await http.ReadDataAsync($"{V1}?search=PR-SEED");
        var noMatch = await http.ReadDataAsync($"{V1}?search=nothing-like-this");

        Assert.Equal(2, inRange.GetArrayLength());
        Assert.Equal(0, future.GetArrayLength());
        Assert.Equal(0, past.GetArrayLength());
        Assert.Equal(2, todayOnly.GetArrayLength());
        Assert.Equal([zebra.ToString()], search.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(2, byNumber.GetArrayLength());
        Assert.Equal(0, noMatch.GetArrayLength());
    }

    [Fact]
    public async Task Index_SupportsPagingSortingAndColumnValues()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqGrid");
        _ = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Price = 1m });
        _ = await factory.AddRequisitionAsync(world.Tenant, seed: new RequisitionSeed { Price = 2m });
        _ = await factory.AddRequisitionAsync(world.Tenant, RequisitionStatuses.Approved, new RequisitionSeed { Price = 3m });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var page = await http.GetAtAsync($"{V1}?sort=-total_estimated_amount&per_page=2&page=2");
        var body = await page.ReadJsonAsync();
        var ascending = await http.ReadDataAsync($"{V1}?sort=total_estimated_amount");
        using var values = await http.GetAtAsync($"{V1}?grid_values=status");
        var valuesBody = await values.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);
        var meta = body.GetProperty("meta");
        Assert.Equal((2, 2, 3), (meta.GetProperty("current_page").GetInt32(), meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32()));
        Assert.Equal([10m], body.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("total_estimated_amount").AsDecimal()));
        Assert.Equal([10m, 20m, 30m], ascending.EnumerateArray().Select(r => r.GetProperty("total_estimated_amount").AsDecimal()));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal("status", valuesBody.GetProperty("meta").GetProperty("column").GetString());
        Assert.Equal(2, valuesBody.GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task RequisitionsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("ReqTenancyOther");
        var foreign = await factory.AddRequisitionAsync(foreignWorld.Tenant);
        var own = await factory.AddRequisitionAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{V1}/{foreign}");
        using var put = await http.PutAsJsonAsync($"{V1}/{foreign}", new { title = "X" });
        using var patch = await http.PatchAsJsonAsync($"{V1}/{foreign}", new { title = "X" });
        using var delete = await http.DeleteAtAsync($"{V1}/{foreign}");
        using var submit = await http.PostAsJsonAsync($"{V1}/{foreign}/submit", new { });
        using var approve = await http.PostAsJsonAsync($"{V1}/{foreign}/approve", new { });
        using var reject = await http.PostAsJsonAsync($"{V1}/{foreign}/reject", new { comment = "No way" });
        var list = await http.ReadDataAsync(V1);
        var pending = await http.ReadDataAsync($"{V1}/pending-approvals");

        Assert.All([show, put, patch, delete, submit, approve, reject], response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal([own.ToString()], list.EnumerateArray().Select(r => r.Id()));
        Assert.Equal(0, pending.GetArrayLength());
        Assert.Equal(("draft", true), ((await factory.RequisitionStateAsync(foreign)).Status, (await factory.RequisitionStateAsync(foreign)).Exists));
    }

    [Fact]
    public async Task ForeignSupplierCatalogsAndSuppliers_CannotBeUsedOnALine()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqForeignRefs");
        var foreignWorld = await factory.SeedProcurementWorldAsync("ReqForeignRefsOther");
        var foreignSupplier = await factory.AddSupplierAsync(foreignWorld.Tenant, "FOR-1");
        var foreignCatalog = await factory.AddCatalogAsync(foreignWorld.Tenant, foreignSupplier);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var catalog = await http.PostAsJsonAsync(V1, new { lines = new[] { new { description = "d", quantity = 1, estimated_unit_price = 1, supplier_catalog_id = foreignCatalog } } });
        using var supplier = await http.PostAsJsonAsync(V1, new { lines = new[] { new { description = "d", quantity = 1, estimated_unit_price = 1, suggested_supplier_id = foreignSupplier } } });
        using var unknownItem = await http.PostAsJsonAsync(V1, new { lines = new[] { new { catalog_item_id = foreignCatalog, quantity = 1 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, catalog.StatusCode);
        Assert.Equal(["lines.0.supplier_catalog_id"], await catalog.ErrorKeysAsync());
        Assert.Equal(["lines.0.suggested_supplier_id"], await supplier.ErrorKeysAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownItem.StatusCode);
        Assert.Equal(["lines.0.catalog_item_id"], await unknownItem.ErrorKeysAsync());
    }

    [Fact]
    public async Task CatalogItemLines_TakeTheSupplierDescriptionUnitAndPriceFromTheCatalogue()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqCatalog");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "SUP-1");
        var catalog = await factory.AddCatalogAsync(world.Tenant, supplier, "PN-9", "Gizmo");
        _ = await factory.AddPriceAsync(world.Tenant, catalog, 12.5m, validFromOffset: -10);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(V1, new { lines = new[] { new { catalog_item_id = catalog, quantity = 2 } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var line = data.GetProperty("lines")[0];

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("Gizmo", "catalog_item", catalog.ToString(), supplier.ToString()), (line.GetProperty("description").GetString(), line.GetProperty("item_type").GetString(), line.GetProperty("supplier_catalog_id").GetString(), line.GetProperty("suggested_supplier_id").GetString()));
        Assert.Equal((12.5m, 25m, 25m), (line.GetProperty("estimated_unit_price").AsDecimal(), line.GetProperty("estimated_line_total").AsDecimal(), data.GetProperty("total_estimated_amount").AsDecimal()));
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("ReqReader");
        var id = await factory.AddRequisitionAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var list = await reader.GetAtAsync(V1);
        using var show = await reader.GetAtAsync($"{V1}/{id}");
        using var pending = await reader.GetAtAsync($"{V1}/pending-approvals");
        using var preview = await reader.PostAsJsonAsync($"{V1}/budget-preview", new { cost_center_id = Guid.NewGuid(), lines = new[] { new { quantity = 1, estimated_unit_price = 1 } } });
        using var create = await reader.PostAsJsonAsync(V1, Draft());
        using var put = await reader.PutAsJsonAsync($"{V1}/{id}", new { title = "x" });
        using var patch = await reader.PatchAsJsonAsync($"{V1}/{id}", new { title = "x" });
        using var delete = await reader.DeleteAtAsync($"{V1}/{id}");

        Assert.All([list, show, pending, preview], response => Assert.Equal(HttpStatusCode.OK, response.StatusCode));
        Assert.All([create, put, patch, delete], response => Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode));
        Assert.True((await factory.RequisitionStateAsync(id)).Exists);
    }
}
