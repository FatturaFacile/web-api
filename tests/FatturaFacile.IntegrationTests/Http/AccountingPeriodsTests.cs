// <copyright file="AccountingPeriodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;
using static FatturaFacile.IntegrationTests.Support.PeriodCalendarSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The accounting period calendar through the API: posting locks, audited reopen and year-end close.
/// </summary>
/// <param name="factory">The API factory.</param>
public sealed class AccountingPeriodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Posting_IntoALockedPeriodAnswers409()
    {
        var world = await factory.SeedLedgerWorldAsync("ApLocked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        var march = ledger.Periods[2];

        Assert.Equal(HttpStatusCode.OK, (await http.PeriodActionAsync(march, "soft-close")).Status);
        Assert.Equal(HttpStatusCode.Created, (await http.PostSaleAsync(ledger, "2026-03-31")).Status);
        var (earlyStatus, early) = await http.PeriodActionAsync(march, "lock");
        foreach (var subledger in Subledgers)
        {
            _ = await http.PeriodActionAsync(march, "lock", new { subledger });
        }

        var (_, locked) = await http.PeriodActionAsync(march, "lock");
        var refused = await http.PostSaleAsync(ledger, "2026-03-31");
        var firstDay = await http.PostSaleAsync(ledger, "2026-03-01");
        var (nextDay, _) = await http.PostSaleAsync(ledger, "2026-04-01");

        Assert.Equal((HttpStatusCode.Conflict, "period.close.subledgerOpen"), (earlyStatus, early.GetProperty("code").GetString()));
        Assert.Equal("closed", locked.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal((HttpStatusCode.Conflict, "period.locked"), refused);
        Assert.Equal((HttpStatusCode.Conflict, "period.locked"), firstDay);
        Assert.Equal(HttpStatusCode.Created, nextDay);
    }

    [Fact]
    public async Task SoftClosedPeriod_TakesOnlyPrivilegedPostings()
    {
        var world = await factory.SeedLedgerWorldAsync("ApSoft");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await owner.SeedPeriodLedgerAsync();
        using var clerk = await factory.CreateBearerClientAsync(await factory.AddLedgerUserAsync(world.Tenant, TenantRoles.Member, "gl.*"));
        _ = await owner.PeriodActionAsync(ledger.Periods[0], "soft-close");

        var unprivileged = await clerk.PostSaleAsync(ledger, "2026-01-15");
        var (privileged, _) = await owner.PostSaleAsync(ledger, "2026-01-15");

        Assert.Equal((HttpStatusCode.Conflict, "period.locked"), unprivileged);
        Assert.Equal(HttpStatusCode.Created, privileged);
    }

    [Fact]
    public async Task Reopen_NeedsPermissionAndReasonAndIsAudited()
    {
        var world = await factory.SeedLedgerWorldAsync("ApReopen");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await owner.SeedPeriodLedgerAsync();
        var january = ledger.Periods[0];
        using var closed = await owner.PostAsJsonAsync($"{FiscalPeriodsRoot}/{january}/close", new { });
        using var accountant = await factory.CreateBearerClientAsync(await factory.AddLedgerUserAsync(world.Tenant, TenantRoles.Accountant));

        var (forbidden, _) = await accountant.PeriodActionAsync(january, "reopen", new { reason = "Late invoice" });
        var (noReasonStatus, noReason) = await owner.PeriodActionAsync(january, "reopen");
        var (_, reopened) = await owner.PeriodActionAsync(january, "reopen", new { reason = "Late supplier invoice" });
        var entry = await factory.InGlobalScopeAsync(ctx => ctx.Set<AuditLedgerEntry>()
            .IgnoreQueryFilters()
            .SingleAsync(e => e.TenantId == world.Tenant && e.Action == "PERIOD.REOPEN"));

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden);
        Assert.Equal((HttpStatusCode.UnprocessableEntity, "period.reopen.reasonRequired"), (noReasonStatus, noReason.GetProperty("code").GetString()));
        Assert.Equal("open", reopened.GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(january, entry.ResourceId);
        Assert.NotNull(entry.ActorUserId);
        Assert.Contains("Late supplier invoice", entry.ChangesJson, StringComparison.Ordinal);
        Assert.NotEqual(default, entry.EventTimestamp);
    }

    [Fact]
    public async Task YearEndClose_CarriesBalancesForwardOnceAndReverses()
    {
        var world = await factory.SeedLedgerWorldAsync("ApYearEnd");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        Assert.Equal(HttpStatusCode.Created, (await http.PostSaleAsync(ledger, "2026-03-31")).Status);
        await CloseAllAsync(http, ledger);

        using var first = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close", new { });
        using var second = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close", new { });
        var opening = await OpeningBalancesAsync(world.Tenant);
        using var reversed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close/reverse", new { reason = "Audit adjustment" });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal((await first.ReadJsonAsync()).GetProperty("data").Id(), (await second.ReadJsonAsync()).GetProperty("data").Id());

        // The carried balances are those of the closed year: receivables 100 debit, retained earnings 100 credit, nothing else
        Assert.Equal(100m, opening[Guid.Parse(ledger.Debit)]);
        Assert.Equal(-100m, opening[Guid.Parse(ledger.RetainedEarnings)]);
        Assert.Equal(0m, opening.Values.Sum());
        Assert.False(opening.TryGetValue(Guid.Parse(ledger.Credit), out var revenue) && revenue != 0m);
        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        Assert.Equal("open", (await reversed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task YearEndReversal_IsBlockedOnceTheNextYearHasPostings()
    {
        var world = await factory.SeedLedgerWorldAsync("ApBlocked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        _ = await http.PostSaleAsync(ledger, "2026-03-31");
        await CloseAllAsync(http, ledger);
        using var closed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close", new { });
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, (await http.PostSaleAsync(ledger, "2027-01-10")).Status);

        using var reversed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close/reverse", new { reason = "Audit adjustment" });

        Assert.Equal(HttpStatusCode.Conflict, reversed.StatusCode);
        Assert.Equal("period.yearEnd.reversalBlocked", (await reversed.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task PeriodReopen_IsBlockedOnceTheNextYearHasPostings()
    {
        var world = await factory.SeedLedgerWorldAsync("ApNextYear");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{ledger.Periods[11]}/close", new { });
        _ = await http.OpenYearAsync(2027);
        Assert.Equal(HttpStatusCode.Created, (await http.PostSaleAsync(ledger, "2027-01-10")).Status);

        var (refusedStatus, refused) = await http.PeriodActionAsync(ledger.Periods[11], "reopen", new { reason = "Late supplier invoice" });

        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal((HttpStatusCode.Conflict, "period.reopen.nextYearPosted"), (refusedStatus, refused.GetProperty("code").GetString()));
    }

    [Fact]
    public async Task YearEndClose_IsBlockedByOpenSubledgers()
    {
        var world = await factory.SeedLedgerWorldAsync("ApSubledger");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        await CloseAllAsync(http, ledger);

        // Periods closed without their subledger locks, as data of an earlier version would be
        _ = await factory.InGlobalScopeAsync(ctx => ctx.Set<PeriodLock>().IgnoreQueryFilters().Where(l => l.TenantId == world.Tenant).ExecuteDeleteAsync());
        using var refused = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{ledger.Year}/year-end-close", new { });

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal("period.close.subledgerOpen", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Calendars_OpenWeekBasedYearsAndRefuseOverlaps()
    {
        var world = await factory.SeedLedgerWorldAsync("ApCalendars");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var calendars = (await http.ReadDataAsync(PeriodsRoot + "/calendars")).EnumerateArray().ToList();
        var weeks = calendars.Single(c => string.Equals(c.GetProperty("code").GetString(), "four_four_five", StringComparison.Ordinal)).Id();

        using var opened = await http.PostAsJsonAsync(FiscalYearsRoot + "/open", new { calendar_id = weeks, fiscal_year = 2027 });
        using var again = await http.PostAsJsonAsync(FiscalYearsRoot + "/open", new { calendar_id = weeks, fiscal_year = 2027 });
        var year = (await opened.ReadJsonAsync()).GetProperty("data").Id();
        var periods = await http.PeriodIdsAsync(year);
        var checklist = (await http.ReadDataAsync($"{PeriodsRoot}/{periods[0]}/checklist")).GetProperty("items").EnumerateArray().ToList();
        using var balance = await http.GetAtAsync($"{PeriodsRoot}/{periods[0]}/trial-balance");
        using var duplicate = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 1, period_name = "Again", start_date = "2030-01-01", end_date = "2030-01-31" });

        Assert.Equal(HttpStatusCode.Created, opened.StatusCode);
        Assert.Equal((HttpStatusCode.Conflict, "period.year.overlap"), (again.StatusCode, (await again.ReadJsonAsync()).GetProperty("code").GetString()));
        Assert.Equal(12, periods.Count);
        Assert.Contains(checklist, i => string.Equals(i.GetProperty("code").GetString(), "subledger_ar", StringComparison.Ordinal));
        Assert.All(checklist, i => Assert.False(string.IsNullOrWhiteSpace(i.GetProperty("label").GetString())));
        Assert.Equal(HttpStatusCode.OK, balance.StatusCode);
        Assert.Equal((HttpStatusCode.Conflict, "period.overlap"), (duplicate.StatusCode, (await duplicate.ReadJsonAsync()).GetProperty("code").GetString()));
    }

    [Fact]
    public async Task LockRacingWithFiftyPostings_LeavesNoPostingBehindTheLock()
    {
        var world = await factory.SeedLedgerWorldAsync("ApRace");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ledger = await http.SeedPeriodLedgerAsync();
        var march = ledger.Periods[2];
        await http.PrepareLockAsync(march);

        var (lockStatus, countAtLock, answers) = await RaceLockAgainstPostingsAsync(http, ledger, world.Tenant);
        var final = await PostedCountAsync(world.Tenant, march);
        var late = await http.PostSaleAsync(ledger, "2026-03-15");

        Assert.Equal(HttpStatusCode.OK, lockStatus);
        Assert.All(answers, a => Assert.Contains(a.Status, new[] { HttpStatusCode.Created, HttpStatusCode.Conflict }));
        Assert.Equal(countAtLock, final);
        Assert.Equal(answers.Count(a => a.Status == HttpStatusCode.Created), final);
        Assert.Equal((HttpStatusCode.Conflict, "period.locked"), late);
    }

    private static async Task CloseAllAsync(HttpClient client, PeriodLedger ledger)
    {
        foreach (var period in ledger.Periods)
        {
            using var closed = await client.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
            Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        }
    }

    private async Task<(HttpStatusCode Lock, int PostedAtLock, (HttpStatusCode Status, string? Code)[] Postings)> RaceLockAgainstPostingsAsync(
        HttpClient client,
        PeriodLedger ledger,
        Guid tenant)
    {
        var march = ledger.Periods[2];
        var postings = Enumerable.Range(0, 50).Select(_ => client.PostSaleAsync(ledger, "2026-03-15")).ToList();

        // The postings are in flight when the lock is asked for, so the two race
        var (status, _) = await client.PeriodActionAsync(march, "lock");
        var count = await PostedCountAsync(tenant, march);
        return (status, count, await Task.WhenAll(postings));
    }

    private Task<int> PostedCountAsync(Guid tenant, string periodId)
    {
        var id = Guid.Parse(periodId);
        return factory.InGlobalScopeAsync(ctx => ctx.Set<JournalEntry>().IgnoreQueryFilters().CountAsync(e => e.TenantId == tenant && e.FiscalPeriodId == id));
    }

    private Task<Dictionary<Guid, decimal>> OpeningBalancesAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var entries = await ctx.Set<JournalEntry>()
                .IgnoreQueryFilters()
                .Where(e => e.TenantId == tenant && e.JournalType == JournalTypes.Opening && e.Status == JournalStatuses.Posted)
                .Select(e => e.Id)
                .ToListAsync();
            var lines = await ctx.Set<JournalLine>().IgnoreQueryFilters().Where(l => entries.Contains(l.JournalEntryId)).ToListAsync();
            return lines.GroupBy(l => l.AccountId).ToDictionary(g => g.Key, g => g.Sum(l => l.DebitAmount - l.CreditAmount));
        });
}
