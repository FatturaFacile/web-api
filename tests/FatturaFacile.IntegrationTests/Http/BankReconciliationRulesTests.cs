// <copyright file="BankReconciliationRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class BankReconciliationRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = BankingTestSupport.RulesRoot;

    [Fact]
    public async Task Store_CreatesARuleWithItsDefaults()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleStore");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAtAsync(Root, new { name = "Fees", category = "bank_fee" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("Fees", "bank_fee", 100, true, 0m), (data.GetProperty("name").GetString(), data.GetProperty("category").GetString(), data.GetProperty("priority").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("amount_tolerance").AsDecimal()));
    }

    [Fact]
    public async Task Store_AcceptsEveryField()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleFull");
        _ = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PostAtAsync(Root, new
        {
            name = "Rent",
            category = "other",
            priority = 5,
            is_active = false,
            direction = "debit",
            expected_amount = 900m,
            amount_tolerance = 2m,
            min_amount = 1m,
            max_amount = 2000m,
            reference_contains = "RENT",
            description_contains = "rent",
            counterparty_iban = BankingTestSupport.Iban,
            counterparty_name_contains = "Landlord",
            ledger_account_code = "6100",
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal((5, false, "debit", 900m, "6100"), (data.GetProperty("priority").GetInt32(), data.GetProperty("is_active").GetBoolean(), data.GetProperty("direction").GetString(), data.GetProperty("expected_amount").AsDecimal(), data.GetProperty("ledger_account_code").GetString()));
    }

    [Fact]
    public async Task Store_RejectsInvalidInputAndADuplicateName()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostAtAsync(Root, new { name = "Fees", category = "tax" });

        using var empty = await client.PostAtAsync(Root, new { });
        using var duplicate = await client.PostAtAsync(Root, new { name = "Fees", category = "tax" });
        using var bad = await client.PostAtAsync(Root, new
        {
            name = "Bad",
            category = "invoice",
            priority = 0,
            direction = "up",
            expected_amount = 0m,
            min_amount = 10m,
            max_amount = 5m,
            counterparty_iban = "1234",
            ledger_account_code = "9999",
        });
        var errors = await bad.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("name"));
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        foreach (var field in new[] { "category", "priority", "direction", "expected_amount", "max_amount", "counterparty_iban", "ledger_account_code" })
        {
            Assert.True(errors.HasError(field), field);
        }
    }

    [Fact]
    public async Task Index_ListsTheRulesByPriority()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleIndex");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostAtAsync(Root, new { name = "Late", category = "tax", priority = 50 });
        _ = await client.PostAtAsync(Root, new { name = "Early", category = "other", priority = 1 });

        using var response = await client.GetAtAsync(Root);
        using var filtered = await client.GetAtAsync(Root + "?filter[category]=other");
        var names = (await response.ReadJsonAsync()).Strings("name");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["Early", "Late"], names);
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Update_ChangesOnlyTheSentFields_WithPutAndPatch()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = (await (await client.PostAtAsync(Root, new { name = "Fees", category = "bank_fee", direction = "debit" })).ReadJsonAsync()).GetProperty("data");

        using var put = await client.PutAtAsync($"{Root}/{rule.Id()}", new { priority = 7 });
        using var patch = await client.PatchJsonAsync($"{Root}/{rule.Id()}", new { name = "Fees v2", direction = (string?)null });
        var data = (await patch.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(7, (await put.ReadJsonAsync()).GetProperty("data").GetProperty("priority").GetInt32());
        Assert.Equal(HttpStatusCode.OK, patch.StatusCode);
        Assert.Equal(("Fees v2", 7, System.Text.Json.JsonValueKind.Null), (data.GetProperty("name").GetString(), data.GetProperty("priority").GetInt32(), data.GetProperty("direction").ValueKind));
    }

    [Fact]
    public async Task Update_RejectsInvalidInputKeepsItsOwnNameAndReportsUnknownRules()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleUpdateBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = (await (await client.PostAtAsync(Root, new { name = "Fees", category = "tax" })).ReadJsonAsync()).GetProperty("data");
        _ = await client.PostAtAsync(Root, new { name = "Rent", category = "other" });

        using var same = await client.PutAtAsync($"{Root}/{rule.Id()}", new { name = "Fees" });
        using var taken = await client.PutAtAsync($"{Root}/{rule.Id()}", new { name = "Rent" });
        using var badCategory = await client.PutAtAsync($"{Root}/{rule.Id()}", new { category = "invoice" });
        using var missing = await client.PutAtAsync($"{Root}/{Guid.CreateVersion7()}", new { priority = 3 });

        Assert.Equal(HttpStatusCode.OK, same.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.True((await taken.ReadJsonAsync()).HasError("name"));
        Assert.True((await badCategory.ReadJsonAsync()).HasError("category"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesTheRule_OrNotFound()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleDestroy");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = (await (await client.PostAtAsync(Root, new { name = "Fees", category = "tax" })).ReadJsonAsync()).GetProperty("data");

        using var deleted = await client.DeleteAtAsync($"{Root}/{rule.Id()}");
        using var again = await client.DeleteAtAsync($"{Root}/{rule.Id()}");
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task ARule_FilesTheMatchingLineWhenAStatementIsImported()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("BankRuleApplied");
        var accounts = await factory.SeedBankingLedgerAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PostAtAsync(Root, new { name = "Fees", category = "bank_fee", direction = "debit", description_contains = "charges", ledger_account_code = "6100" });

        var statement = await client.ImportStatementAsync(BankingTestSupport.BuildCamt(BankingTestSupport.Iban, CamtEntry.Debit(10m, "Bank charges"), CamtEntry.Debit(20m, "Something else")));
        var lines = statement.GetProperty("lines").EnumerateArray().ToArray();

        Assert.Equal(("partially_reconciled", "rule", "bank_fee"), (statement.GetProperty("status").GetString(), lines[0].GetProperty("reconciliation_type").GetString(), lines[0].GetProperty("reconciliation_category").GetString()));
        Assert.False(lines[1].GetProperty("reconciled").GetBoolean());
        Assert.Equal(-10m, await factory.NetDebitAsync(accounts["bank"]));
    }
}
