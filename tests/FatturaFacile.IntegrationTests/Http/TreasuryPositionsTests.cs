// <copyright file="TreasuryPositionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The cash positions: the intraday position of the bank accounts, the liquidity buffer, and the cash of the bank accounts with the
/// cash registers.
/// </summary>
/// <param name="factory">The API host.</param>
public sealed class TreasuryPositionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/treasury/positions";
    private const string Accounts = "/api/v1/treasury/bank-accounts";

    [Fact]
    public async Task Positions_SummariseTheBankAccountsAndTheCashRegisters()
    {
        var world = await factory.SeedInvoicingWorldAsync("TrPositions");
        var ledgerB = await factory.AddLedgerAccountAsync(world.Tenant, "1201", "asset");
        var ledgerCash = await factory.AddLedgerAccountAsync(world.Tenant, "1202", "asset");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await OpenAsync(client, "Alpha", "CH9300762011623852957", "EUR", null, 100m);
        var overdrawn = await OpenAsync(client, "Beta", "IT60X0542811101000000123456", "EUR", ledgerB, 10m);
        _ = await OpenAsync(client, "Gamma", "DE89370400440532013000", "CHF", null, 50m);
        var closedId = await OpenAsync(client, "Closed", "FR1420041010050500013M02606", "EUR", null, 999m);
        using var closed = await client.PutAsJsonAsync($"{Accounts}/{closedId}", new { is_active = false });
        using var register = await client.PostAsJsonAsync("/api/v1/treasury/cash-registers", new { code = "POS-1", name = "Till", currency = "EUR", gl_account_id = ledgerCash, opening_balance = 30m });
        using var fee = await client.PostAsJsonAsync($"{Accounts}/{overdrawn}/charges", new { movement_type = "bank_fee", amount = 25m, movement_date = DateOnly.FromDateTime(DateTime.UtcNow).Day(), idempotency_key = "pos-fee" });

        // The company is echoed as sent; the tenant context only accepts an identifier
        var company = Guid.CreateVersion7().ToString();
        using var intraday = await client.GetAtAsync(Root + "/intraday?company_id=" + company);
        using var swiss = await client.GetAtAsync(Root + "/intraday?currency=chf");
        using var buffer = await client.GetAtAsync(Root + "/buffer");
        using var cash = await client.GetAtAsync(Root + "/cash");
        var day = (await intraday.ReadJsonAsync()).GetProperty("data");
        var francs = (await swiss.ReadJsonAsync()).GetProperty("data");
        var usable = (await buffer.ReadJsonAsync()).GetProperty("data");
        var position = (await cash.ReadJsonAsync()).GetProperty("data");
        var euro = day.GetProperty("positions_by_currency").EnumerateArray().Single(p => string.Equals(p.GetProperty("currency").GetString(), "EUR", StringComparison.Ordinal));

        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.Created, HttpStatusCode.Created), (closed.StatusCode, register.StatusCode, fee.StatusCode));
        Assert.Equal(("EUR", company, 85m, 85m), (day.GetProperty("base_currency").GetString(), day.GetProperty("company_id").GetString(), day.GetProperty("total_ledger_balance_base").AsDecimal(), day.GetProperty("total_available_balance_base").AsDecimal()));
        Assert.Equal((2, 85m), (euro.GetProperty("account_count").GetInt32(), euro.GetProperty("ledger_balance").AsDecimal()));
        Assert.Equal(["Alpha", "Beta"], [.. euro.GetProperty("accounts").EnumerateArray().Select(a => a.GetProperty("bank_name").GetString()!)]);
        Assert.Equal(2, day.GetProperty("positions_by_currency").GetArrayLength());
        Assert.Equal((1, 0m), (francs.GetProperty("positions_by_currency").GetArrayLength(), francs.GetProperty("total_ledger_balance_base").AsDecimal()));
        Assert.Equal((150m, 150m, 0m, 15m, "EUR"), (usable.GetProperty("total_cash").AsDecimal(), usable.GetProperty("available_cash").AsDecimal(), usable.GetProperty("blocked_cash").AsDecimal(), usable.GetProperty("overdraft_utilized").AsDecimal(), usable.GetProperty("currency").GetString()));
        Assert.Equal(3, position.GetProperty("bank_accounts").GetArrayLength());
        Assert.Equal("POS-1", position.GetProperty("cash_registers").EnumerateArray().Single().GetProperty("code").GetString());
        var totals = position.GetProperty("totals").EnumerateArray().ToDictionary(t => t.GetProperty("currency").GetString()!, t => (t.GetProperty("bank").AsDecimal(), t.GetProperty("cash").AsDecimal(), t.GetProperty("total").AsDecimal()));
        Assert.Equal((85m, 30m, 115m), totals["EUR"]);
        Assert.Equal((50m, 0m, 50m), totals["CHF"]);
    }

    [Fact]
    public async Task Positions_AreEmptyWithoutAccounts_AndTheModuleGuardsThem()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("TrPositionsEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedTreasuryEmail);

        using var intraday = await client.GetAtAsync(Root + "/intraday");
        using var buffer = await client.GetAtAsync(Root + "/buffer");
        using var cash = await client.GetAtAsync(Root + "/cash");
        using var deniedCash = await denied.GetAtAsync(Root + "/cash");
        var day = (await intraday.ReadJsonAsync()).GetProperty("data");
        var usable = (await buffer.ReadJsonAsync()).GetProperty("data");

        Assert.Equal((0, 0m), (day.GetProperty("positions_by_currency").GetArrayLength(), day.GetProperty("total_ledger_balance_base").AsDecimal()));
        Assert.Equal((0m, 0m), (usable.GetProperty("total_cash").AsDecimal(), usable.GetProperty("available_cash").AsDecimal()));
        Assert.Equal(0, (await cash.ReadJsonAsync()).GetProperty("data").GetProperty("totals").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, deniedCash.StatusCode);
    }

    private static async Task<string> OpenAsync(HttpClient client, string name, string iban, string currency, Guid? ledger, decimal opening)
    {
        using var response = await client.PostAsJsonAsync(Accounts, new { bank_name = name, iban, currency, gl_account_id = ledger, opening_balance = opening });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
