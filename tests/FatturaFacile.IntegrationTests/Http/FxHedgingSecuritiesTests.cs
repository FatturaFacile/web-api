// <copyright file="FxHedgingSecuritiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The securities portfolio: positions, ledger, overview and revaluation.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingSecuritiesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/securities";
    private const string Holdings = Root + "/holdings";

    [Fact]
    public async Task Holding_IsRegistered_Shown_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxHolding");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody());
        var holding = (await created.ReadJsonAsync()).GetProperty("data");
        using var other = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "US0378331005"), ("security_name", "Apple equity"), ("asset_class", "equity"), ("currency", "USD"), ("coupon_rate", null), ("coupon_frequency", null), ("maturity_date", null)));
        using var shown = await reader.GetAtAsync($"{Holdings}/{holding.Id()}");
        using var missing = await reader.GetAtAsync($"{Holdings}/{Guid.NewGuid()}");
        using var denied = await member.GetAtAsync($"{Holdings}/{holding.Id()}");
        using var all = await reader.GetAtAsync(Holdings);
        using var byClass = await reader.GetAtAsync(Holdings + "?asset_class=equity");
        using var byName = await reader.GetAtAsync(Holdings + "?search=nestle");
        using var byIsin = await reader.GetAtAsync(Holdings + "?search=us0378");
        using var byCurrency = await reader.GetAtAsync(Holdings + "?currency=usd");
        using var closed = await reader.GetAtAsync(Holdings + "?status=closed");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("CH0038863350", "EUR", "time_deposit", "open", "at_maturity"), (Text(holding, "isin_code"), Text(holding, "currency"), Text(holding, "asset_class"), Text(holding, "status"), Text(holding, "coupon_frequency")));
        Assert.Equal((0m, 0m, 0m, 0m, 3.65m), (holding.GetProperty("quantity_nominal").AsDecimal(), holding.GetProperty("average_purchase_price").AsDecimal(), holding.GetProperty("unrealized_pnl").AsDecimal(), holding.GetProperty("accrued_coupon_rateo").AsDecimal(), holding.GetProperty("coupon_rate").AsDecimal()));
        Assert.Equal(("2030-01-01", "2031-01-01", JsonValueKind.Null), (Text(holding, "purchase_date"), Text(holding, "maturity_date"), holding.GetProperty("company_id").ValueKind));
        var equity = (await other.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("none", JsonValueKind.Null), (Text(equity, "coupon_frequency"), equity.GetProperty("coupon_rate").ValueKind));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(holding.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("fx_hedging_holding_not_found", (await missing.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(2, await TotalAsync(all));
        Assert.Equal(1, await TotalAsync(byClass));
        Assert.Equal(1, await TotalAsync(byName));
        Assert.Equal(1, await TotalAsync(byIsin));
        Assert.Equal(1, await TotalAsync(byCurrency));
        Assert.Equal(0, await TotalAsync(closed));
    }

    [Fact]
    public async Task Holding_IsRefused_WhenTheFormIsWrong_OrTheIsinOrTheReferencesAreNot()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxHoldingRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Holdings, new { });
        using var invalid = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "SHORT"), ("security_name", new string('n', 161)), ("currency", "EU"), ("asset_class", "gold"), ("coupon_rate", 101m), ("coupon_frequency", "weekly"), ("purchase_date", "2030-06-01"), ("maturity_date", "2030-05-01")));
        using var wrongTypes = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("coupon_rate", "high"), ("purchase_date", "01/01/2030"), ("company_id", "nope"), ("custody_bank_account_id", 5)));
        using var badCheckDigit = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "US0378331006")));
        using var unknownCompany = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("company_id", Guid.NewGuid())));
        using var unknownAccount = await client.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody(("custody_bank_account_id", Guid.NewGuid())));
        using var readerWrites = await reader.PostAsJsonAsync(Holdings, FxHedgingTestSupport.HoldingBody());

        (await empty.ReadJsonAsync()).AssertErrors("isin_code", "security_name", "currency", "asset_class");
        (await invalid.ReadJsonAsync()).AssertErrors("isin_code", "security_name", "currency", "asset_class", "coupon_rate", "coupon_frequency", "maturity_date");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("coupon_rate", "purchase_date", "company_id", "custody_bank_account_id");
        await AssertRule(badCheckDigit, HttpStatusCode.UnprocessableEntity, "fx_hedging_isin_invalid");
        await AssertRule(unknownCompany, HttpStatusCode.NotFound, "fx_hedging_company_not_found");
        await AssertRule(unknownAccount, HttpStatusCode.NotFound, "fx_hedging_bank_account_not_found");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Holding_IsChanged_KeepingWhatIsNotSent()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxHoldingUpdate");
        var company = await factory.AddFxCompanyAsync(world.Tenant, "FXH");
        var account = await factory.AddFxBankAccountAsync(world.Tenant, "DE89370400440532013000", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody())).Id();
        var path = $"{Holdings}/{id}";

        using var renamed = await client.PutAsJsonAsync(path, new { security_name = "Renamed", coupon_rate = 5m, issuer_name = (string?)null });
        using var linked = await client.PutAsJsonAsync(path, new { company_id = company, custody_bank_account_id = account, isin_code = " de0001102580 ", currency = "chf" });
        using var untouched = await client.PutAsJsonAsync(path, new { });
        using var blanked = await client.PutAsJsonAsync(path, new { security_name = (string?)null });
        using var badIsin = await client.PutAsJsonAsync(path, new { isin_code = "US0378331006" });
        using var badDates = await client.PutAsJsonAsync(path, new { maturity_date = "2029-01-01" });
        using var unknownAccount = await client.PutAsJsonAsync(path, new { custody_bank_account_id = Guid.NewGuid() });
        using var missing = await client.PutAsJsonAsync($"{Holdings}/{Guid.NewGuid()}", new { security_name = "x" });
        using var readerWrites = await reader.PutAsJsonAsync(path, new { security_name = "x" });

        var first = (await renamed.ReadJsonAsync()).GetProperty("data");
        var second = (await linked.ReadJsonAsync()).GetProperty("data");
        var last = (await untouched.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, renamed.StatusCode);
        Assert.Equal(("Renamed", 5m, JsonValueKind.Null, "CH0038863350"), (Text(first, "security_name"), first.GetProperty("coupon_rate").AsDecimal(), first.GetProperty("issuer_name").ValueKind, Text(first, "isin_code")));
        Assert.Equal(("DE0001102580", "CHF", company.ToString(), account.ToString()), (Text(second, "isin_code"), Text(second, "currency"), Text(second, "company_id"), Text(second, "custody_bank_account_id")));
        Assert.Equal(("Renamed", "DE0001102580", "CHF"), (Text(last, "security_name"), Text(last, "isin_code"), Text(last, "currency")));
        (await blanked.ReadJsonAsync()).AssertErrors("security_name");
        await AssertRule(badIsin, HttpStatusCode.UnprocessableEntity, "fx_hedging_isin_invalid");
        (await badDates.ReadJsonAsync()).AssertErrors("maturity_date");
        await AssertRule(unknownAccount, HttpStatusCode.NotFound, "fx_hedging_bank_account_not_found");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Ledger_BooksPurchases_Sales_Coupons_AndTheRedemption()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLedger");
        await factory.SetTenantAsync(world.Tenant, "IT", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var id = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("asset_class", "government_bond"), ("coupon_rate", 4m), ("coupon_frequency", "annual"), ("purchase_date", "2030-01-01"), ("maturity_date", "2032-01-01")))).Id();
        var path = $"{Holdings}/{id}/transactions";

        using var firstBuy = await client.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 100_000m, price = 99m, fees = 10m });
        using var secondBuy = await client.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "2030-07-02", quantity = 50_000m, price = 102m, accrued_interest = 500m });
        using var valuation = await client.PostAsJsonAsync(path, new { transaction_type = "year_end_valuation", trade_date = "2030-07-02", price = 101m });
        using var sale = await client.PostAsJsonAsync(path, new { transaction_type = "sell", trade_date = "2030-07-03", quantity = 50_000m, price = 103m, fees = 5m, accrued_interest = 100m });
        using var coupon = await client.PostAsJsonAsync(path, new { transaction_type = "coupon_receipt", trade_date = "2031-01-01", amount = 4_000m });
        using var withheld = await client.PostAsJsonAsync(path, new { transaction_type = "coupon_receipt", trade_date = "2031-01-02", amount = 1_000m, withholding_tax = 7m, fees = 3m });
        using var redemption = await client.PostAsJsonAsync(path, new { transaction_type = "maturity_redemption", trade_date = "2032-01-01" });
        using var ledger = await reader.GetAtAsync(path);
        using var current = await reader.GetAtAsync($"{Holdings}/{id}");

        var buy = (await firstBuy.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, firstBuy.StatusCode);
        Assert.Equal((100_000m, 99m, 99_000m, -99_010m, 0m), (Num(buy.GetProperty("transaction"), "quantity"), Num(buy.GetProperty("transaction"), "price"), Num(buy.GetProperty("transaction"), "gross_amount"), Num(buy.GetProperty("transaction"), "net_amount"), Num(buy.GetProperty("holding"), "unrealized_pnl")));
        Assert.Equal(("buy", "2030-01-01", "2030-01-01"), (Text(buy.GetProperty("transaction"), "transaction_type"), Text(buy.GetProperty("holding"), "price_date"), Text(buy.GetProperty("holding"), "purchase_date")));
        var second = (await secondBuy.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((100m, 150_000m, 102m, -51_500m, 3_000m, 2_991.78m), (Num(second.GetProperty("holding"), "average_purchase_price"), Num(second.GetProperty("holding"), "quantity_nominal"), Num(second.GetProperty("holding"), "current_market_price"), Num(second.GetProperty("transaction"), "net_amount"), Num(second.GetProperty("holding"), "unrealized_pnl"), Num(second.GetProperty("holding"), "accrued_coupon_rateo")));
        var value = (await valuation.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((151_500m, 0m, 1_500m), (Num(value.GetProperty("transaction"), "gross_amount"), Num(value.GetProperty("transaction"), "net_amount"), Num(value.GetProperty("holding"), "unrealized_pnl")));
        var sold = (await sale.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((51_500m, 51_595m, 1_495m, 1_495m, 100m, 100_000m), (Num(sold.GetProperty("transaction"), "gross_amount"), Num(sold.GetProperty("transaction"), "net_amount"), Num(sold.GetProperty("transaction"), "realized_pnl"), Num(sold.GetProperty("holding"), "realized_pnl"), Num(sold.GetProperty("holding"), "income_received"), Num(sold.GetProperty("holding"), "quantity_nominal")));
        var income = (await coupon.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((4_000m, 500m, 3_500m, 4_100m), (Num(income.GetProperty("transaction"), "gross_amount"), Num(income.GetProperty("transaction"), "withholding_tax"), Num(income.GetProperty("transaction"), "net_amount"), Num(income.GetProperty("holding"), "income_received")));
        var explicitTax = (await withheld.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((7m, 990m), (Num(explicitTax.GetProperty("transaction"), "withholding_tax"), Num(explicitTax.GetProperty("transaction"), "net_amount")));
        var closed = (await redemption.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((100_000m, 100m, 100_000m, 100_000m, 0m, "closed"), (Num(closed.GetProperty("transaction"), "quantity"), Num(closed.GetProperty("transaction"), "price"), Num(closed.GetProperty("transaction"), "gross_amount"), Num(closed.GetProperty("transaction"), "net_amount"), Num(closed.GetProperty("holding"), "quantity_nominal"), Text(closed.GetProperty("holding"), "status")));
        Assert.Equal((0m, 1_495m, 0m), (Num(closed.GetProperty("transaction"), "realized_pnl"), Num(closed.GetProperty("holding"), "realized_pnl"), Num(closed.GetProperty("holding"), "accrued_coupon_rateo")));

        var rows = (await ledger.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, ledger.StatusCode);
        Assert.Equal(7, rows.Count);
        Assert.Equal("maturity_redemption", Text(rows[0], "transaction_type"));
        Assert.Equal("buy", Text(rows[^1], "transaction_type"));
        Assert.Equal("closed", Text((await current.ReadJsonAsync()).GetProperty("data"), "status"));
    }

    [Fact]
    public async Task Ledger_WithholdsTheSwissTaxOnAFreshCoupon_AndReopensAClosedPositionOnAPurchase()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLedgerSwiss");
        await factory.SetTenantAsync(world.Tenant, "CH", "CHF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("asset_class", "corporate_bond"), ("coupon_frequency", "annual")))).Id();
        var path = $"{Holdings}/{id}/transactions";
        _ = await client.CreateAsync(path, new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 1_000m, price = 100m });

        using var coupon = await client.PostAsJsonAsync(path, new { transaction_type = "coupon_receipt", trade_date = "2030-06-01", amount = 1_000m });
        using var sale = await client.PostAsJsonAsync(path, new { transaction_type = "sell", trade_date = "2030-06-02", quantity = 1_000m, price = 100m });
        using var closedCoupon = await client.PostAsJsonAsync(path, new { transaction_type = "coupon_receipt", trade_date = "2030-06-03", amount = 10m });
        using var oversell = await client.PostAsJsonAsync(path, new { transaction_type = "sell", trade_date = "2030-06-03", quantity = 1m, price = 100m });
        using var reopened = await client.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "2030-06-04", quantity = 10m, price = 100m });

        var tax = (await coupon.ReadJsonAsync()).GetProperty("data").GetProperty("transaction");
        Assert.Equal((350m, 650m), (Num(tax, "withholding_tax"), Num(tax, "net_amount")));
        Assert.Equal(HttpStatusCode.Created, sale.StatusCode);
        await AssertRule(closedCoupon, HttpStatusCode.UnprocessableEntity, "fx_hedging_holding_closed");
        await AssertRule(oversell, HttpStatusCode.UnprocessableEntity, "fx_hedging_quantity_exceeds_holding");
        Assert.Equal("open", Text((await reopened.ReadJsonAsync()).GetProperty("data").GetProperty("holding"), "status"));
    }

    [Fact]
    public async Task Ledger_IsRefused_WhenTheMovementIsIncomplete_OrTheAmountsAreWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxLedgerRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var id = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("asset_class", "equity"), ("isin_code", "US0378331005")))).Id();
        var path = $"{Holdings}/{id}/transactions";
        _ = await client.CreateAsync(path, new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 10m, price = 5m });

        using var empty = await client.PostAsJsonAsync(path, new { });
        using var noQuantity = await client.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "2030-01-01" });
        using var noPriceForValuation = await client.PostAsJsonAsync(path, new { transaction_type = "year_end_valuation", trade_date = "2030-01-01" });
        using var noAmount = await client.PostAsJsonAsync(path, new { transaction_type = "coupon_receipt", trade_date = "2030-01-01" });
        using var negative = await client.PostAsJsonAsync(path, new { transaction_type = "sell", trade_date = "2030-01-01", quantity = 0m, price = -1m, fees = -1m, accrued_interest = -1m, withholding_tax = -1m, notes = new string('n', 256) });
        using var wrongTypes = await client.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "soon", quantity = "many" });
        using var unknownType = await client.PostAsJsonAsync(path, new { transaction_type = "gift", trade_date = "2030-01-01" });
        using var redemptionWithoutPrice = await client.PostAsJsonAsync(path, new { transaction_type = "maturity_redemption", trade_date = "2030-02-01" });
        using var redemptionTooMuch = await client.PostAsJsonAsync(path, new { transaction_type = "maturity_redemption", trade_date = "2030-02-01", quantity = 11m, price = 5m });
        using var redemption = await client.PostAsJsonAsync(path, new { transaction_type = "maturity_redemption", trade_date = "2030-02-01", quantity = 4m, price = 6m, fees = 1m });
        using var unknownHolding = await client.PostAsJsonAsync($"{Holdings}/{Guid.NewGuid()}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 1m, price = 1m });
        using var readerWrites = await reader.PostAsJsonAsync(path, new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 1m, price = 1m });
        using var memberReads = await member.GetAtAsync(path);
        using var unknownLedger = await reader.GetAtAsync($"{Holdings}/{Guid.NewGuid()}/transactions");

        (await empty.ReadJsonAsync()).AssertErrors("transaction_type", "trade_date");
        (await noQuantity.ReadJsonAsync()).AssertErrors("quantity", "price");
        (await noPriceForValuation.ReadJsonAsync()).AssertErrors("price");
        (await noAmount.ReadJsonAsync()).AssertErrors("amount");
        (await negative.ReadJsonAsync()).AssertErrors("quantity", "price", "fees", "accrued_interest", "withholding_tax", "notes");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("trade_date", "quantity");
        (await unknownType.ReadJsonAsync()).AssertErrors("transaction_type");
        await AssertRule(redemptionWithoutPrice, HttpStatusCode.UnprocessableEntity, "fx_hedging_price_required");
        await AssertRule(redemptionTooMuch, HttpStatusCode.UnprocessableEntity, "fx_hedging_quantity_exceeds_holding");
        var redeemed = (await redemption.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((24m, 23m, 3m, 6m), (Num(redeemed.GetProperty("transaction"), "gross_amount"), Num(redeemed.GetProperty("transaction"), "net_amount"), Num(redeemed.GetProperty("transaction"), "realized_pnl"), Num(redeemed.GetProperty("holding"), "quantity_nominal")));
        Assert.Equal(HttpStatusCode.NotFound, unknownHolding.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLedger.StatusCode);
    }

    [Fact]
    public async Task Overview_SumsThePortfolio_InTheReportingCurrency_AndListsTheCurrenciesWithoutARate()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxOverview");
        await factory.SetTenantAsync(world.Tenant, "CH", "CHF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var rate = await client.PostAsJsonAsync(FxHedgingTestSupport.Root + "/market-rates", new { rate_date = "2030-01-01", base_currency = "EUR", quote_currency = "CHF", rate = 0.93m });
        var deposit = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody())).Id();
        var swiss = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "CH0012005267"), ("security_name", "Novartis"), ("asset_class", "equity"), ("currency", "CHF"), ("coupon_rate", null), ("coupon_frequency", null), ("maturity_date", null)))).Id();
        var swedish = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "US5949181045"), ("security_name", "Swedish equity"), ("asset_class", "equity"), ("currency", "SEK"), ("coupon_rate", null), ("coupon_frequency", null), ("maturity_date", null)))).Id();
        _ = await client.CreateAsync($"{Holdings}/{deposit}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 100_000m, price = 100m });
        _ = await client.CreateAsync($"{Holdings}/{swiss}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 10m, price = 50m });
        _ = await client.CreateAsync($"{Holdings}/{swedish}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 2m, price = 10m });

        using var refreshed = await client.PostAsJsonAsync(Root + "/revalue", new { as_of = "2030-01-11" });
        using var overview = await reader.GetAtAsync(Root + "/overview?as_of=2030-01-11");
        using var invalidDate = await reader.GetAtAsync(Root + "/overview?as_of=soon");
        using var denied = await member.GetAtAsync(Root + "/overview");

        var data = (await overview.ReadJsonAsync()).GetProperty("data");
        var totals = data.GetProperty("totals");
        Assert.Equal(HttpStatusCode.Created, rate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, overview.StatusCode);
        Assert.Equal(("2030-01-11", "CHF", 3), (Text(data, "as_of"), Text(data, "reporting_currency"), data.GetProperty("positions").GetInt32()));
        Assert.Equal((93_500m, 93m, 93_593m, 3_394.5m, 3.6306m), (Num(totals, "market_value"), Num(totals, "accrued_rateo"), Num(totals, "total_value"), Num(totals, "annual_income"), Num(totals, "yield_percent")));
        var euro = data.GetProperty("by_currency").GetProperty("EUR");
        Assert.Equal((1, 100_000m, 100m, 100_000m, 3_650m, 3.65m), (euro.GetProperty("positions").GetInt32(), Num(euro, "market_value"), Num(euro, "accrued_rateo"), Num(euro, "cost"), Num(euro, "annual_income"), Num(euro, "yield_percent")));
        Assert.Equal(3, data.GetProperty("by_currency").EnumerateObject().Count());
        var equity = data.GetProperty("by_asset_class").GetProperty("equity");
        Assert.Equal((1, 500m), (equity.GetProperty("positions").GetInt32(), Num(equity, "market_value")));
        Assert.Equal(["SEK"], data.GetProperty("currencies_without_rate").EnumerateArray().Select(v => v.GetString()!).ToList());
        (await invalidDate.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Revalue_SetsThePrices_AndRecordsTheYearEnd_ButRefusesAPriceForAPositionThatIsNotOpen()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRevalue");
        await factory.SetTenantAsync(world.Tenant, "IT", "EUR");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var deposit = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody())).Id();
        var equity = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "US0378331005"), ("asset_class", "equity"), ("coupon_rate", null), ("coupon_frequency", null), ("maturity_date", null)))).Id();
        var closed = (await client.CreateAsync(Holdings, FxHedgingTestSupport.HoldingBody(("isin_code", "IT0003128367"), ("asset_class", "equity"), ("coupon_rate", null), ("coupon_frequency", null), ("maturity_date", null)))).Id();
        _ = await client.CreateAsync($"{Holdings}/{deposit}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 100_000m, price = 100m });
        _ = await client.CreateAsync($"{Holdings}/{equity}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 10m, price = 5m });
        _ = await client.CreateAsync($"{Holdings}/{closed}/transactions", new { transaction_type = "buy", trade_date = "2030-01-01", quantity = 1m, price = 5m });
        _ = await client.CreateAsync($"{Holdings}/{closed}/transactions", new { transaction_type = "sell", trade_date = "2030-01-02", quantity = 1m, price = 5m });

        using var prices = await client.PostAsJsonAsync(Root + "/revalue", new { as_of = "2030-01-11", prices = new Dictionary<string, decimal> { [deposit] = 101.5m, [equity] = 6m } });
        using var refresh = await client.PostAsJsonAsync(Root + "/revalue", new { as_of = "2030-01-21" });
        using var unknown = await client.PostAsJsonAsync(Root + "/revalue", new { prices = new Dictionary<string, decimal> { [closed] = 1m, [Guid.NewGuid().ToString()] = 1m } });
        using var yearEnd = await client.PostAsJsonAsync(Root + "/revalue", new { as_of = "2030-12-31", record_year_end = true, prices = new Dictionary<string, decimal> { [equity] = 7m } });
        using var invalid = await client.PostAsJsonAsync(Root + "/revalue", new { as_of = "soon", record_year_end = "yes", prices = new Dictionary<string, decimal> { [deposit] = -1m } });
        using var readerWrites = await reader.PostAsJsonAsync(Root + "/revalue", new { });
        using var depositLedger = await reader.GetAtAsync($"{Holdings}/{deposit}/transactions");
        using var depositNow = await reader.GetAtAsync($"{Holdings}/{deposit}");
        using var equityNow = await reader.GetAtAsync($"{Holdings}/{equity}");

        var first = (await prices.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, prices.StatusCode);
        Assert.Equal((2, 2, 101_560m), (first.GetProperty("revalued").GetInt32(), first.GetProperty("positions").GetInt32(), Num(first.GetProperty("totals"), "market_value")));
        Assert.Equal(HttpStatusCode.OK, refresh.StatusCode);
        Assert.Equal(2, (await refresh.ReadJsonAsync()).GetProperty("data").GetProperty("revalued").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("fx_hedging_holdings_not_found", (await unknown.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, yearEnd.StatusCode);
        var rows = (await depositLedger.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        Assert.Equal(("year_end_valuation", "year_end_valuation", 101.5m), (Text(rows[0], "transaction_type"), Text(rows[0], "notes"), Num(rows[0], "price")));
        Assert.Equal((101.5m, 1_500m), (Num((await depositNow.ReadJsonAsync()).GetProperty("data"), "current_market_price"), Num((await depositNow.ReadJsonAsync()).GetProperty("data"), "unrealized_pnl")));
        Assert.Equal((7m, "2030-12-31"), (Num((await equityNow.ReadJsonAsync()).GetProperty("data"), "current_market_price"), Text((await equityNow.ReadJsonAsync()).GetProperty("data"), "price_date")));
        (await invalid.ReadJsonAsync()).AssertErrors("as_of", "record_year_end", "prices." + deposit);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Holding_IsRegisteredOnce_WhenTheRequestIsRepeatedWithTheSameKey()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxHoldingIdempotent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString();

        using var first = await client.PostIdempotentAsync(Holdings, FxHedgingTestSupport.HoldingBody(), key);
        using var replay = await client.PostIdempotentAsync(Holdings, FxHedgingTestSupport.HoldingBody(), key);
        using var listed = await client.GetAtAsync(Holdings);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(1, await TotalAsync(listed));
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static decimal Num(JsonElement row, string name) => row.GetProperty(name).AsDecimal();

    private static async Task<int> TotalAsync(HttpResponseMessage response) => (await response.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32();

    private static async Task AssertRule(HttpResponseMessage response, HttpStatusCode status, string code)
    {
        Assert.Equal(status, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
