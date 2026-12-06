// <copyright file="LedgerYearEndJournalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerYearEndJournalsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task CloseYear_PostsTheClosingJournalAndLinksTheRetainedEarningsEntry()
    {
        var world = await factory.SeedLedgerWorldAsync("YeClose");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var debit = await http.CreateAccountAsync("1100");
        var credit = await http.CreateAccountAsync("4000", type: "revenue");
        var retained = await http.CreateAccountAsync("2900", type: "equity");
        using var settings = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { retained_earnings = retained.Id() } });
        var year = (await http.CreateFiscalYearAsync(2026)).Id();
        for (var number = 1; number <= 12; number++)
        {
            _ = await http.CreateFiscalPeriodAsync(year, 2026, number);
        }

        using var sale = await http.PostAsJsonAsync(JournalsRoot, new { posting_date = "2026-03-31", description = "Sale", lines = new object[] { new { account_id = debit.Id(), debit_amount = 100 }, new { account_id = credit.Id(), credit_amount = 100 } } });
        await ClosePeriodsAsync(http, year);

        using var closed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        var run = (await closed.ReadJsonAsync()).GetProperty("data");
        using var closingEntry = await http.GetAtAsync($"{JournalsRoot}/{run.GetProperty("closing_journal_id").GetString()}");
        var closing = (await closingEntry.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, settings.StatusCode);
        Assert.Equal(HttpStatusCode.Created, sale.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(run.GetProperty("closing_journal_id").GetString(), run.GetProperty("retained_earnings_journal_id").GetString());
        Assert.Equal(("closing", "posted", "year_end_closing", 2), (closing.GetProperty("journal_type").GetString(), closing.GetProperty("status").GetString(), closing.GetProperty("source_document_type").GetString(), closing.GetProperty("lines").GetArrayLength()));
    }

    [Fact]
    public async Task CloseYear_WithoutARetainedEarningsAccountIsRefusedWhenTheYearHasAResult()
    {
        var world = await factory.SeedLedgerWorldAsync("YeNoRetained");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var debit = await http.CreateAccountAsync("1100");
        var credit = await http.CreateAccountAsync("4000", type: "revenue");
        var year = (await http.CreateFiscalYearAsync(2026)).Id();
        for (var number = 1; number <= 12; number++)
        {
            _ = await http.CreateFiscalPeriodAsync(year, 2026, number);
        }

        using var sale = await http.PostAsJsonAsync(JournalsRoot, new { posting_date = "2026-03-31", description = "Sale", lines = new object[] { new { account_id = debit.Id(), debit_amount = 100 }, new { account_id = credit.Id(), credit_amount = 100 } } });
        await ClosePeriodsAsync(http, year);

        using var closed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        using var shown = await http.GetAtAsync($"{FiscalYearsRoot}/{year}");

        Assert.Equal(HttpStatusCode.Created, sale.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal("open", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task PostedAccounts_CannotBeDeletedAndTheyReportTheirPostings()
    {
        var world = await factory.SeedLedgerWorldAsync("YeAccounts");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        var spare = await http.CreateAccountAsync("9999");
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");

        using var posted = await http.GetAtAsync($"{AccountsRoot}/{accounts.Debit}");
        using var unused = await http.GetAtAsync($"{AccountsRoot}/{spare.Id()}");
        using var deletePosted = await http.DeleteAtAsync($"{AccountsRoot}/{accounts.Debit}");

        Assert.True((await posted.ReadJsonAsync()).GetProperty("meta").GetProperty("has_postings").GetBoolean());
        Assert.False((await unused.ReadJsonAsync()).GetProperty("meta").GetProperty("has_postings").GetBoolean());
        Assert.Equal(HttpStatusCode.Conflict, deletePosted.StatusCode);
    }

    [Fact]
    public async Task AccountingData_LocksTheCountryOfTheTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("YeCountry");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        _ = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31");

        using var change = await http.PutAsJsonAsync("/api/v1/settings/tenant", new { country = "IT" });
        using var keep = await http.PutAsJsonAsync("/api/v1/settings/tenant", new { country = "CH" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, change.StatusCode);
        Assert.Equal(HttpStatusCode.OK, keep.StatusCode);
    }

    [Fact]
    public async Task PeriodClose_IsBlockedByADraftUntilItIsPosted()
    {
        var world = await factory.SeedLedgerWorldAsync("YeChecklist");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var accounts = await LedgerJournalsTests.SeedAsync(http);
        var draft = await LedgerJournalsTests.CreateAsync(http, accounts, "2026-03-31", status: "draft");

        using var blockedChecklist = await http.GetAtAsync($"{FiscalPeriodsRoot}/{accounts.MarchPeriod}/close-checklist");
        using var blocked = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{accounts.MarchPeriod}/close", new { });
        using var posted = await http.PostAsJsonAsync($"{JournalsRoot}/{draft}/post", new { });
        using var clearChecklist = await http.GetAtAsync($"{FiscalPeriodsRoot}/{accounts.MarchPeriod}/close-checklist");
        using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{accounts.MarchPeriod}/close", new { });

        var blockedData = (await blockedChecklist.ReadJsonAsync()).GetProperty("data");
        Assert.False(blockedData.GetProperty("can_close").GetBoolean());
        Assert.Equal(1, blockedData.GetProperty("checks").EnumerateArray().Single(c => string.Equals(c.GetProperty("code").GetString(), "no_drafts", StringComparison.Ordinal)).GetProperty("count").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.True((await clearChecklist.ReadJsonAsync()).GetProperty("data").GetProperty("can_close").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
    }

    private static async Task ClosePeriodsAsync(HttpClient http, string yearId)
    {
        using var periods = await http.GetAtAsync($"{FiscalPeriodsRoot}?fiscal_year_id={yearId}");
        foreach (var period in (await periods.ReadJsonAsync()).GetProperty("data").EnumerateArray())
        {
            using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period.Id()}/close", new { });
            Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        }
    }
}
