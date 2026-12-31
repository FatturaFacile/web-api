// <copyright file="FxHedgingOperationsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The allocations, the valuations, the settlements, the entries, the exposure and the compliance routes of the treasury.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingOperationsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = FxHedgingTestSupport.Root;

    [Fact]
    public async Task Allocations_AreRefused_ForUnknownContracts_Drafts_AndSpeculativeContracts()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxAlloc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var draft = (await client.CreateAsync(Root + "/contracts", FxHedgingTestSupport.ContractBody())).Id();
        var speculative = (await client.CreateAsync(Root + "/contracts", FxHedgingTestSupport.ContractBody(("hedge_purpose", "speculative_non_hedge")))).Id();
        using var activate = await client.PostAtAsync($"{Root}/contracts/{speculative}/activate");
        var body = new { item_type = "customer_invoice", item_id = Guid.NewGuid(), allocated_amount = 100m };

        using var listed = await reader.GetAtAsync($"{Root}/contracts/{draft}/allocations");
        using var listedMissing = await reader.GetAtAsync($"{Root}/contracts/{Guid.NewGuid()}/allocations");
        using var onDraft = await client.PostAsJsonAsync($"{Root}/contracts/{draft}/allocations", body);
        using var onSpeculative = await client.PostAsJsonAsync($"{Root}/contracts/{speculative}/allocations", body);
        using var onMissing = await client.PostAsJsonAsync($"{Root}/contracts/{Guid.NewGuid()}/allocations", body);
        using var invalid = await client.PostAsJsonAsync($"{Root}/contracts/{draft}/allocations", new { item_type = "nonsense" });
        using var denied = await reader.PostAsJsonAsync($"{Root}/contracts/{draft}/allocations", body);
        using var cancelMissing = await client.DeleteAsync($"{Root}/allocations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(0, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, listedMissing.StatusCode);
        await AssertRule(onDraft, "fx_hedging_contract_not_allocatable");
        await AssertRule(onSpeculative, "fx_hedging_speculative_cannot_be_allocated");
        Assert.Equal(HttpStatusCode.NotFound, onMissing.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("item_type", "item_id", "allocated_amount");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, cancelMissing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
    }

    [Fact]
    public async Task Allocation_IsCancelled_AndTheContractIsReleased()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxAllocCancel");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contract = (await client.CreateAsync(Root + "/contracts", FxHedgingTestSupport.ContractBody())).Id();
        using var activate = await client.PostAtAsync($"{Root}/contracts/{contract}/activate");
        await factory.ChangeContractAsync(contract, c =>
        {
            c.Status = FxContractStatuses.PartiallyAllocated;
            c.AllocatedNotional = 500m;
        });
        var allocation = await factory.AddAllocationAsync(world.Tenant, contract);

        using var listed = await reader.GetAtAsync($"{Root}/contracts/{contract}/allocations");
        using var denied = await reader.DeleteAsync($"{Root}/allocations/{allocation}");
        using var cancelled = await client.DeleteAsync($"{Root}/allocations/{allocation}");
        using var again = await client.DeleteAsync($"{Root}/allocations/{allocation}");

        Assert.Equal(1, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, cancelled.StatusCode);
        Assert.Equal("cancelled", await factory.AllocationStatusAsync(allocation));
        await AssertRule(again, "fx_hedging_allocation_not_open");
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
    }

    [Fact]
    public async Task Valuation_NeedsAnOpenContract_AndARate_AndIsStored()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxMtm");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contract = (await client.CreateAsync(Root + "/contracts", FxHedgingTestSupport.ContractBody())).Id();
        var valuation = new { valuation_date = "2030-02-01" };

        using var draft = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/mtm", valuation);
        using var activate = await client.PostAtAsync($"{Root}/contracts/{contract}/activate");
        _ = await client.CreateAsync(Root + "/market-rates", new { base_currency = "EUR", quote_currency = "CHF", rate_date = "2030-02-01", rate = 0.95m, tenor_days = 0 });
        using var computed = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/mtm", valuation);
        using var emptyBody = await client.PostAtAsync($"{Root}/contracts/{contract}/mtm");
        using var invalid = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/mtm", new { valuation_date = "not-a-date" });
        using var missing = await client.PostAsJsonAsync($"{Root}/contracts/{Guid.NewGuid()}/mtm", valuation);
        using var denied = await reader.PostAsJsonAsync($"{Root}/contracts/{contract}/mtm", valuation);
        using var listed = await reader.GetAtAsync($"{Root}/contracts/{contract}/valuations");
        using var listedMissing = await reader.GetAtAsync($"{Root}/contracts/{Guid.NewGuid()}/valuations");

        await AssertRule(draft, "fx_hedging_contract_not_valuable");
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, computed.StatusCode);
        Assert.Equal(JsonValueKind.Object, (await computed.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.OK, emptyBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.True((await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength() >= 1);
        Assert.Equal(HttpStatusCode.NotFound, listedMissing.StatusCode);
    }

    [Fact]
    public async Task Settlement_IsRefused_ForDraftsAndExcessiveAmounts_AndLists_TheEntries()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSettle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var contract = (await client.CreateAsync(Root + "/contracts", FxHedgingTestSupport.ContractBody())).Id();
        var settle = new { settlement_date = "2030-04-10", amount = 999_999_999m, spot_rate = 0.95m };

        using var draft = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/settle", settle);
        using var activate = await client.PostAtAsync($"{Root}/contracts/{contract}/activate");
        using var tooMuch = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/settle", settle);
        using var invalid = await client.PostAsJsonAsync($"{Root}/contracts/{contract}/settle", new { amount = -1m });
        using var missing = await client.PostAsJsonAsync($"{Root}/contracts/{Guid.NewGuid()}/settle", settle);
        using var denied = await reader.PostAsJsonAsync($"{Root}/contracts/{contract}/settle", settle);
        using var entries = await reader.GetAtAsync($"{Root}/contracts/{contract}/accounting-entries");
        using var entriesMissing = await reader.GetAtAsync($"{Root}/contracts/{Guid.NewGuid()}/accounting-entries");
        using var postMissing = await client.PostAtAsync($"{Root}/contracts/{contract}/accounting-entries/{Guid.NewGuid()}/post");
        using var postDenied = await reader.PostAtAsync($"{Root}/contracts/{contract}/accounting-entries/{Guid.NewGuid()}/post");

        await AssertRule(draft, "fx_hedging_contract_not_settleable");
        Assert.Equal(HttpStatusCode.OK, activate.StatusCode);
        await AssertRule(tooMuch, "fx_hedging_settlement_exceeds_contract");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, entries.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, entriesMissing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, postMissing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, postDenied.StatusCode);
    }

    [Fact]
    public async Task Exposure_AndSensitivity_AreComputed_AndTheirQueriesValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxExposure");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var exposure = await reader.GetAtAsync(Root + "/exposure?as_of=2030-01-01&horizon_months=6&currencies[]=EUR&currencies[]=USD");
        using var defaults = await reader.GetAtAsync(Root + "/exposure");
        using var badHorizon = await reader.GetAtAsync(Root + "/exposure?horizon_months=99");
        using var badDate = await reader.GetAtAsync(Root + "/exposure?as_of=nonsense");
        using var sensitivity = await reader.GetAtAsync(Root + "/sensitivity?shocks[EUR]=10&shocks[USD]=-5");
        using var noShocks = await reader.GetAtAsync(Root + "/sensitivity");
        using var badShock = await reader.GetAtAsync(Root + "/sensitivity?shocks[EUR]=500");
        using var denied = await member.GetAtAsync(Root + "/exposure");
        using var deniedSensitivity = await member.GetAtAsync(Root + "/sensitivity");

        Assert.Equal(HttpStatusCode.OK, exposure.StatusCode);
        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badHorizon.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, sensitivity.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noShocks.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badShock.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedSensitivity.StatusCode);
    }

    [Fact]
    public async Task SafeHarbourRates_AreListed_Stored_AndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxSafeHarbour");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            await new FxHedgingReferenceSeeder(ctx).SeedAsync(CancellationToken.None);
            return true;
        });
        var advance = new { fiscal_year = 2031, currency = "CHF", direction = "advance_to_related", min_lending_rate = 1.25m, notes = "Test" };
        var loan = new { fiscal_year = 2031, currency = "CHF", direction = "loan_from_related", max_borrowing_rate = 4.5m, category = "real_estate" };

        using var listed = await reader.GetAtAsync(Root + "/safe-harbour-rates?per_page=100");
        using var filtered = await reader.GetAtAsync(Root + "/safe-harbour-rates?fiscal_year=2025&currency=chf&direction=advance_to_related&per_page=100");
        using var stored = await client.PostAsJsonAsync(Root + "/safe-harbour-rates", advance);
        using var storedLoan = await client.PostAsJsonAsync(Root + "/safe-harbour-rates", loan);
        using var replaced = await client.PostAsJsonAsync(Root + "/safe-harbour-rates", advance with { min_lending_rate = 1.5m });
        using var invalid = await client.PostAsJsonAsync(Root + "/safe-harbour-rates", new { fiscal_year = 1900, currency = "XX", direction = "nonsense" });
        using var missingRate = await client.PostAsJsonAsync(Root + "/safe-harbour-rates", new { fiscal_year = 2031, currency = "CHF", direction = "advance_to_related" });
        using var denied = await reader.PostAsJsonAsync(Root + "/safe-harbour-rates", advance);
        using var deniedList = await member.GetAtAsync(Root + "/safe-harbour-rates");

        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.True((await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength() >= 8);
        Assert.Equal(HttpStatusCode.OK, filtered.StatusCode);
        // Year and currency filter the list, the direction does not: the advance, the loan and the real estate loan
        Assert.Equal(3, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, stored.StatusCode);
        Assert.Equal(HttpStatusCode.Created, storedLoan.StatusCode);
        Assert.True(replaced.StatusCode is HttpStatusCode.Created or HttpStatusCode.OK);
        (await invalid.ReadJsonAsync()).AssertErrors("fiscal_year", "currency", "direction");
        (await missingRate.ReadJsonAsync()).AssertErrors("min_lending_rate");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    [Fact]
    public async Task Compliance_ReportsTheYear_AndListsTheFindings()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxCompliance");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var finding = new FxComplianceFinding
            {
                SubjectType = "loan",
                SubjectId = Guid.NewGuid(),
                Rule = FxFindingRules.EstvSafeHarbour,
                Detail = /*lang=json,strict*/ "{\"rate\":\"1.5\"}",
            };
            finding.AssignTenant(world.Tenant);
            _ = ctx.Set<FxComplianceFinding>().Add(finding);
            return await ctx.SaveChangesAsync();
        });

        using var findings = await reader.GetAtAsync(Root + "/compliance/findings?per_page=50");
        using var filtered = await reader.GetAtAsync(Root + "/compliance/findings?subject_type=loan&status=breach&per_page=50");
        using var report = await reader.GetAtAsync(Root + "/compliance/report?year=2030");
        using var defaultYear = await reader.GetAtAsync(Root + "/compliance/report");
        using var badYear = await reader.GetAtAsync(Root + "/compliance/report?year=1800");
        using var deniedFindings = await member.GetAtAsync(Root + "/compliance/findings");
        using var deniedReport = await member.GetAtAsync(Root + "/compliance/report");

        Assert.Equal(HttpStatusCode.OK, findings.StatusCode);
        Assert.Equal(1, (await findings.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, report.StatusCode);
        Assert.Equal(HttpStatusCode.OK, defaultYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedFindings.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedReport.StatusCode);
    }

    private static async Task AssertRule(HttpResponseMessage response, string code)
    {
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal(code, (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }
}
