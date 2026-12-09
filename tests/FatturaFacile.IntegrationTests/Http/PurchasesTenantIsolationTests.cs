// <copyright file="PurchasesTenantIsolationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchasesTenantIsolationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task RowsOfAnotherTenant_AreNotFoundAndNotListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("IsolationOwner");
        var other = await factory.SeedPurchasesWorldAsync("IsolationOther");
        var order = await factory.AddOrderAsync(world.Tenant, world.Supplier, "PO-ISO-1");
        var invoice = await factory.AddPassiveInvoiceAsync(world.Tenant, world.Supplier, new PassiveInvoiceSeed { Number = "INV-ISO-1" });
        var rule = await factory.AddCostRuleAsync(world.Tenant, world.Supplier);
        _ = await factory.AddRequestAsync(world.Tenant, world.Owner, "PR-ISO-1");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var receive = await owner.PostAsJsonAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}/receive", new { });
        var receipt = (await receive.ReadJsonAsync()).GetProperty("data").Id();
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var invoicePath = $"{PurchasesTestSupport.SupplierInvoicesRoot}/{invoice.Id}";

        var statuses = new List<HttpStatusCode>();
        foreach (var path in new[]
        {
            $"{PurchasesTestSupport.OrdersRoot}/{order.Id}",
            $"{PurchasesTestSupport.ReceiptsRoot}/{receipt}",
            invoicePath,
            invoicePath + "/lines",
        })
        {
            using var response = await intruder.GetAtAsync(path);
            statuses.Add(response.StatusCode);
        }

        using var update = await intruder.PutAtAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}", new { notes = "Hijack" });
        using var confirm = await intruder.PostAtAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}/confirm");
        using var receiveForeign = await intruder.PostAsJsonAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}/receive", new { });
        using var costAccount = await intruder.PutAtAsync(invoicePath + "/cost-account", new { cost_account_id = (await factory.PostingAccountsAsync(other.Tenant))[PostingAccountRoles.PurchaseExpense] });
        using var competence = await intruder.PutAtAsync($"{invoicePath}/lines/{invoice.LineIds[0]}/competence", new { });
        using var markPaid = await intruder.PostAtAsync(invoicePath + "/mark-paid");
        using var selfInvoice = await intruder.PostAsJsonAsync($"{PurchasesTestSupport.PassiveInvoicesRoot}/{invoice.Id}/self-invoice", new { document_type = "TD16", date = "2026-03-20", tax_rate = 22m });
        using var destroy = await intruder.DeleteAtAsync($"{PurchasesTestSupport.CostRulesRoot}/{rule}");
        using var foreignSupplier = await intruder.PostAsJsonAsync(PurchasesTestSupport.OrdersRoot, PurchasesTestSupport.OrderBody(world.Supplier));

        Assert.All(statuses, status => Assert.Equal(HttpStatusCode.NotFound, status));
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, confirm.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, receiveForeign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, costAccount.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, competence.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, markPaid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, selfInvoice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, destroy.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignSupplier.StatusCode);
        Assert.True((await foreignSupplier.ReadJsonAsync()).HasError("supplier_id"));

        foreach (var root in new[]
        {
            PurchasesTestSupport.OrdersRoot,
            PurchasesTestSupport.ReceiptsRoot,
            PurchasesTestSupport.RequestsRoot,
            PurchasesTestSupport.SupplierInvoicesRoot,
            PurchasesTestSupport.PassiveInvoicesRoot,
        })
        {
            using var list = await intruder.GetAtAsync(root);
            Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        }

        Assert.Equal(0, (await intruder.GetDataAsync(PurchasesTestSupport.CostRulesRoot)).GetArrayLength());
        Assert.Equal(1, (await owner.GetDataAsync(PurchasesTestSupport.CostRulesRoot)).GetArrayLength());
        Assert.Equal("received", (await owner.GetDataAsync($"{PurchasesTestSupport.OrdersRoot}/{order.Id}")).GetProperty("status").GetString());
    }
}
