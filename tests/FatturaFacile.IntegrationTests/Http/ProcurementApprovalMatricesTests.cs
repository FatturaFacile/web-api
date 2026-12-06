// <copyright file="ProcurementApprovalMatricesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementApprovalMatricesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheMatrixWithItsTiers()
    {
        var world = await factory.SeedProcurementWorldAsync("MatCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var costCenter = Guid.NewGuid();

        using var response = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_requisition", name = "Requisitions", cost_center_id = costCenter, tiers = new object[] { new { tier_level = 2, approver_type = "role", approver_value = "owner" }, new { tier_level = 1, approver_type = "role", approver_value = "admin", threshold_max = 1000.5, currency = "chf" } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("Requisitions", "purchase_requisition", true, costCenter.ToString()), (data.GetProperty("name").GetString(), data.GetProperty("target").GetString(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("cost_center_id").GetString()));
        var tiers = data.GetProperty("tiers");
        Assert.Equal([1, 2], tiers.EnumerateArray().Select(t => t.GetProperty("tier_level").GetInt32()));
        Assert.Equal(("1000.5000", "CHF"), (tiers[0].GetProperty("threshold_max").GetString(), tiers[0].GetProperty("currency").GetString()));
    }

    [Fact]
    public async Task Create_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("MatInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(MatricesRoot, new { });
        using var invoiceTarget = await http.PostAsJsonAsync(MatricesRoot, Body("passive_invoice"));
        using var noTiers = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_order", name = "X", tiers = Array.Empty<object>() });
        using var badTier = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_order", name = "X", tiers = new[] { new { tier_level = 99, approver_type = "group", approver_value = string.Empty, threshold_min = -1, currency = "EU" } } });
        using var stranger = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_order", name = "X", tiers = new[] { new { tier_level = 1, approver_type = "user", approver_value = Guid.NewGuid().ToString() } } });
        using var wrongType = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_order", name = "X", tiers = new[] { new { tier_level = "one", approver_type = "role", approver_value = "admin" } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoiceTarget.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noTiers.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        var errors = (await badTier.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("tiers.0.tier_level", out _));
        Assert.True(errors.TryGetProperty("tiers.0.approver_type", out _));
        Assert.True(errors.TryGetProperty("tiers.0.currency", out _));
        Assert.True((await wrongType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("tiers.0.tier_level", out _));
    }

    [Fact]
    public async Task Create_AcceptsAUserApproverWhoBelongsToTheCompany()
    {
        var world = await factory.SeedProcurementWorldAsync("MatMember");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var memberId = await factory.InGlobalScopeAsync(async ctx => (await ctx.Users.FirstAsync(u => u.Email == world.ReaderEmail)).Id);

        using var response = await http.PostAsJsonAsync(MatricesRoot, new { target = "purchase_order", name = "By user", tiers = new[] { new { tier_level = 1, approver_type = "user", approver_value = memberId.ToString() } } });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheMatrixOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("MatIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "mat-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(MatricesRoot, Body(), key);
        using var replay = await http.PostIdempotentAsync(MatricesRoot, Body(), key);
        var list = await http.ReadDataAsync(MatricesRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task List_ShowsTheActiveProcurementMatricesByName()
    {
        var world = await factory.SeedProcurementWorldAsync("MatList");
        _ = await factory.AddMatrixAsync(world.Tenant, "Zeta");
        _ = await factory.AddMatrixAsync(world.Tenant, "Alpha", ApprovalMatrixTargets.PurchaseRequisition);
        _ = await factory.AddMatrixAsync(world.Tenant, "Off", active: false);
        _ = await factory.AddMatrixAsync(world.Tenant, "Invoices", ApprovalMatrixTargets.PassiveInvoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var list = await http.ReadDataAsync(MatricesRoot);

        Assert.Equal(["Alpha", "Zeta"], list.EnumerateArray().Select(m => m.GetProperty("name").GetString()));
        Assert.Equal("100.0000", list[0].GetProperty("tiers")[0].GetProperty("threshold_min").GetString());
    }

    [Fact]
    public async Task Delete_RemovesTheMatrixWith204()
    {
        var world = await factory.SeedProcurementWorldAsync("MatDelete");
        var matrix = await factory.AddMatrixAsync(world.Tenant, "Gone");
        var invoice = await factory.AddMatrixAsync(world.Tenant, "Invoices", ApprovalMatrixTargets.PassiveInvoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAsync($"{MatricesRoot}/{matrix}");
        using var again = await http.DeleteAsync($"{MatricesRoot}/{matrix}");
        using var wrongKind = await http.DeleteAsync($"{MatricesRoot}/{invoice}");
        using var missing = await http.DeleteAsync($"{MatricesRoot}/{Guid.NewGuid()}");
        var list = await http.ReadDataAsync(MatricesRoot);
        var state = await factory.MatrixStateAsync(matrix);

        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal((false, true), state);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedProcurementWorldAsync("MatAccess");
        var matrix = await factory.AddMatrixAsync(world.Tenant, "Spend");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousList = await anonymous.GetAtAsync(MatricesRoot);
        using var deniedList = await denied.GetAtAsync(MatricesRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(MatricesRoot, Body());
        using var readerList = await reader.GetAtAsync(MatricesRoot);
        using var readerCreate = await reader.PostAsJsonAsync(MatricesRoot, Body());
        using var readerDelete = await reader.DeleteAsync($"{MatricesRoot}/{matrix}");

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCreate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerCreate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var create = await client.PostAsJsonAsync(MatricesRoot, new { });
        using var delete = await client.DeleteAsync($"{MatricesRoot}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("MatTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("MatForeign");
        var foreign = await factory.AddMatrixAsync(foreignWorld.Tenant, "Foreign");
        _ = await factory.AddMatrixAsync(world.Tenant, "Own");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAsync($"{MatricesRoot}/{foreign}");
        var own = await http.ReadDataAsync(MatricesRoot);
        var state = await factory.MatrixStateAsync(foreign);

        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("Own", Assert.Single(own.EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal((true, false), state);
    }

    private static object Body(string target = "purchase_order", string name = "Big spend") => new
    {
        target,
        name,
        tiers = new[] { new { tier_level = 1, approver_type = "role", approver_value = "admin", threshold_min = 0, threshold_max = 1000.5, currency = "chf" } },
    };
}
