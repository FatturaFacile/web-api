// <copyright file="SupplierCostRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SupplierCostRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.CostRulesRoot;

    [Fact]
    public async Task Store_CreatesKeywordAndSupplierWideRules_AndIndexListsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("Rules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = (await factory.PostingAccountsAsync(world.Tenant))[PostingAccountRoles.PurchaseExpense];

        var keyword = await client.CreateAsync(Root, new { supplier_id = world.Supplier, keyword = "fuel", cost_account_id = account });
        var wide = await client.CreateAsync(Root, new { supplier_id = world.Supplier, cost_account_id = account });
        var list = await client.GetDataAsync(Root);

        Assert.Equal("fuel", keyword.GetProperty("keyword").GetString());
        Assert.Equal(JsonValueKind.Null, wide.GetProperty("keyword").ValueKind);
        Assert.Equal(account.ToString(), keyword.GetProperty("cost_account_id").GetString());
        Assert.Equal(2, list.GetArrayLength());
    }

    [Fact]
    public async Task Store_WithInvalidValues_ReportsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("RulesInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.PostAsJsonAsync(Root, new { supplier_id = Guid.CreateVersion7(), keyword = "x", cost_account_id = Guid.Empty });
        using var tooLong = await client.PostAsJsonAsync(Root, new { supplier_id = world.Supplier, keyword = new string('k', 101), cost_account_id = Guid.CreateVersion7() });
        using var foreignAccount = await client.PostAsJsonAsync(Root, new { supplier_id = world.Supplier, keyword = "z", cost_account_id = Guid.CreateVersion7() });
        using var typed = await client.PostAsJsonAsync(Root, new { supplier_id = "x", keyword = 3, cost_account_id = "y" });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True(emptyBody.HasError("supplier_id"));
        Assert.True(emptyBody.HasError("cost_account_id"));
        var unknownBody = await unknown.ReadJsonAsync();
        Assert.True(unknownBody.HasError("supplier_id"));
        Assert.True(unknownBody.HasError("keyword"));
        Assert.True(unknownBody.HasError("cost_account_id"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("keyword"));
        Assert.True((await foreignAccount.ReadJsonAsync()).HasError("cost_account_id"));
        var typedBody = await typed.ReadJsonAsync();
        Assert.True(typedBody.HasError("supplier_id"));
        Assert.True(typedBody.HasError("cost_account_id"));
    }

    [Fact]
    public async Task Destroy_RemovesTheRuleSoItLeavesTheList()
    {
        var world = await factory.SeedPurchasesWorldAsync("RulesDestroy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = await factory.AddCostRuleAsync(world.Tenant, world.Supplier);

        using var deleted = await client.DeleteAtAsync($"{Root}/{id}");
        using var again = await client.DeleteAtAsync($"{Root}/{id}");
        var list = await client.GetDataAsync(Root);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await deleted.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, list.GetArrayLength());
    }

    [Fact]
    public async Task LedgerModuleDenied_BlocksEveryEndpoint_WhileProcurementDeniedDoes()
    {
        var world = await factory.SeedPurchasesWorldAsync("RulesGates");
        var id = await factory.AddCostRuleAsync(world.Tenant, world.Supplier);
        using var noLedger = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        using var noProcurement = await factory.CreateBearerClientAsync(world.DeniedProcurementEmail);

        using var ledgerIndex = await noLedger.GetAtAsync(Root);
        using var ledgerStore = await noLedger.PostAsJsonAsync(Root, new { });
        using var ledgerDestroy = await noLedger.DeleteAtAsync($"{Root}/{id}");
        using var procurementIndex = await noProcurement.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Forbidden, ledgerIndex.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ledgerStore.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ledgerDestroy.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, procurementIndex.StatusCode);
    }
}
