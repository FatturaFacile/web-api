// <copyright file="InvoiceApprovalMatricesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementAgreementsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceApprovalMatricesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_ReturnsTheMatrixWithoutATargetOrCurrency()
    {
        var world = await factory.SeedProcurementWorldAsync("InvCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var costCenter = Guid.NewGuid();

        using var response = await http.PostAsJsonAsync(InvoiceMatricesRoot, new { name = "Invoices", cost_center_id = costCenter, tiers = new[] { new { tier_level = 1, approver_type = "role", approver_value = "admin", threshold_max = 500, currency = "chf" } } });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("Invoices", costCenter.ToString()), (data.GetProperty("name").GetString(), data.GetProperty("cost_center_id").GetString()));
        Assert.False(data.TryGetProperty("target", out _));
        var tier = data.GetProperty("tiers")[0];
        Assert.Equal("500.0000", tier.GetProperty("threshold_max").GetString());
        Assert.False(tier.TryGetProperty("currency", out _));
    }

    [Fact]
    public async Task Create_RejectsInvalidPayloadsWith422()
    {
        var world = await factory.SeedProcurementWorldAsync("InvInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(InvoiceMatricesRoot, new { });
        using var badTier = await http.PostAsJsonAsync(InvoiceMatricesRoot, new { name = "X", tiers = new[] { new { tier_level = 0, approver_type = "group", approver_value = "x" } } });
        using var stranger = await http.PostAsJsonAsync(InvoiceMatricesRoot, new { name = "X", tiers = new[] { new { tier_level = 1, approver_type = "user", approver_value = Guid.NewGuid().ToString() } } });
        using var wrongType = await http.PostAsJsonAsync(InvoiceMatricesRoot, new { name = 5, tiers = "none" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTier.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheMatrixOnlyOnce()
    {
        var world = await factory.SeedProcurementWorldAsync("InvIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "inv-" + Guid.NewGuid().ToString("N");

        using var first = await http.PostIdempotentAsync(InvoiceMatricesRoot, Body(), key);
        using var replay = await http.PostIdempotentAsync(InvoiceMatricesRoot, Body(), key);
        var list = await http.ReadDataAsync(InvoiceMatricesRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task List_ShowsTheActiveInvoiceMatricesOnly()
    {
        var world = await factory.SeedProcurementWorldAsync("InvList");
        _ = await factory.AddMatrixAsync(world.Tenant, "Zeta", ApprovalMatrixTargets.PassiveInvoice);
        _ = await factory.AddMatrixAsync(world.Tenant, "Alpha", ApprovalMatrixTargets.PassiveInvoice);
        _ = await factory.AddMatrixAsync(world.Tenant, "Off", ApprovalMatrixTargets.PassiveInvoice, active: false);
        _ = await factory.AddMatrixAsync(world.Tenant, "Orders");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var list = await http.ReadDataAsync(InvoiceMatricesRoot);

        Assert.Equal(["Alpha", "Zeta"], list.EnumerateArray().Select(m => m.GetProperty("name").GetString()));
    }

    [Fact]
    public async Task Delete_DeactivatesTheMatrixAndReturnsTheEnvelope()
    {
        var world = await factory.SeedProcurementWorldAsync("InvDelete");
        var matrix = await factory.AddMatrixAsync(world.Tenant, "Gone", ApprovalMatrixTargets.PassiveInvoice);
        var order = await factory.AddMatrixAsync(world.Tenant, "Orders");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAsync($"{InvoiceMatricesRoot}/{matrix}");
        using var wrongKind = await http.DeleteAsync($"{InvoiceMatricesRoot}/{order}");
        using var missing = await http.DeleteAsync($"{InvoiceMatricesRoot}/{Guid.NewGuid()}");
        var list = await http.ReadDataAsync(InvoiceMatricesRoot);
        var state = await factory.MatrixStateAsync(matrix);

        Assert.Equal(HttpStatusCode.OK, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, wrongKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
        Assert.Equal((false, false), state);
    }

    [Fact]
    public async Task Anonymous_LedgerDeniedAndReadOnlyUsers_AreRejected()
    {
        var world = await factory.SeedProcurementWorldAsync("InvAccess");
        var matrix = await factory.AddMatrixAsync(world.Tenant, "Spend", ApprovalMatrixTargets.PassiveInvoice);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.LedgerDeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousList = await anonymous.GetAtAsync(InvoiceMatricesRoot);
        using var deniedList = await denied.GetAtAsync(InvoiceMatricesRoot);
        using var deniedCreate = await denied.PostAsJsonAsync(InvoiceMatricesRoot, Body());
        using var readerList = await reader.GetAtAsync(InvoiceMatricesRoot);
        using var readerCreate = await reader.PostAsJsonAsync(InvoiceMatricesRoot, Body());
        using var readerDelete = await reader.DeleteAsync($"{InvoiceMatricesRoot}/{matrix}");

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

        using var create = await client.PostAsJsonAsync(InvoiceMatricesRoot, new { });
        using var delete = await client.DeleteAsync($"{InvoiceMatricesRoot}/{Guid.CreateVersion7()}");

        Assert.Equal(419, (int)create.StatusCode);
        Assert.Equal(419, (int)delete.StatusCode);
    }

    [Fact]
    public async Task DataOfAnotherTenant_IsInvisible()
    {
        var world = await factory.SeedProcurementWorldAsync("InvTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("InvForeign");
        var foreign = await factory.AddMatrixAsync(foreignWorld.Tenant, "Foreign", ApprovalMatrixTargets.PassiveInvoice);
        _ = await factory.AddMatrixAsync(world.Tenant, "Own", ApprovalMatrixTargets.PassiveInvoice);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var delete = await http.DeleteAsync($"{InvoiceMatricesRoot}/{foreign}");
        var own = await http.ReadDataAsync(InvoiceMatricesRoot);
        var state = await factory.MatrixStateAsync(foreign);

        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
        Assert.Equal("Own", Assert.Single(own.EnumerateArray()).GetProperty("name").GetString());
        Assert.Equal((true, false), state);
    }

    private static object Body(string name = "Invoices") => new
    {
        name,
        tiers = new[] { new { tier_level = 1, approver_type = "role", approver_value = "admin", threshold_min = 0, threshold_max = 500 } },
    };
}
