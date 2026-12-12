// <copyright file="TreasuryMovementsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The movements the treasury posts: internal transfers, bank fees and interest, their journal entries and balances, the retries with
/// the same client key, the refusals, and the list of the movements.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryMovementsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Accounts = "/api/v1/treasury/bank-accounts";
    private const string Transfers = "/api/v1/treasury/transfers";
    private const string Movements = "/api/v1/treasury/movements";
    private const string ChIban = "CH9300762011623852957";
    private const string ItIban = "IT60X0542811101000000123456";
    private const string DeIban = "DE89370400440532013000";

    private static string Today => DateOnly.FromDateTime(DateTime.UtcNow).Day();

    [Fact]
    public async Task Transfer_MovesTheMoneyWithOneBalancedEntry_AndARetryReturnsTheSameMovement()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrMvTransfer");
        var from = await factory.AddLedgerAccountAsync(world.Tenant, "1031", "asset");
        var to = await factory.AddLedgerAccountAsync(world.Tenant, "1032", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await OpenAsync(client, "Source", ChIban, "EUR", from, 1000m);
        var target = await OpenAsync(client, "Target", ItIban, "EUR", to);

        using var first = await client.PostAsJsonAsync(Transfers, Body(source, target, 250.5m, "tr-1"));
        using var retry = await client.PostAsJsonAsync(Transfers, Body(source, target, 250.5m, "tr-1"));
        var created = (await first.ReadJsonAsync()).GetProperty("data");
        var repeated = (await retry.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, retry.StatusCode);
        Assert.Equal(created.Id(), repeated.Id());
        Assert.Equal(("transfer", 250.5m, "EUR", "tr-1"), (created.GetProperty("movement_type").GetString(), created.GetProperty("amount").AsDecimal(), created.GetProperty("currency").GetString(), created.GetProperty("idempotency_key").GetString()));
        Assert.StartsWith("Transfer " + ChIban, created.GetProperty("description").GetString(), StringComparison.Ordinal);
        Assert.NotEqual(JsonValueKind.Null, created.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal((749.5m, 749.5m), (await BalanceAsync(client, source, "current_balance"), await BalanceAsync(client, source, "available_balance")));
        Assert.Equal(250.5m, await BalanceAsync(client, target, "current_balance"));
        Assert.Equal((-250.5m, 250.5m), (await factory.NetDebitAsync(from), await factory.NetDebitAsync(to)));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryTransferSource));
    }

    [Fact]
    public async Task Transfer_RefusesInvalidForms_AndAccountsThatCannotTakePart()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrMvRefuse");
        var ledgerA = await factory.AddLedgerAccountAsync(world.Tenant, "1041", "asset");
        var ledgerB = await factory.AddLedgerAccountAsync(world.Tenant, "1042", "asset");
        var ledgerC = await factory.AddLedgerAccountAsync(world.Tenant, "1043", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await OpenAsync(client, "A", ChIban, "EUR", ledgerA, 100m);
        var b = await OpenAsync(client, "B", ItIban, "EUR", ledgerB);
        var foreign = await OpenAsync(client, "Foreign", DeIban, "CHF", ledgerC);
        var unlinked = await OpenAsync(client, "Unlinked", "FR1420041010050500013M02606", "EUR");
        var closed = await OpenAsync(client, "Closed", "GB82WEST12345698765432", "EUR", ledgerA);
        using var close = await client.PutAsJsonAsync($"{Accounts}/{closed}", new { is_active = false });

        using var empty = await client.PostAsJsonAsync(Transfers, new { });
        using var invalid = await client.PostAsJsonAsync(Transfers, new { from_bank_account_id = a, to_bank_account_id = a, amount = 0, transfer_date = "tomorrow", description = new string('d', 256), idempotency_key = new string('k', 101) });
        using var decimals = await client.PostAsJsonAsync(Transfers, new { from_bank_account_id = a, to_bank_account_id = b, amount = 1.234m, transfer_date = Today, idempotency_key = "k" });
        using var tooBig = await client.PostAsJsonAsync(Transfers, new { from_bank_account_id = a, to_bank_account_id = b, amount = 10_000_000_000_000.5m, transfer_date = Today, idempotency_key = "k" });
        using var unknown = await client.PostAsJsonAsync(Transfers, Body(a, Guid.NewGuid().ToString(), 5m, "u-1"));
        using var mismatch = await client.PostAsJsonAsync(Transfers, Body(a, foreign, 5m, "m-1"));
        using var withUnlinked = await client.PostAsJsonAsync(Transfers, Body(a, unlinked, 5m, "l-1"));
        using var fromUnlinked = await client.PostAsJsonAsync(Transfers, Body(unlinked, a, 5m, "l-2"));
        using var withClosed = await client.PostAsJsonAsync(Transfers, Body(a, closed, 5m, "c-1"));
        using var wrongType = await client.PostAsJsonAsync(Transfers, new { from_bank_account_id = 5, to_bank_account_id = "x", amount = "ten", transfer_date = 20_260_101, idempotency_key = 5 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("from_bank_account_id", "to_bank_account_id", "amount", "transfer_date", "idempotency_key");
        (await invalid.ReadJsonAsync()).AssertErrors("to_bank_account_id", "amount", "transfer_date", "description", "idempotency_key");
        (await decimals.ReadJsonAsync()).AssertErrors("amount");
        (await tooBig.ReadJsonAsync()).AssertErrors("amount");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("to_bank_account_id");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mismatch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withUnlinked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, fromUnlinked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withClosed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(100m, await BalanceAsync(client, a, "current_balance"));
        Assert.Equal(0, await factory.CountEntriesAsync(world.Tenant, JournalTypes.TreasuryTransferSource));
    }

    [Fact]
    public async Task Charge_PostsFeesAndInterest_OnTheAccountsThePreferencesName()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrMvCharge");
        var bank = await factory.AddLedgerAccountAsync(world.Tenant, "1051", "asset");
        var income = await factory.AddLedgerAccountAsync(world.Tenant, "4951", "revenue");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await OpenAsync(client, "Charged", ChIban, "EUR", bank, 500m);
        var path = $"{Accounts}/{account}/charges";

        using var fee = await client.PostAsJsonAsync(path, Charge("bank_fee", 12.5m, "fee-1"));
        using var feeRetry = await client.PostAsJsonAsync(path, Charge("bank_fee", 12.5m, "fee-1"));
        using var noIncomeAccount = await client.PostAsJsonAsync(path, Charge("interest_income", 3m, "int-1"));
        using var noExpenseAccount = await client.PostAsJsonAsync(path, Charge("interest_expense", 4m, "int-2"));
        using var configure = await client.PutAsJsonAsync("/api/v1/settings/preferences/banking", new { ledger_defaults = new { interest_income_account_code = "4951", interest_expense_account_code = "6999" } });
        using var interest = await client.PostAsJsonAsync(path, Charge("interest_income", 3m, "int-1"));
        using var unknownCode = await client.PostAsJsonAsync(path, Charge("interest_expense", 4m, "int-2"));
        var posted = (await fee.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, fee.StatusCode);
        Assert.Equal(HttpStatusCode.OK, feeRetry.StatusCode);
        Assert.Equal((("bank_fee", 12.5m, "EUR"), "Bank fee " + ChIban), ((posted.GetProperty("movement_type").GetString(), posted.GetProperty("amount").AsDecimal(), posted.GetProperty("currency").GetString()), posted.GetProperty("description").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noIncomeAccount.StatusCode);
        (await noIncomeAccount.ReadJsonAsync()).AssertErrors("movement_type");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noExpenseAccount.StatusCode);
        Assert.Equal(HttpStatusCode.OK, configure.StatusCode);
        Assert.Equal(HttpStatusCode.Created, interest.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownCode.StatusCode);
        Assert.Equal(490.5m, await BalanceAsync(client, account, "current_balance"));
        Assert.Equal(-9.5m, await factory.NetDebitAsync(bank));
        Assert.Equal(-3m, await factory.NetDebitAsync(income));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, "treasury_bank_fee"));
        Assert.Equal(1, await factory.CountEntriesAsync(world.Tenant, "treasury_interest_income"));
    }

    [Fact]
    public async Task Charge_RefusesInvalidFormsAndAccountsThatCannotBeBooked()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrMvChargeBad");
        var bank = await factory.AddLedgerAccountAsync(world.Tenant, "1061", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var account = await OpenAsync(client, "Charged", ChIban, "EUR", bank, 500m);
        var unlinked = await OpenAsync(client, "Unlinked", ItIban, "EUR");
        var closed = await OpenAsync(client, "Closed", DeIban, "EUR", bank);
        using var close = await client.PutAsJsonAsync($"{Accounts}/{closed}", new { is_active = false });

        using var empty = await client.PostAsJsonAsync($"{Accounts}/{account}/charges", new { });
        using var invalid = await client.PostAsJsonAsync($"{Accounts}/{account}/charges", new { movement_type = "transfer", amount = -1, movement_date = "soon", description = new string('d', 256), idempotency_key = new string('k', 101) });
        using var onUnlinked = await client.PostAsJsonAsync($"{Accounts}/{unlinked}/charges", Charge("bank_fee", 1m, "bad-1"));
        using var onClosed = await client.PostAsJsonAsync($"{Accounts}/{closed}/charges", Charge("bank_fee", 1m, "bad-2"));
        using var onUnknown = await client.PostAsJsonAsync($"{Accounts}/{Guid.NewGuid()}/charges", Charge("bank_fee", 1m, "bad-3"));
        using var described = await client.PostAsJsonAsync($"{Accounts}/{account}/charges", new { movement_type = "bank_fee", amount = 2m, movement_date = Today, description = "Quarterly fee", idempotency_key = "bad-4" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("movement_type", "amount", "movement_date", "idempotency_key");
        (await invalid.ReadJsonAsync()).AssertErrors("movement_type", "amount", "movement_date", "description", "idempotency_key");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onUnlinked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, onUnknown.StatusCode);
        Assert.Equal("Quarterly fee", (await described.ReadJsonAsync()).GetProperty("data").GetProperty("description").GetString());
    }

    [Fact]
    public async Task Movements_ListsTheTransfersAndChargesWithTheirFilters()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrMvList");
        var ledgerA = await factory.AddLedgerAccountAsync(world.Tenant, "1071", "asset");
        var ledgerB = await factory.AddLedgerAccountAsync(world.Tenant, "1072", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var a = await OpenAsync(client, "A", ChIban, "EUR", ledgerA, 100m);
        var b = await OpenAsync(client, "B", ItIban, "EUR", ledgerB);
        using var transfer = await client.PostAsJsonAsync(Transfers, Body(a, b, 10m, "list-1"));
        using var fee = await client.PostAsJsonAsync($"{Accounts}/{b}/charges", Charge("bank_fee", 1m, "list-2"));

        using var all = await client.GetAtAsync(Movements);
        using var transfersOnly = await client.GetAtAsync(Movements + "?movement_type=transfer");
        using var ofA = await client.GetAtAsync(Movements + $"?bank_account_id={a}");
        using var ofB = await client.GetAtAsync(Movements + $"?bank_account_id={b}");
        using var values = await client.GetAtAsync(Movements + "?grid_values=movement_type");
        using var badType = await client.GetAtAsync(Movements + "?movement_type=gift");
        using var badAccount = await client.GetAtAsync(Movements + "?bank_account_id=nope");

        Assert.Equal(["bank_fee", "transfer"], await TypesAsync(all));
        Assert.Equal(["transfer"], await TypesAsync(transfersOnly));
        Assert.Equal(["transfer"], await TypesAsync(ofA));
        Assert.Equal(["bank_fee", "transfer"], await TypesAsync(ofB));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badAccount.StatusCode);
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (transfer.StatusCode, fee.StatusCode));
    }

    private static object Body(string from, string to, decimal amount, string key) =>
        new { from_bank_account_id = from, to_bank_account_id = to, amount, transfer_date = Today, idempotency_key = key };

    private static object Charge(string type, decimal amount, string key) =>
        new { movement_type = type, amount, movement_date = Today, idempotency_key = key };

    private static async Task<string> OpenAsync(HttpClient client, string name, string iban, string currency, Guid? ledger = null, decimal openingBalance = 0m)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = name, iban, currency, gl_account_id = ledger, opening_balance = openingBalance });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<decimal> BalanceAsync(HttpClient client, string account, string field)
    {
        using var response = await client.GetAtAsync($"{Accounts}/{account}");
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty(field).AsDecimal();
    }

    private static async Task<string[]> TypesAsync(HttpResponseMessage response) =>
        [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(m => m.GetProperty("movement_type").GetString()!).Order(StringComparer.Ordinal)];
}
