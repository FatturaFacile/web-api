// <copyright file="IntragroupInputsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ConsolidationRunSupport;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class IntragroupInputsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string DividendsSuffix = "/intragroup-dividends";
    private const string TransactionsSuffix = "/intragroup-transactions";

    [Fact]
    public async Task Dividends_AreCreatedListedAndDeleted()
    {
        var (http, world, group) = await SetUpAsync("IgDividend");
        using var client = http;
        var income = Guid.NewGuid();
        var equity = Guid.NewGuid();

        using var created = await client.PostAsJsonAsync(GroupPath(group, DividendsSuffix), new { payer_tenant_id = world.Foreign, receiver_tenant_id = world.Tenant, dividend_date = "2026-01-15", amount = 125.5, income_account_id = income, equity_account_id = equity });
        var json = await created.ReadJsonAsync();
        var data = json.GetProperty("data");
        var listed = await client.ReadDataAsync(GroupPath(group, DividendsSuffix));
        using var deleted = await client.DeleteAtAsync($"{DividendsRoot}/{data.Id()}");
        var deletedJson = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{DividendsRoot}/{data.Id()}");
        var after = await client.ReadDataAsync(GroupPath(group, DividendsSuffix));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Intragroup dividend created", json.GetProperty("message").GetString());
        Assert.Equal((group, world.Foreign.ToString(), world.Tenant.ToString(), "2026-01-15", "125.5000"), (data.GetProperty("group_id").GetString(), data.GetProperty("payer_tenant_id").GetString(), data.GetProperty("receiver_tenant_id").GetString(), data.GetProperty("dividend_date").GetString(), data.GetProperty("amount").GetString()));
        Assert.Equal((income.ToString(), equity.ToString()), (data.GetProperty("income_account_id").GetString(), data.GetProperty("equity_account_id").GetString()));
        Assert.Equal(data.Id(), Assert.Single(listed.EnumerateArray()).Id());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Intragroup dividend deleted", deletedJson.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, after.GetArrayLength());
    }

    [Fact]
    public async Task Dividends_RejectInvalidInput()
    {
        var (http, world, group) = await SetUpAsync("IgDividendInvalid");
        using var client = http;
        var path = GroupPath(group, DividendsSuffix);

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var same = await client.PostAsJsonAsync(path, Dividend(world.Tenant, world.Tenant, 100));
        using var strangerPayer = await client.PostAsJsonAsync(path, Dividend(Guid.NewGuid(), world.Tenant, 100));
        using var strangerReceiver = await client.PostAsJsonAsync(path, Dividend(world.Foreign, Guid.NewGuid(), 100));
        using var zero = await client.PostAsJsonAsync(path, Dividend(world.Foreign, world.Tenant, 0));
        using var negative = await client.PostAsJsonAsync(path, Dividend(world.Foreign, world.Tenant, -5));
        using var decimals = await client.PostAsJsonAsync(path, Dividend(world.Foreign, world.Tenant, 1.12345m));
        using var types = await client.PostAsJsonAsync(path, new { payer_tenant_id = "x", receiver_tenant_id = 5, dividend_date = "nope", amount = "x", income_account_id = "x", equity_account_id = 3 });
        using var unknownGroup = await client.PostAsJsonAsync(GroupPath(Guid.NewGuid().ToString(), DividendsSuffix), DividendBody(world.Foreign, world.Tenant));

        Assert.All(new[] { empty, same, strangerPayer, strangerReceiver, zero, negative, decimals, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("amount", "dividend_date", "equity_account_id", "income_account_id", "payer_tenant_id", "receiver_tenant_id"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("receiver_tenant_id"), await ErrorKeysAsync(same));
        Assert.Equal(Keys("payer_tenant_id"), await ErrorKeysAsync(strangerPayer));
        Assert.Equal(Keys("receiver_tenant_id"), await ErrorKeysAsync(strangerReceiver));
        Assert.Equal(Keys("amount"), await ErrorKeysAsync(zero));
        Assert.Equal(Keys("amount"), await ErrorKeysAsync(negative));
        Assert.Equal(Keys("amount"), await ErrorKeysAsync(decimals));
        Assert.Equal(Keys("amount", "dividend_date", "equity_account_id", "income_account_id", "payer_tenant_id", "receiver_tenant_id"), await ErrorKeysAsync(types));
        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
    }

    [Fact]
    public async Task Dividends_WithAnIdempotencyKey_AreCreatedOnlyOnce()
    {
        var (http, world, group) = await SetUpAsync("IgDividendIdem");
        using var client = http;
        var key = "ci-dividend-" + Guid.NewGuid().ToString("N");
        var body = DividendBody(world.Foreign, world.Tenant);

        using var first = await client.PostIdempotentAsync(GroupPath(group, DividendsSuffix), body, key);
        using var replay = await client.PostIdempotentAsync(GroupPath(group, DividendsSuffix), body, key);
        var listed = await client.ReadDataAsync(GroupPath(group, DividendsSuffix));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, listed.GetArrayLength());
    }

    [Fact]
    public async Task Transactions_AreCreatedListedAndDeleted()
    {
        var (http, world, group) = await SetUpAsync("IgTransaction");
        using var client = http;
        var relation = await CreateRelationAsync(client, group, world.Tenant, world.Foreign);

        using var created = await client.PostAsJsonAsync(GroupPath(group, TransactionsSuffix), new { seller_tenant_id = world.Tenant, buyer_tenant_id = world.Foreign, asset_type = "fixed_asset", transaction_date = "2026-01-10", sale_price = 150, seller_cost = 100, asset_account_id = Guid.NewGuid(), profit_account_id = Guid.NewGuid(), relation_id = relation.Id(), description = "Machine", currency = "eur", remaining_percentage = 80, opening_remaining_percentage = 90, useful_life_years = 5 });
        var json = await created.ReadJsonAsync();
        var data = json.GetProperty("data");
        var listed = await client.ReadDataAsync(GroupPath(group, TransactionsSuffix));
        using var deleted = await client.DeleteAtAsync($"{TransactionsRoot}/{data.Id()}");
        var deletedJson = await deleted.ReadJsonAsync();
        using var again = await client.DeleteAtAsync($"{TransactionsRoot}/{data.Id()}");
        var after = await client.ReadDataAsync(GroupPath(group, TransactionsSuffix));

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("Intragroup transaction created", json.GetProperty("message").GetString());
        Assert.Equal((group, "fixed_asset", "2026-01-10", "150.0000", "100.0000", "50.0000"), (data.GetProperty("group_id").GetString(), data.GetProperty("asset_type").GetString(), data.GetProperty("transaction_date").GetString(), data.GetProperty("sale_price").GetString(), data.GetProperty("seller_cost").GetString(), data.GetProperty("margin_amount").GetString()));
        Assert.Equal(("EUR", "Machine", relation.Id(), "80.0000", 5), (data.GetProperty("currency").GetString(), data.GetProperty("description").GetString(), data.GetProperty("relation_id").GetString(), data.GetProperty("remaining_percentage").GetString(), data.GetProperty("useful_life_years").GetInt32()));
        Assert.Equal(data.Id(), Assert.Single(listed.EnumerateArray()).Id());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("Intragroup transaction deleted", deletedJson.GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, after.GetArrayLength());
    }

    [Fact]
    public async Task Transactions_DefaultTheMarginTheCurrencyAndTheRemainingShare()
    {
        var (http, world, group) = await SetUpAsync("IgTransactionDefaults");
        using var client = http;

        var data = await client.AddTransactionAsync(group, world.Tenant, world.Foreign);

        Assert.Equal(("50.0000", "EUR", "100.0000"), (data.GetProperty("margin_amount").GetString(), data.GetProperty("currency").GetString(), data.GetProperty("remaining_percentage").GetString()));
        Assert.Equal("inventory", data.GetProperty("asset_type").GetString());
    }

    [Fact]
    public async Task Transactions_RejectInvalidInput()
    {
        var (http, world, group) = await SetUpAsync("IgTransactionInvalid");
        using var client = http;
        var otherGroup = await client.CreateConsolidationGroupAsync("Other relations");
        _ = await client.AddConsolidationMemberAsync(otherGroup, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(otherGroup, world.Foreign);
        var foreignRelation = await CreateRelationAsync(client, otherGroup, world.Tenant, world.Foreign);
        var path = GroupPath(group, TransactionsSuffix);
        var seller = world.Tenant;
        var buyer = world.Foreign;

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var same = await client.PostAsJsonAsync(path, Transaction(seller, seller));
        using var strangerSeller = await client.PostAsJsonAsync(path, Transaction(Guid.NewGuid(), buyer));
        using var strangerBuyer = await client.PostAsJsonAsync(path, Transaction(seller, Guid.NewGuid()));
        using var assetType = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("asset_type", "land")));
        using var currency = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("currency", "EU")));
        using var remaining = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("remaining_percentage", 101)));
        using var opening = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("opening_remaining_percentage", -1)));
        using var remainingDecimals = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("remaining_percentage", 1.12345m)));
        using var life = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("useful_life_years", 0)));
        using var lifeTooLong = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("useful_life_years", 101)));
        using var price = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("sale_price", 1.12345m)));
        using var longDescription = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("description", new string('x', 256))));
        using var otherRelation = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("relation_id", foreignRelation.Id())));
        using var randomRelation = await client.PostAsJsonAsync(path, Transaction(seller, buyer, ("relation_id", Guid.NewGuid().ToString())));
        using var types = await client.PostAsJsonAsync(path, new { seller_tenant_id = "x", buyer_tenant_id = 1, asset_type = 5, transaction_date = "nope", sale_price = "x", seller_cost = "x", margin_amount = "x", asset_account_id = "x", profit_account_id = 2, relation_id = "x", description = 7, currency = 8, remaining_percentage = "x", opening_remaining_percentage = "x", useful_life_years = "x" });
        using var unknownGroup = await client.PostAsJsonAsync(GroupPath(Guid.NewGuid().ToString(), TransactionsSuffix), TransactionBody(seller, buyer));

        Assert.All(new[] { empty, same, strangerSeller, strangerBuyer, assetType, currency, remaining, opening, remainingDecimals, life, lifeTooLong, price, longDescription, otherRelation, randomRelation, types }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(Keys("asset_account_id", "asset_type", "buyer_tenant_id", "profit_account_id", "seller_tenant_id", "transaction_date"), await ErrorKeysAsync(empty));
        Assert.Equal(Keys("buyer_tenant_id"), await ErrorKeysAsync(same));
        Assert.Equal(Keys("seller_tenant_id"), await ErrorKeysAsync(strangerSeller));
        Assert.Equal(Keys("buyer_tenant_id"), await ErrorKeysAsync(strangerBuyer));
        Assert.Equal(Keys("asset_type"), await ErrorKeysAsync(assetType));
        Assert.Equal(Keys("currency"), await ErrorKeysAsync(currency));
        Assert.Equal(Keys("remaining_percentage"), await ErrorKeysAsync(remaining));
        Assert.Equal(Keys("opening_remaining_percentage"), await ErrorKeysAsync(opening));
        Assert.Equal(Keys("remaining_percentage"), await ErrorKeysAsync(remainingDecimals));
        Assert.Equal(Keys("useful_life_years"), await ErrorKeysAsync(life));
        Assert.Equal(Keys("useful_life_years"), await ErrorKeysAsync(lifeTooLong));
        Assert.Equal(Keys("sale_price"), await ErrorKeysAsync(price));
        Assert.Equal(Keys("description"), await ErrorKeysAsync(longDescription));
        Assert.Equal(Keys("relation_id"), await ErrorKeysAsync(otherRelation));
        Assert.Equal(Keys("relation_id"), await ErrorKeysAsync(randomRelation));
        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
    }

    [Fact]
    public async Task Transactions_WithAnIdempotencyKey_AreCreatedOnlyOnce()
    {
        var (http, world, group) = await SetUpAsync("IgTransactionIdem");
        using var client = http;
        var key = "ci-transaction-" + Guid.NewGuid().ToString("N");
        var body = TransactionBody(world.Tenant, world.Foreign);

        using var first = await client.PostIdempotentAsync(GroupPath(group, TransactionsSuffix), body, key);
        using var replay = await client.PostIdempotentAsync(GroupPath(group, TransactionsSuffix), body, key);
        var listed = await client.ReadDataAsync(GroupPath(group, TransactionsSuffix));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, listed.GetArrayLength());
    }

    [Fact]
    public async Task Index_OfAnUnknownGroupIsNotFound()
    {
        var (http, _, _) = await SetUpAsync("IgIndexMissing");
        using var client = http;

        using var dividends = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), DividendsSuffix));
        using var transactions = await client.GetAtAsync(GroupPath(Guid.NewGuid().ToString(), TransactionsSuffix));
        using var dividend = await client.DeleteAtAsync($"{DividendsRoot}/{Guid.NewGuid()}");
        using var transaction = await client.DeleteAtAsync($"{TransactionsRoot}/{Guid.NewGuid()}");

        Assert.All(new[] { dividends, transactions, dividend, transaction }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Inputs_AreIsolatedBetweenTenants()
    {
        var (http, mine, mineGroup) = await SetUpAsync("IgIsolation");
        using var client = http;
        var (otherHttp, other, theirs) = await SetUpAsync("IgIsolationOther");
        using var theirsClient = otherHttp;
        var dividend = await theirsClient.AddDividendAsync(theirs, other.Foreign, other.Tenant);
        var transaction = await theirsClient.AddTransactionAsync(theirs, other.Tenant, other.Foreign);
        _ = await client.AddDividendAsync(mineGroup, mine.Foreign, mine.Tenant);

        using var listDividends = await client.GetAtAsync(GroupPath(theirs, DividendsSuffix));
        using var listTransactions = await client.GetAtAsync(GroupPath(theirs, TransactionsSuffix));
        using var storeDividend = await client.PostAsJsonAsync(GroupPath(theirs, DividendsSuffix), DividendBody(mine.Foreign, mine.Tenant));
        using var storeTransaction = await client.PostAsJsonAsync(GroupPath(theirs, TransactionsSuffix), TransactionBody(mine.Tenant, mine.Foreign));
        using var deleteDividend = await client.DeleteAtAsync($"{DividendsRoot}/{dividend.Id()}");
        using var deleteTransaction = await client.DeleteAtAsync($"{TransactionsRoot}/{transaction.Id()}");
        var theirDividends = await theirsClient.ReadDataAsync(GroupPath(theirs, DividendsSuffix));
        var theirTransactions = await theirsClient.ReadDataAsync(GroupPath(theirs, TransactionsSuffix));

        Assert.All(new[] { listDividends, listTransactions, storeDividend, storeTransaction, deleteDividend, deleteTransaction }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(1, theirDividends.GetArrayLength());
        Assert.Equal(1, theirTransactions.GetArrayLength());
    }

    [Fact]
    public async Task Access_IsLimitedByAuthenticationRoleAndModulePermission()
    {
        var (http, world, group) = await SetUpAsync("IgAccess");
        using var owner = http;
        var dividend = (await owner.AddDividendAsync(group, world.Foreign, world.Tenant)).Id();
        var transaction = (await owner.AddTransactionAsync(group, world.Tenant, world.Foreign)).Id();
        using var anonymous = factory.CreateClient();
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var path in new[] { GroupPath(group, DividendsSuffix), GroupPath(group, TransactionsSuffix) })
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var (method, path) in new (HttpMethod, string)[]
        {
            (HttpMethod.Post, GroupPath(group, DividendsSuffix)),
            (HttpMethod.Post, GroupPath(group, TransactionsSuffix)),
            (HttpMethod.Delete, $"{DividendsRoot}/{dividend}"),
            (HttpMethod.Delete, $"{TransactionsRoot}/{transaction}"),
        })
        {
            using var anonymousWrite = await SendEmptyAsync(anonymous, method, path);
            using var deniedWrite = await SendEmptyAsync(denied, method, path);
            using var readerWrite = await SendEmptyAsync(reader, method, path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        foreach (var (method, path) in new (HttpMethod, string)[]
        {
            (HttpMethod.Post, GroupPath(id.ToString(), DividendsSuffix)),
            (HttpMethod.Post, GroupPath(id.ToString(), TransactionsSuffix)),
            (HttpMethod.Delete, $"{DividendsRoot}/{id}"),
            (HttpMethod.Delete, $"{TransactionsRoot}/{id}"),
        })
        {
            using var response = await SendEmptyAsync(client, method, path);
            Assert.Equal(419, (int)response.StatusCode);
        }
    }

    private static object Dividend(Guid payer, Guid receiver, decimal amount) => new
    {
        payer_tenant_id = payer,
        receiver_tenant_id = receiver,
        dividend_date = "2026-01-15",
        amount,
        income_account_id = Guid.NewGuid(),
        equity_account_id = Guid.NewGuid(),
    };

    private static Dictionary<string, object?> Transaction(Guid seller, Guid buyer, params (string Key, object? Value)[] overrides)
    {
        var body = new Dictionary<string, object?>
        {
            ["seller_tenant_id"] = seller,
            ["buyer_tenant_id"] = buyer,
            ["asset_type"] = "inventory",
            ["transaction_date"] = "2026-01-10",
            ["sale_price"] = 150m,
            ["seller_cost"] = 100,
            ["asset_account_id"] = Guid.NewGuid(),
            ["profit_account_id"] = Guid.NewGuid(),
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return body;
    }

    private static async Task<JsonElement> CreateRelationAsync(HttpClient client, string groupId, Guid entityA, Guid entityB)
    {
        using var response = await client.PostAsJsonAsync(GroupPath(groupId, "/relations"), new { entity_a_tenant_id = entityA, entity_b_tenant_id = entityB });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task<(HttpClient Client, LedgerWorld World, string Group)> SetUpAsync(string label)
    {
        var world = await factory.SeedLedgerWorldAsync(label);
        await factory.GrantMembershipAsync(world.OwnerEmail, world.Foreign);
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var group = await client.CreateConsolidationGroupAsync("Group " + label);
        _ = await client.AddConsolidationMemberAsync(group, world.Tenant);
        _ = await client.AddConsolidationMemberAsync(group, world.Foreign);
        return (client, world, group);
    }
}
