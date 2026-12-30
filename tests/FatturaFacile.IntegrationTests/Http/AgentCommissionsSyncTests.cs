// <copyright file="AgentCommissionsSyncTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsSyncTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = AgentCommissionsTestSupport.Root;

    [Fact]
    public async Task TheFallbackRateAccruesOnEveryLine_AndASecondSyncChangesNothing()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncFallback");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        _ = await sales.CreateAgentAsync(world.Anna, ("default_rate", 5.5));
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 10), [1000m, 333.33m], new AgentInvoiceOptions { Gross = 1626.66m });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 11), [100m], new AgentInvoiceOptions { Draft = true });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 12), [100m], new AgentInvoiceOptions { Currency = "EUR" });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, null, new DateOnly(2026, 3, 13), [100m]);
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Bruno, new DateOnly(2026, 3, 14), [100m]);

        using var first = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        var afterFirst = await factory.LedgerOfAsync(world.Tenant);
        var movementsAfterFirst = await factory.MovementsOfAsync(world.Tenant);
        using var second = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        var afterSecond = await factory.LedgerOfAsync(world.Tenant);
        var movementsAfterSecond = await factory.MovementsOfAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var result = (await first.ReadJsonAsync()).GetProperty("data");
        // Every counted invoice of the period is looked at, the draft included
        Assert.Equal(5, result.GetProperty("period_invoices").GetInt32());
        Assert.Equal([18.33m, 55.00m], afterFirst.Select(e => e.CommissionAmount).Order());
        Assert.All(afterFirst, e =>
        {
            Assert.Equal(EntryRoles.Primary, e.Role);
            Assert.Equal(5.5m, e.Rate);
            Assert.Equal(EntryStatuses.Eligible, e.Status);
            Assert.Equal(e.CommissionAmount, e.EligibleAmount);
            Assert.Equal(AccrualBases.Invoiced, e.AccrualBasis);
        });
        Assert.Equal([1000m, 333.33m], afterFirst.Select(e => e.BaseAmount).OrderDescending());
        Assert.Equal(2, movementsAfterFirst.Count);
        Assert.All(movementsAfterFirst, m => Assert.Equal(MovementKinds.Accrual, m.Kind));
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(afterFirst.Select(e => e.Id).Order(), afterSecond.Select(e => e.Id).Order());
        Assert.Equal(movementsAfterFirst.Count, movementsAfterSecond.Count);
    }

    [Fact]
    public async Task ACreditNoteReducesTheCommissionOfEveryLineByItsShare()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncCredit");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        _ = await sales.CreateAgentAsync(world.Anna, ("default_rate", 5.5));
        var invoice = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 10), [1000m, 333.33m], new AgentInvoiceOptions { Gross = 1626.66m });
        // The commission is accrued before the credit note corrects the invoice
        using var accrued = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        _ = await factory.SeedAgentInvoiceAsync(
            world.Tenant,
            customer,
            null,
            new DateOnly(2026, 3, 20),
            [813.33m],
            new AgentInvoiceOptions { Type = InvoiceTypes.CreditNote, Related = invoice.Id, Gross = 813.33m });

        using var response = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        var entries = (await factory.LedgerOfAsync(world.Tenant)).OrderByDescending(e => e.BaseAmount).ToList();
        var movements = await factory.MovementsOfAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, accrued.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([27.50m, 9.17m], entries.Select(e => e.CreditedAmount));
        Assert.Equal([27.50m, 9.16m], entries.Select(e => e.EligibleAmount));
        Assert.Equal([-27.50m, -9.17m], movements.Where(m => string.Equals(m.Kind, MovementKinds.CreditNote, StringComparison.Ordinal)).Select(m => m.Amount).Order());
    }

    [Fact]
    public async Task ATieredRuleSplitsTheCumulativeYearlyBase()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncTiers");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var agent = await sales.CreateAgentAsync(world.Bruno, ("fiscal_regime", "none"));
        _ = await sales.CreateAsync(
            Root + "/rules",
            new
            {
                agent_profile_id = agent.Id(),
                name = "Tiered",
                rate_type = "percentage",
                priority = 10,
                tiers = new object[]
                {
                    new { threshold_from = 0, threshold_to = 1000, rate = 3 },
                    new { threshold_from = 1000, rate = 5 },
                },
            });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Bruno, new DateOnly(2026, 4, 5), [800m, 700m], new AgentInvoiceOptions { Gross = 1830m });

        using var response = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-04-01", to = "2026-04-30" });
        var entries = (await factory.LedgerOfAsync(world.Tenant)).OrderByDescending(e => e.BaseAmount).ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([24.00m, 31.00m], entries.Select(e => e.CommissionAmount));
        Assert.Equal([3.0000m, 4.4286m], entries.Select(e => e.Rate));
    }

    [Fact]
    public async Task AFixedAmountIsSpreadByBase_AndTheLastLineTakesTheRemainder()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncFixed");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var agent = await sales.CreateAgentAsync(world.Carla, ("fiscal_regime", "aec"));
        _ = await sales.CreateAsync(Root + "/rules", new { agent_profile_id = agent.Id(), name = "Fixed", rate_type = "fixed", fixed_amount = 10, priority = 10 });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Carla, new DateOnly(2026, 4, 6), [100m, 200m, 300m], new AgentInvoiceOptions { Gross = 732m });

        using var response = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-04-01", to = "2026-04-30" });
        var entries = (await factory.LedgerOfAsync(world.Tenant)).OrderBy(e => e.BaseAmount).ToList();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([1.67m, 3.33m, 5.00m], entries.Select(e => e.CommissionAmount));
        Assert.Equal(10.00m, entries.Sum(e => e.CommissionAmount));
        Assert.All(entries, e => Assert.Null(e.Rate));
    }

    [Fact]
    public async Task TheParentOfASubAgentEarnsAShareOfTheCommission()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncShare");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var parent = await sales.CreateAgentAsync(world.Anna, ("fiscal_regime", "none"));
        var child = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Dino");
        _ = await sales.CreateAgentAsync(
            child,
            ("agent_type", "sub_agent"),
            ("fiscal_regime", "none"),
            ("parent_agent_profile_id", parent.Id()),
            ("parent_split_mode", "share_of_commission"),
            ("parent_split_value", 20));
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, child, new DateOnly(2026, 5, 2), [1000m]);

        using var response = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-05-01", to = "2026-05-31" });
        var entries = await factory.LedgerOfAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var primary = Assert.Single(entries, e => string.Equals(e.Role, EntryRoles.Primary, StringComparison.Ordinal));
        var parentEntry = Assert.Single(entries, e => string.Equals(e.Role, EntryRoles.ParentOverride, StringComparison.Ordinal));
        Assert.Equal(80.00m, primary.CommissionAmount);
        Assert.Equal(10.0000m, primary.Rate);
        Assert.Equal(20.00m, parentEntry.CommissionAmount);
        Assert.Equal(20.0000m, parentEntry.Rate);
        Assert.Equal(Guid.Parse(parent.Id()), parentEntry.AgentProfileId);
        Assert.Equal(primary.Id, parentEntry.SourceEntryId);
    }

    [Fact]
    public async Task TheParentOfASubAgentCanEarnAnAdditionalRate()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncAdditional");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var parent = await sales.CreateAgentAsync(world.Anna, ("fiscal_regime", "none"));
        var child = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Fabio");
        _ = await sales.CreateAgentAsync(
            child,
            ("agent_type", "sub_agent"),
            ("fiscal_regime", "none"),
            ("default_rate", 8),
            ("parent_agent_profile_id", parent.Id()),
            ("parent_split_mode", "additional_rate"),
            ("parent_split_value", 2.5));
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, child, new DateOnly(2026, 5, 4), [1000m, 50.55m], new AgentInvoiceOptions { Gross = 1050.55m });

        using var response = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-05-01", to = "2026-05-31" });
        var entries = await factory.LedgerOfAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal([4.04m, 80.00m], entries.Where(e => string.Equals(e.Role, EntryRoles.Primary, StringComparison.Ordinal)).Select(e => e.CommissionAmount).Order());
        Assert.Equal([1.26m, 25.00m], entries.Where(e => string.Equals(e.Role, EntryRoles.ParentOverride, StringComparison.Ordinal)).Select(e => e.CommissionAmount).Order());
        Assert.All(entries.Where(e => string.Equals(e.Role, EntryRoles.ParentOverride, StringComparison.Ordinal)), e => Assert.Equal(2.5m, e.Rate));
    }

    [Fact]
    public async Task OnTheCollectedBasis_TheCommissionWaitsForTheReconciledPayments()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncCollected");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var representative = await factory.AddRepresentativeAsync(world.Tenant, 10m, "Ede");
        _ = await sales.CreateAgentAsync(representative, ("fiscal_regime", "none"), ("accrual_basis", "collected"));
        var unpaid = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, representative, new DateOnly(2026, 5, 3), [1000m], new AgentInvoiceOptions { Gross = 1000m });
        var paid = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, representative, new DateOnly(2026, 5, 4), [500m], new AgentInvoiceOptions { Gross = 500m });
        var unreconciled = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, representative, new DateOnly(2026, 5, 5), [200m], new AgentInvoiceOptions { Gross = 200m });
        _ = await factory.AddPaymentAsync(world.Tenant, unreconciled.Id, 80m);
        var firstLine = await factory.AddBankLineAsync(world.Tenant, paid.Id, 200m, reconciled: true);
        _ = await factory.AddPaymentAsync(world.Tenant, paid.Id, 200m, firstLine);
        var sync = new { from = "2026-05-01", to = "2026-05-31" };

        using var waiting = await sales.PostAsJsonAsync(Root + "/sync", sync);
        var entries = await factory.LedgerOfAsync(world.Tenant);
        var pending = Assert.Single(entries, e => e.InvoiceId == unpaid.Id);
        var awaiting = Assert.Single(entries, e => e.InvoiceId == unreconciled.Id);
        var partial = Assert.Single(entries, e => e.InvoiceId == paid.Id);

        Assert.Equal(HttpStatusCode.OK, waiting.StatusCode);
        Assert.Equal(EntryStatuses.PendingCollection, pending.Status);
        Assert.Equal(0m, pending.EligibleAmount);
        Assert.Equal(EntryStatuses.AwaitingReconciliation, awaiting.Status);
        Assert.Equal(0.4m, awaiting.CollectedRatio);
        Assert.Equal(0m, awaiting.ReconciledRatio);
        Assert.Equal(0m, awaiting.EligibleAmount);
        Assert.Equal(EntryStatuses.PartiallyEligible, partial.Status);
        Assert.Equal(0.4m, partial.ReconciledRatio);
        Assert.Equal(20.00m, partial.EligibleAmount);

        var secondLine = await factory.AddBankLineAsync(world.Tenant, paid.Id, 300m, reconciled: true);
        _ = await factory.AddPaymentAsync(world.Tenant, paid.Id, 300m, secondLine);
        using var released = await sales.PostAsJsonAsync(Root + "/sync", sync);
        var full = Assert.Single(await factory.LedgerOfAsync(world.Tenant), e => e.InvoiceId == paid.Id);
        var releases = (await factory.MovementsOfAsync(world.Tenant)).Where(m => m.EntryId == full.Id && string.Equals(m.Kind, MovementKinds.Release, StringComparison.Ordinal)).Select(m => m.Amount).Order();

        Assert.Equal(EntryStatuses.Eligible, full.Status);
        Assert.Equal(50.00m, full.EligibleAmount);
        Assert.Equal([20.00m, 30.00m], releases);

        await factory.SetReconciledAsync(firstLine, paid.Id, reconciled: false);
        using var reversed = await sales.PostAsJsonAsync(Root + "/sync", sync);
        var back = Assert.Single(await factory.LedgerOfAsync(world.Tenant), e => e.InvoiceId == paid.Id);
        var reversals = (await factory.MovementsOfAsync(world.Tenant)).Where(m => m.EntryId == back.Id && string.Equals(m.Kind, MovementKinds.Reversal, StringComparison.Ordinal)).Select(m => m.Amount);

        Assert.Equal(EntryStatuses.PartiallyEligible, back.Status);
        Assert.Equal(30.00m, back.EligibleAmount);
        Assert.Equal([-20.00m], reversals);
    }

    [Fact]
    public async Task WithoutAPeriod_OnlyTheOpenInvoicesAreRefreshed()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncOpen");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        _ = await sales.CreateCustomerAsync();

        using var empty = await sales.PostAsJsonAsync(Root + "/sync", new { });
        using var noBody = await sales.PostAsync(Root + "/sync", null);

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        var data = (await empty.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, data.GetProperty("period_invoices").GetInt32());
        Assert.Equal(0, data.GetProperty("open_invoices").GetInt32());
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
    }

    [Fact]
    public async Task ThePeriod_IsValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncValidation");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var reversed = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-05-02", to = "2026-05-01" });
        using var onlyFrom = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-05-02" });
        using var onlyTo = await sales.PostAsJsonAsync(Root + "/sync", new { to = "2026-05-02" });
        using var junk = await sales.PostAsJsonAsync(Root + "/sync", new { from = "junk", to = "junk" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onlyFrom.StatusCode);
        Assert.True((await onlyFrom.ReadJsonAsync()).HasError("to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, onlyTo.StatusCode);
        Assert.True((await onlyTo.ReadJsonAsync()).HasError("from"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, junk.StatusCode);
    }

    [Fact]
    public async Task OnlyThePeopleWhoManageTheCommissionsMaySynchronise()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var granted = await factory.CreateBearerClientAsync(world.GrantedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);

        using var byOwner = await owner.PostAsJsonAsync(Root + "/sync", new { });
        using var byGranted = await granted.PostAsJsonAsync(Root + "/sync", new { });
        using var byReader = await reader.PostAsJsonAsync(Root + "/sync", new { });
        using var bySettle = await settle.PostAsJsonAsync(Root + "/sync", new { });

        Assert.Equal(HttpStatusCode.OK, byOwner.StatusCode);
        Assert.Equal(HttpStatusCode.OK, byGranted.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal("read_only_access", await byReader.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.Forbidden, bySettle.StatusCode);
        Assert.Equal("module_access_denied", await bySettle.ProblemCodeAsync());
    }

    [Fact]
    public async Task ASyncWithAnIdempotencyKey_ReplaysTheStoredResponse()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncIdempotency");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var key = "sync-" + Guid.NewGuid().ToString("N");

        using var first = await sales.PostIdempotentAsync(Root + "/sync", new { }, key);
        using var replay = await sales.PostIdempotentAsync(Root + "/sync", new { }, key);
        using var reused = await sales.PostIdempotentAsync(Root + "/sync", new { from = "2026-01-01", to = "2026-01-31" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.False(first.Headers.Contains("Idempotent-Replayed"));
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(await first.Content.ReadAsStringAsync(), await replay.Content.ReadAsStringAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reused.StatusCode);
        Assert.Equal("idempotency_key_reused", await reused.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheInvoicesOfAnotherCompany_AreNeverAccrued()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("SyncTenant");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        _ = await sales.CreateAgentAsync(world.Anna);
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 10), [1000m]);

        using var theirs = await foreign.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        var untouched = await factory.LedgerOfAsync(world.Tenant);
        using var ours = await sales.PostAsJsonAsync(Root + "/sync", new { from = "2026-03-01", to = "2026-03-31" });
        var accrued = await factory.LedgerOfAsync(world.Tenant);

        Assert.Equal(HttpStatusCode.OK, theirs.StatusCode);
        Assert.Equal(0, (await theirs.ReadJsonAsync()).GetProperty("data").GetProperty("period_invoices").GetInt32());
        Assert.Empty(untouched);
        Assert.Single(accrued);
        Assert.Equal(1, (await ours.ReadJsonAsync()).GetProperty("data").GetProperty("period_invoices").GetInt32());
    }
}
