// <copyright file="FxHedgingContractsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The FX derivative contracts: creation, terms, listing and lifecycle.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingContractsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root + "/contracts";

    [Fact]
    public async Task Contract_IsCreated_WithAGeneratedCode_AndShown()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxCreate");
        await factory.SetTenantAsync(world.Tenant, "CH", "CHF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody());
        using var second = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody());
        await factory.SetTenantAsync(world.Tenant, "IT", "EUR");
        using var italian = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody());
        var contract = (await created.ReadJsonAsync()).GetProperty("data");
        var italianData = (await italian.ReadJsonAsync()).GetProperty("data");
        using var shown = await reader.GetAtAsync($"{Root}/{contract.Id()}");
        using var missing = await reader.GetAtAsync($"{Root}/{Guid.NewGuid()}");
        using var denied = await member.GetAtAsync($"{Root}/{contract.Id()}");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.StartsWith("FXH-" + DateTime.UtcNow.Year.ToString(CultureInfo.InvariantCulture) + "-0001", Text(contract, "contract_code"), StringComparison.Ordinal);
        Assert.EndsWith("-0002", Text((await second.ReadJsonAsync()).GetProperty("data"), "contract_code"), StringComparison.Ordinal);
        Assert.Equal(("draft", "CH", "CHF", "fx_forward_outright", "cash_flow_hedge"), (Text(contract, "status"), Text(contract, "jurisdiction"), Text(contract, "reporting_currency"), Text(contract, "instrument_type"), Text(contract, "hedge_purpose")));
        Assert.Equal((100_000m, 0.932m, 0.93m, 0.002m), (contract.GetProperty("notional_amount").AsDecimal(), contract.GetProperty("forward_strike_rate").AsDecimal(), contract.GetProperty("spot_rate_at_inception").AsDecimal(), contract.GetProperty("swap_points").AsDecimal()));
        Assert.Equal(("EUR", "CHF", "2030-01-10", "2030-01-12", "2030-04-10"), (Text(contract, "buy_currency"), Text(contract, "sell_currency"), Text(contract, "trade_date"), Text(contract, "value_date"), Text(contract, "maturity_date")));
        Assert.Equal((0m, 0m, 100_000m, 0m), (contract.GetProperty("allocated_notional").AsDecimal(), contract.GetProperty("allocated_percentage").AsDecimal(), contract.GetProperty("remaining_notional").AsDecimal(), contract.GetProperty("mark_to_market_fair_value").AsDecimal()));
        Assert.Equal(JsonValueKind.Null, contract.GetProperty("last_mtm_valuation_date").ValueKind);
        Assert.Equal(("IT", "EUR"), (Text(italianData, "jurisdiction"), Text(italianData, "reporting_currency")));
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(contract.Id(), (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Contract_IsRefused_WhenTheCodeIsTaken_OrTheCompanyUnknown_OrTheJurisdictionUnsupported()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxCreateRefused");
        var company = await factory.AddFxCompanyAsync(world.Tenant, "FXC");
        var foreignCompany = await factory.AddFxCompanyAsync(world.Foreign, "FXF");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var coded = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-A")));
        using var taken = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-A")));
        using var withCompany = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("company_id", company)));
        using var unknownCompany = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("company_id", Guid.NewGuid())));
        using var otherCompany = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("company_id", foreignCompany)));
        await factory.SetTenantAsync(world.Tenant, "FR", "EUR");
        using var unsupported = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody());

        Assert.Equal(HttpStatusCode.Created, coded.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, taken.StatusCode);
        Assert.Equal("fx_hedging_contract_code_taken", (await taken.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, withCompany.StatusCode);
        Assert.Equal(company.ToString(), Text((await withCompany.ReadJsonAsync()).GetProperty("data"), "company_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknownCompany.StatusCode);
        Assert.Equal("fx_hedging_company_not_found", (await unknownCompany.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unsupported.StatusCode);
        Assert.Equal("fx_hedging_unsupported_jurisdiction", (await unsupported.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Contract_FollowsTheRulesOfItsInstrument()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxInstrument");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var collar = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("instrument_type", "fx_option_collar"), ("option_cap_rate", 1.0m), ("option_floor_rate", 0.9m), ("spot_rate_at_inception", null), ("swap_points", null)));
        using var collarWithoutCap = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("instrument_type", "fx_option_collar"), ("option_floor_rate", 0.9m)));
        using var invertedCollar = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("instrument_type", "fx_option_collar"), ("option_cap_rate", 0.8m), ("option_floor_rate", 0.9m)));
        using var swap = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("instrument_type", "fx_swap")));
        using var swapWithoutSpot = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("instrument_type", "fx_swap"), ("spot_rate_at_inception", null), ("forward_strike_rate", 0.9m)));
        using var noRate = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("spot_rate_at_inception", null)));
        using var forwardWithBounds = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("option_cap_rate", 1.0m), ("option_floor_rate", 0.9m), ("forward_strike_rate", 0.95m)));
        using var sameCurrency = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("buy_currency", "chf"), ("sell_currency", "CHF")));

        var collarData = (await collar.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, collar.StatusCode);
        Assert.Equal((0.95m, 1.0m, 0.9m), (collarData.GetProperty("forward_strike_rate").AsDecimal(), collarData.GetProperty("option_cap_rate").AsDecimal(), collarData.GetProperty("option_floor_rate").AsDecimal()));
        await AssertRule(collarWithoutCap, "fx_hedging_collar_bounds_invalid");
        await AssertRule(invertedCollar, "fx_hedging_collar_bounds_invalid");
        Assert.Equal(HttpStatusCode.Created, swap.StatusCode);
        await AssertRule(swapWithoutSpot, "fx_hedging_swap_needs_spot");
        await AssertRule(noRate, "fx_hedging_strike_required");
        var forward = (await forwardWithBounds.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0.95m, JsonValueKind.Null, JsonValueKind.Null), (forward.GetProperty("forward_strike_rate").AsDecimal(), forward.GetProperty("option_cap_rate").ValueKind, forward.GetProperty("option_floor_rate").ValueKind));
        await AssertRule(sameCurrency, "fx_hedging_currencies_must_differ");
    }

    [Fact]
    public async Task Contract_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var invalid = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", new string('c', 41)), ("instrument_type", "future"), ("hedge_purpose", "other"), ("buy_currency", "E"), ("notional_amount", 0m), ("forward_strike_rate", 0m), ("value_date", "2029-12-01"), ("maturity_date", "2029-11-01"), ("hedge_documentation", new string('d', 5001))));
        using var wrongTypes = await client.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody(("notional_amount", "much"), ("trade_date", "10/01/2030"), ("company_id", "nope"), ("bank_counterparty_id", 5), ("swap_points", true)));
        using var readerWrites = await reader.PostAsJsonAsync(Root, FxHedgingTestSupport.ContractBody());

        (await empty.ReadJsonAsync()).AssertErrors("instrument_type", "hedge_purpose", "buy_currency", "sell_currency", "notional_amount", "trade_date", "value_date", "maturity_date");
        (await invalid.ReadJsonAsync()).AssertErrors("contract_code", "instrument_type", "hedge_purpose", "buy_currency", "notional_amount", "forward_strike_rate", "value_date", "maturity_date", "hedge_documentation");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("notional_amount", "trade_date", "company_id", "bank_counterparty_id", "swap_points");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Contract_IsChanged_WhileItIsADraft()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxUpdate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var one = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-ONE")))).Id();
        var two = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-TWO")))).Id();
        var path = $"{Root}/{one}";

        using var amount = await client.PutAsJsonAsync(path, new { notional_amount = 250_000m, hedged_item_description = "New invoice", bank_counterparty_name = "Bank AG" });
        using var collar = await client.PutAsJsonAsync(path, new { instrument_type = "fx_option_collar", option_cap_rate = 1.0m, option_floor_rate = 0.9m, forward_strike_rate = (decimal?)null });
        using var untouched = await client.PutAsJsonAsync(path, new { });
        using var ownCode = await client.PutAsJsonAsync(path, new { contract_code = "FXH-ONE" });
        using var newCode = await client.PutAsJsonAsync(path, new { contract_code = "FXH-NEW" });
        using var takenCode = await client.PutAsJsonAsync(path, new { contract_code = "FXH-TWO" });
        using var sameCurrency = await client.PutAsJsonAsync(path, new { sell_currency = "EUR" });
        using var lateTrade = await client.PutAsJsonAsync(path, new { trade_date = "2030-02-01" });
        using var blanked = await client.PutAsJsonAsync(path, new { notional_amount = (decimal?)null });
        using var missing = await client.PutAsJsonAsync($"{Root}/{Guid.NewGuid()}", new { notional_amount = 1m });
        using var readerWrites = await reader.PutAsJsonAsync(path, new { notional_amount = 1m });

        var changed = (await amount.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, amount.StatusCode);
        Assert.Equal((250_000m, 0.932m, "New invoice", "Bank AG", "FXH-ONE"), (changed.GetProperty("notional_amount").AsDecimal(), changed.GetProperty("forward_strike_rate").AsDecimal(), Text(changed, "hedged_item_description"), Text(changed, "bank_counterparty_name"), Text(changed, "contract_code")));
        var collarData = (await collar.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((0.95m, 1.0m, 0.9m, "fx_option_collar"), (collarData.GetProperty("forward_strike_rate").AsDecimal(), collarData.GetProperty("option_cap_rate").AsDecimal(), collarData.GetProperty("option_floor_rate").AsDecimal(), Text(collarData, "instrument_type")));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.OK, ownCode.StatusCode);
        Assert.Equal("FXH-NEW", Text((await newCode.ReadJsonAsync()).GetProperty("data"), "contract_code"));
        Assert.Equal(HttpStatusCode.Conflict, takenCode.StatusCode);
        await AssertRule(sameCurrency, "fx_hedging_currencies_must_differ");
        await AssertRule(lateTrade, "fx_hedging_contract_dates_invalid");
        (await blanked.ReadJsonAsync()).AssertErrors("notional_amount");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);

        using var activated = await client.PostAtAsync($"{path}/activate");
        using var locked = await client.PutAsJsonAsync(path, new { notional_amount = 1m });
        await AssertRule(locked, "fx_hedging_contract_not_editable");
        Assert.Equal(HttpStatusCode.OK, activated.StatusCode);
    }

    [Fact]
    public async Task Contract_IsActivated_OnlyOnceAndOnlyWithItsDocumentation()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxActivate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var undocumented = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("hedged_item_description", null)))).Id();
        var blank = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("hedged_item_description", "   ")))).Id();
        var speculative = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("hedge_purpose", "speculative_non_hedge"), ("hedged_item_description", null)))).Id();
        var documented = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody())).Id();

        using var refused = await client.PostAtAsync($"{Root}/{undocumented}/activate");
        using var refusedBlank = await client.PostAtAsync($"{Root}/{blank}/activate");
        using var ok = await client.PostAtAsync($"{Root}/{speculative}/activate");
        using var documentedOk = await client.PostAtAsync($"{Root}/{documented}/activate");
        using var again = await client.PostAtAsync($"{Root}/{documented}/activate");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.NewGuid()}/activate");
        using var readerWrites = await reader.PostAtAsync($"{Root}/{undocumented}/activate");

        await AssertRule(refused, "fx_hedging_hedge_documentation_required");
        await AssertRule(refusedBlank, "fx_hedging_hedge_documentation_required");
        Assert.Equal("active", Text((await ok.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.OK, documentedOk.StatusCode);
        await AssertRule(again, "fx_hedging_contract_not_draft");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Contract_IsCancelled_UnlessItWasSettledOrIsClosed()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody())).Id();
        var allocated = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody())).Id();
        var settled = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody())).Id();
        using var activateAllocated = await client.PostAtAsync($"{Root}/{allocated}/activate");
        using var activateSettled = await client.PostAtAsync($"{Root}/{settled}/activate");
        await factory.ChangeContractAsync(
            allocated,
            c =>
            {
                c.Status = FxContractStatuses.PartiallyAllocated;
                c.AllocatedNotional = 500m;
            });
        await factory.ChangeContractAsync(settled, c => c.SettledNotional = 1m);
        var open = await factory.AddAllocationAsync(world.Tenant, allocated);

        using var cancelled = await client.PostAtAsync($"{Root}/{draft}/cancel");
        using var again = await client.PostAtAsync($"{Root}/{draft}/cancel");
        using var freed = await client.PostAtAsync($"{Root}/{allocated}/cancel");
        using var hasSettlements = await client.PostAtAsync($"{Root}/{settled}/cancel");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.NewGuid()}/cancel");
        using var readerWrites = await reader.PostAtAsync($"{Root}/{settled}/cancel");

        Assert.Equal("cancelled", Text((await cancelled.ReadJsonAsync()).GetProperty("data"), "status"));
        await AssertRule(again, "fx_hedging_contract_not_cancellable");
        var freedData = (await freed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("cancelled", 0m), (Text(freedData, "status"), freedData.GetProperty("allocated_notional").AsDecimal()));
        Assert.Equal("cancelled", await factory.AllocationStatusAsync(open));
        await AssertRule(hasSettlements, "fx_hedging_contract_has_settlements");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activateAllocated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activateSettled.StatusCode);
    }

    [Fact]
    public async Task Contract_Expires_OnlyWhenItIsOpenAndMatured()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxExpire");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var past = FxHedgingTestSupport.ContractBody(("trade_date", "2020-01-02"), ("value_date", "2020-01-03"), ("maturity_date", "2020-06-30"));
        var matured = (await client.CreateAsync(Root, past)).Id();
        var draft = (await client.CreateAsync(Root, past)).Id();
        var future = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody())).Id();
        using var activateMatured = await client.PostAtAsync($"{Root}/{matured}/activate");
        using var activateFuture = await client.PostAtAsync($"{Root}/{future}/activate");

        using var expired = await client.PostAtAsync($"{Root}/{matured}/expire");
        using var again = await client.PostAtAsync($"{Root}/{matured}/expire");
        using var notMatured = await client.PostAtAsync($"{Root}/{future}/expire");
        using var notOpen = await client.PostAtAsync($"{Root}/{draft}/expire");
        using var missing = await client.PostAtAsync($"{Root}/{Guid.NewGuid()}/expire");
        using var readerWrites = await reader.PostAtAsync($"{Root}/{future}/expire");

        Assert.Equal("expired", Text((await expired.ReadJsonAsync()).GetProperty("data"), "status"));
        await AssertRule(again, "fx_hedging_contract_not_expirable");
        await AssertRule(notMatured, "fx_hedging_contract_not_expirable");
        await AssertRule(notOpen, "fx_hedging_contract_not_expirable");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activateMatured.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activateFuture.StatusCode);
    }

    [Fact]
    public async Task Contracts_AreListed_NewestMaturityFirst_AndFiltered()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxList");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var near = (await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-NEAR"), ("maturity_date", "2030-03-01")))).Id();
        _ = await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-FAR"), ("maturity_date", "2030-09-01"), ("buy_currency", "USD"), ("hedge_purpose", "fair_value_hedge")));
        _ = await client.CreateAsync(Root, FxHedgingTestSupport.ContractBody(("contract_code", "FXH-MID"), ("instrument_type", "fx_swap"), ("sell_currency", "GBP"), ("hedge_purpose", "speculative_non_hedge")));
        using var activate = await client.PostAtAsync($"{Root}/{near}/activate");

        using var all = await reader.GetAtAsync(Root);
        using var active = await reader.GetAtAsync($"{Root}?status=active");
        using var swaps = await reader.GetAtAsync($"{Root}?instrument_type=fx_swap");
        using var purpose = await reader.GetAtAsync($"{Root}?hedge_purpose=fair_value_hedge");
        using var buy = await reader.GetAtAsync($"{Root}?buy_currency=usd");
        using var sell = await reader.GetAtAsync($"{Root}?sell_currency=gbp");
        using var window = await reader.GetAtAsync($"{Root}?maturity_from=2030-03-02&maturity_to=2030-08-01");
        using var unreadable = await reader.GetAtAsync($"{Root}?maturity_from=nonsense&maturity_to=nonsense");
        using var paged = await reader.GetAtAsync($"{Root}?per_page=2&page=2");
        using var denied = await member.GetAtAsync(Root);

        Assert.Equal(["FXH-FAR", "FXH-MID", "FXH-NEAR"], (await all.ReadJsonAsync()).Strings("contract_code").Order(StringComparer.Ordinal));
        Assert.Equal(["FXH-FAR", "FXH-MID", "FXH-NEAR"], (await unreadable.ReadJsonAsync()).Strings("contract_code").Order(StringComparer.Ordinal));
        Assert.Equal(["FXH-NEAR"], (await active.ReadJsonAsync()).Strings("contract_code"));
        Assert.Equal(["FXH-MID"], (await swaps.ReadJsonAsync()).Strings("contract_code"));
        Assert.Equal(["FXH-FAR"], (await purpose.ReadJsonAsync()).Strings("contract_code"));
        Assert.Equal(["FXH-FAR"], (await buy.ReadJsonAsync()).Strings("contract_code"));
        Assert.Equal(["FXH-MID"], (await sell.ReadJsonAsync()).Strings("contract_code"));
        Assert.Equal(["FXH-MID"], (await window.ReadJsonAsync()).Strings("contract_code"));
        var pageBody = await paged.ReadJsonAsync();
        Assert.Equal((3, 2), (pageBody.GetProperty("meta").GetProperty("total").GetInt32(), pageBody.GetProperty("meta").GetProperty("current_page").GetInt32()));
        Assert.Equal(1, pageBody.GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Contract_IsCreatedOnce_WhenTheRequestIsRepeatedWithTheSameKey()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxIdempotent");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString();

        using var first = await client.PostIdempotentAsync(Root, FxHedgingTestSupport.ContractBody(), key);
        using var replay = await client.PostIdempotentAsync(Root, FxHedgingTestSupport.ContractBody(), key);
        using var listed = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replay.StatusCode);
        Assert.Equal(Text((await first.ReadJsonAsync()).GetProperty("data"), "id"), Text((await replay.ReadJsonAsync()).GetProperty("data"), "id"));
        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static async Task AssertRule(HttpResponseMessage response, string code)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
