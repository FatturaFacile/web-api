// <copyright file="ProcurementReceiptsReturnsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementReceiptsReturnsTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementReceiptsReturnsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var reads = await SendReadsAsync(anonymous, Guid.NewGuid(), Guid.NewGuid());
        var writes = await SendWritesAsync(anonymous, Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(4, reads.Length);
        Assert.Equal(2, writes.Length);
        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("RrDenied");
        var (receipt, purchaseReturn) = await SeedAsync(world.Tenant);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var reads = await SendReadsAsync(denied, receipt.Receipt, purchaseReturn);
        var writes = await SendWritesAsync(denied, receipt.Receipt, purchaseReturn, receipt.Lines[0]);

        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("pending", (await factory.InspectionStateAsync(receipt.Receipt)).Status);
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(purchaseReturn)).Status);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("RrReader");
        var (receipt, purchaseReturn) = await SeedAsync(world.Tenant);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var reads = await SendReadsAsync(reader, receipt.Receipt, purchaseReturn);
        var writes = await SendWritesAsync(reader, receipt.Receipt, purchaseReturn, receipt.Lines[0]);

        Assert.All(reads, status => Assert.Equal(HttpStatusCode.OK, status));
        Assert.All(writes, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("pending", (await factory.InspectionStateAsync(receipt.Receipt)).Status);
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(purchaseReturn)).Status);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        var writes = await SendWritesAsync(client, Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(2, writes.Length);
        Assert.All(writes, status => Assert.Equal(419, (int)status));
    }

    [Fact]
    public async Task ReceiptsAndReturnsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("RrTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("RrForeign");
        var (foreignReceipt, foreignReturn) = await SeedAsync(foreignWorld.Tenant);
        var (ownReceipt, ownReturn) = await SeedAsync(world.Tenant);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var showReceipt = await http.GetAtAsync($"{GoodsReceiptsRoot}/{foreignReceipt.Receipt}");
        using var showReturn = await http.GetAtAsync($"{ReturnsRoot}/{foreignReturn}");
        using var inspect = await http.PostAsJsonAsync($"{GoodsReceiptsRoot}/{foreignReceipt.Receipt}/inspection", new { results = new[] { new { purchase_receipt_line_id = foreignReceipt.Lines[0], quantity_released = 1 } } });
        using var creditNote = await http.PostAsJsonAsync($"{ReturnsRoot}/{foreignReturn}/credit-note", new { credit_note_reference = "CN-1" });
        var receipts = await http.ReadDataAsync(GoodsReceiptsRoot);
        var returns = await http.ReadDataAsync(ReturnsRoot);

        Assert.All(new[] { showReceipt, showReturn, inspect, creditNote }, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal([ownReceipt.Receipt.ToString()], receipts.EnumerateArray().Select(r => r.Id()));
        Assert.Equal([ownReturn.ToString()], returns.EnumerateArray().Select(r => r.Id()));
        Assert.Equal("pending", (await factory.InspectionStateAsync(foreignReceipt.Receipt)).Status);
        Assert.Equal("credit_requested", (await factory.ReturnStateAsync(foreignReturn)).Status);
    }

    private static async Task<HttpStatusCode[]> SendReadsAsync(HttpClient client, Guid receipt, Guid purchaseReturn)
    {
        var responses = new[]
        {
            await client.GetAtAsync(GoodsReceiptsRoot),
            await client.GetAtAsync($"{GoodsReceiptsRoot}/{receipt}"),
            await client.GetAtAsync(ReturnsRoot),
            await client.GetAtAsync($"{ReturnsRoot}/{purchaseReturn}"),
        };
        return Statuses(responses);
    }

    private static async Task<HttpStatusCode[]> SendWritesAsync(HttpClient client, Guid receipt, Guid purchaseReturn, Guid? line = null)
    {
        var responses = new[]
        {
            await client.PostAsJsonAsync($"{GoodsReceiptsRoot}/{receipt}/inspection", new { results = new[] { new { purchase_receipt_line_id = line ?? Guid.NewGuid(), quantity_released = 1 } } }),
            await client.PostAsJsonAsync($"{ReturnsRoot}/{purchaseReturn}/credit-note", new { credit_note_reference = "CN-1" }),
        };
        return Statuses(responses);
    }

    private static HttpStatusCode[] Statuses(HttpResponseMessage[] responses)
    {
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }

    private async Task<(SeededInspection Receipt, Guid Return)> SeedAsync(Guid tenant)
    {
        var supplier = await factory.AddSupplierAsync(tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
        return (await factory.AddInspectionReceiptAsync(tenant, order), await factory.AddReturnAsync(tenant, order));
    }
}
