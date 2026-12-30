// <copyright file="LedgerFiscalYearsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFiscalYearsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_Returns201WithAnOpenYear()
    {
        var world = await factory.SeedLedgerWorldAsync("FyCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync(FiscalYearsRoot, new { year_code = "FY2026", start_date = "2026-01-01", end_date = "2026-12-31" });
        var json = await response.ReadJsonAsync();
        var data = json.GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.True(json.GetProperty("success").GetBoolean());
        Assert.Equal(("FY2026", "2026-01-01", "2026-12-31", "open", false), (data.GetProperty("year_code").GetString(), data.GetProperty("start_date").GetString(), data.GetProperty("end_date").GetString(), data.GetProperty("status").GetString(), data.GetProperty("is_locked").GetBoolean()));
        Assert.False(data.TryGetProperty("periods", out _));
    }

    [Fact]
    public async Task Create_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("FyInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await http.PostAsJsonAsync(FiscalYearsRoot, new { });
        using var backwards = await http.PostAsJsonAsync(FiscalYearsRoot, new { year_code = "FY1", start_date = "2026-06-01", end_date = "2026-01-01" });
        using var tooLong = await http.PostAsJsonAsync(FiscalYearsRoot, new { year_code = new string('y', 21), start_date = "2026-01-01", end_date = "2026-12-31" });
        using var badDate = await http.PostAsJsonAsync(FiscalYearsRoot, new { year_code = "FY1", start_date = "yesterday", end_date = "2026-12-31" });
        using var wrongType = await http.PostAsJsonAsync(FiscalYearsRoot, new { year_code = 5, start_date = "2026-01-01", end_date = "2026-12-31" });

        Assert.All(new[] { empty, backwards, tooLong, badDate, wrongType }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["end_date", "start_date", "year_code"], (await empty.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await backwards.ReadJsonAsync()).GetProperty("errors").TryGetProperty("end_date", out _));
        Assert.True((await tooLong.ReadJsonAsync()).GetProperty("errors").TryGetProperty("year_code", out _));
        Assert.True((await badDate.ReadJsonAsync()).GetProperty("errors").TryGetProperty("start_date", out _));
        Assert.True((await wrongType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("year_code", out _));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesTheYearOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("FyIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "fy-" + Guid.NewGuid().ToString("N");
        var body = new { year_code = "FY2026", start_date = "2026-01-01", end_date = "2026-12-31" };

        using var first = await http.PostIdempotentAsync(FiscalYearsRoot, body, key);
        using var replay = await http.PostIdempotentAsync(FiscalYearsRoot, body, key);
        var list = await http.ReadDataAsync(FiscalYearsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task List_PagesSortsAndFiltersWithTheGrid()
    {
        var world = await factory.SeedLedgerWorldAsync("FyList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        foreach (var year in new[] { 2025, 2026, 2027 })
        {
            _ = await http.CreateFiscalYearAsync(year);
        }

        var all = await http.ReadDataAsync(FiscalYearsRoot);
        using var page = await http.GetAtAsync(FiscalYearsRoot + "?per_page=2&page=2");
        var closed = await http.ReadDataAsync(FiscalYearsRoot + "?filter[status]=closed");
        using var values = await http.GetAtAsync(FiscalYearsRoot + "?grid_values=status");
        var meta = (await page.ReadJsonAsync()).GetProperty("meta");

        Assert.Equal(["FY2027", "FY2026", "FY2025"], all.EnumerateArray().Select(y => y.GetProperty("year_code").GetString()));
        Assert.Equal((2, 3, 2, 2), (meta.GetProperty("per_page").GetInt32(), meta.GetProperty("total").GetInt32(), meta.GetProperty("last_page").GetInt32(), meta.GetProperty("current_page").GetInt32()));
        Assert.Equal(0, closed.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task List_ShowsThePeriodsOfEachYear()
    {
        var world = await factory.SeedLedgerWorldAsync("FyListPeriods");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await http.CreateFiscalYearAsync(2026);
        _ = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 2);
        _ = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 1);

        var list = await http.ReadDataAsync(FiscalYearsRoot);

        Assert.Equal([1, 2], list[0].GetProperty("periods").EnumerateArray().Select(p => p.GetProperty("period_number").GetInt32()));
    }

    [Fact]
    public async Task Show_ReturnsTheYearWithItsPeriodsAnd404ForAnUnknownOne()
    {
        var world = await factory.SeedLedgerWorldAsync("FyShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await http.CreateFiscalYearAsync(2026);
        _ = await http.CreateFiscalPeriodAsync(year.Id(), 2026, 1);

        using var shown = await http.GetAtAsync($"{FiscalYearsRoot}/{year.Id()}");
        using var unknown = await http.GetAtAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}");
        using var malformed = await http.GetAtAsync($"{FiscalYearsRoot}/not-a-guid");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(1, data.GetProperty("periods").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
    }

    [Fact]
    public async Task Close_IsRefusedWhilePeriodsAreOpenAndWorksOnceTheyAreClosed()
    {
        var world = await factory.SeedLedgerWorldAsync("FyClose");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await CreateYearWithClosedPeriodsAsync(http, 2026, closePeriods: false);

        using var refused = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        await ClosePeriodsAsync(http, year);
        using var closed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        using var again = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        using var shown = await http.GetAtAsync($"{FiscalYearsRoot}/{year}");
        var run = (await closed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(("year_end", "completed"), (run.GetProperty("closing_type").GetString(), run.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Equal("closed", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Close_Answers404ForAnUnknownYear()
    {
        var world = await factory.SeedLedgerWorldAsync("FyCloseUnknown");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/close", new { });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Reopen_ReopensAClosedYearWithAReason()
    {
        var world = await factory.SeedLedgerWorldAsync("FyReopen");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await CreateClosedYearAsync(http, 2026);

        using var reopened = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/reopen", new { reason = "Audit adjustments" });
        var data = (await reopened.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.Equal(("open", "Audit adjustments"), (data.GetProperty("status").GetString(), data.GetProperty("reopen_reason").GetString()));
    }

    [Fact]
    public async Task Reopen_ValidatesTheReasonAndTheStateOfTheYear()
    {
        var world = await factory.SeedLedgerWorldAsync("FyReopenBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await http.CreateFiscalYearAsync(2025)).Id();
        var closed = await CreateClosedYearAsync(http, 2026);

        using var noReason = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/reopen", new { });
        using var noBody = await http.PostAsync(new Uri($"{FiscalYearsRoot}/{closed}/reopen", UriKind.Relative), content: null);
        using var shortReason = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/reopen", new { reason = "ab" });
        using var wrongType = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/reopen", new { reason = 12 });
        using var notClosed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/reopen", new { reason = "Because" });
        using var unknown = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/reopen", new { reason = "Because" });
        using var unknownInvalid = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/reopen", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.True((await noReason.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reason", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownInvalid.StatusCode);
    }

    [Fact]
    public async Task ApproveAgm_LocksAClosedYearAndBlocksAReopen()
    {
        var world = await factory.SeedLedgerWorldAsync("FyAgm");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await CreateClosedYearAsync(http, 2026);

        using var approved = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/approve-agm", new { resolution_reference = "AGM-2027" });
        using var reopen = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/reopen", new { reason = "Too late" });
        var data = (await approved.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.True(data.GetProperty("is_locked").GetBoolean());
        Assert.Equal("AGM-2027", data.GetProperty("agm_resolution_reference").GetString());
        Assert.Equal(HttpStatusCode.Conflict, reopen.StatusCode);
    }

    [Fact]
    public async Task ApproveAgm_AcceptsNoBodyAndRejectsBadInputAndStates()
    {
        var world = await factory.SeedLedgerWorldAsync("FyAgmBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await http.CreateFiscalYearAsync(2025)).Id();
        var closed = await CreateClosedYearAsync(http, 2026);

        using var tooLong = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/approve-agm", new { resolution_reference = new string('r', 191) });
        using var notClosed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/approve-agm", new { });
        using var unknown = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/approve-agm", new { });
        using var noBody = await http.PostAsync(new Uri($"{FiscalYearsRoot}/{closed}/approve-agm", UriKind.Relative), content: null);
        using var again = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/approve-agm", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notClosed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.OK, noBody.StatusCode);
        // Approving an approved year again changes nothing
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
    }

    [Fact]
    public async Task CarryForward_NeedsAClosedYearAndShowsNoEntryWithoutJournals()
    {
        var world = await factory.SeedLedgerWorldAsync("FyCarry");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await http.CreateFiscalYearAsync(2025)).Id();
        var closed = await CreateClosedYearAsync(http, 2026);

        using var refused = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/carry-forward", new { });
        using var carried = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{closed}/carry-forward", new { });
        using var unknown = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/carry-forward", new { });
        var data = (await carried.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, carried.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task ClosingWorkflow_ReportsTheStagesAndRunsThemInOrder()
    {
        var world = await factory.SeedLedgerWorldAsync("FyWorkflow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = await CreateYearWithClosedPeriodsAsync(http, 2026, closePeriods: true);

        using var status = await http.GetAtAsync($"{FiscalYearsRoot}/{year}/closing-workflow");
        using var outOfOrder = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/closing-workflow/stages/2", new { });
        using var first = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/closing-workflow/stages/1", new { });
        using var firstAgain = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/closing-workflow/stages/1", new { });
        using var tax = await http.GetAtAsync($"{FiscalYearsRoot}/{year}/closing-workflow?ledger=tax");
        var data = (await status.ReadJsonAsync()).GetProperty("data");
        var taxData = (await tax.ReadJsonAsync()).GetProperty("data");
        var run = (await first.ReadJsonAsync()).GetProperty("data");
        var replay = (await firstAgain.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
        Assert.Equal(("01", "statutory", 4), (data.GetProperty("ledger").GetString(), data.GetProperty("ledger_type").GetString(), data.GetProperty("stages").GetArrayLength()));
        Assert.Equal(HttpStatusCode.Conflict, outOfOrder.StatusCode);
        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.False(run.GetProperty("already_completed").GetBoolean());
        Assert.Equal("completed", run.GetProperty("stage").GetProperty("status").GetString());
        Assert.True(replay.GetProperty("already_completed").GetBoolean());
        Assert.Equal(("02", "tax"), (taxData.GetProperty("ledger").GetString(), taxData.GetProperty("ledger_type").GetString()));
    }

    [Fact]
    public async Task ClosingWorkflow_RejectsAnUnknownLedgerYearAndStage()
    {
        var world = await factory.SeedLedgerWorldAsync("FyWorkflowBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var open = (await http.CreateFiscalYearAsync(2026)).Id();

        using var badLedger = await http.GetAtAsync($"{FiscalYearsRoot}/{open}/closing-workflow?ledger=99");
        using var badLedgerRun = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/closing-workflow/stages/1", new { ledger = "x" });
        using var wrongTypeLedger = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/closing-workflow/stages/1", new { ledger = 5 });
        using var unknownYear = await http.GetAtAsync($"{FiscalYearsRoot}/{Guid.NewGuid()}/closing-workflow");
        using var unknownStage = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/closing-workflow/stages/9", new { });
        using var lockedEmpty = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{open}/closing-workflow/stages/1", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLedger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLedgerRun.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypeLedger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownYear.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownStage.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lockedEmpty.StatusCode);
    }

    [Fact]
    public async Task EveryEndpoint_IsIsolatedPerTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("FyIsolation");
        var other = await factory.SeedLedgerWorldAsync("FyIsolationOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();

        var foreignList = await otherHttp.ReadDataAsync(FiscalYearsRoot);
        using var show = await otherHttp.GetAtAsync($"{FiscalYearsRoot}/{year}");
        using var close = await otherHttp.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        using var reopen = await otherHttp.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/reopen", new { reason = "Because" });
        using var agm = await otherHttp.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/approve-agm", new { });
        using var carry = await otherHttp.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/carry-forward", new { });
        using var workflow = await otherHttp.GetAtAsync($"{FiscalYearsRoot}/{year}/closing-workflow");
        using var stage = await otherHttp.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/closing-workflow/stages/1", new { });
        using var sameCode = await otherHttp.PostAsJsonAsync(FiscalYearsRoot, new { year_code = "FY2026", start_date = "2026-01-01", end_date = "2026-12-31" });

        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.All(new[] { show, close, reopen, agm, carry, workflow, stage }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(HttpStatusCode.Created, sameCode.StatusCode);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("FyAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await owner.CreateFiscalYearAsync(2026)).Id();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var body = new { year_code = "FY2030", start_date = "2030-01-01", end_date = "2030-12-31" };
        var item = $"{FiscalYearsRoot}/{year}";

        using var anonymousList = await anonymous.GetAtAsync(FiscalYearsRoot);
        using var anonymousCreate = await anonymous.PostAsJsonAsync(FiscalYearsRoot, body);
        using var anonymousClose = await anonymous.PostAsJsonAsync(item + "/close", new { });
        using var deniedList = await denied.GetAtAsync(FiscalYearsRoot);
        using var deniedShow = await denied.GetAtAsync(item);
        using var deniedWorkflow = await denied.GetAtAsync(item + "/closing-workflow");
        using var readerList = await reader.GetAtAsync(FiscalYearsRoot);
        using var readerShow = await reader.GetAtAsync(item);
        using var readerWorkflow = await reader.GetAtAsync(item + "/closing-workflow");

        Assert.All(new[] { anonymousList, anonymousCreate, anonymousClose }, r => Assert.Equal(HttpStatusCode.Unauthorized, r.StatusCode));
        Assert.All(new[] { deniedList, deniedShow, deniedWorkflow }, r => Assert.Equal(HttpStatusCode.Forbidden, r.StatusCode));
        Assert.All(new[] { readerList, readerShow, readerWorkflow }, r => Assert.Equal(HttpStatusCode.OK, r.StatusCode));
        foreach (var path in new[] { string.Empty, "/close", "/reopen", "/approve-agm", "/carry-forward", "/closing-workflow/stages/1" })
        {
            using var denyWrite = await denied.PostAsJsonAsync(item + path, new { year_code = "x", reason = "Because" });
            using var readerWrite = await reader.PostAsJsonAsync(path.Length == 0 ? FiscalYearsRoot : item + path, new { year_code = "x", reason = "Because" });
            Assert.Equal(HttpStatusCode.Forbidden, readerWrite.StatusCode);
            Assert.True(denyWrite.StatusCode is HttpStatusCode.Forbidden or HttpStatusCode.NotFound or HttpStatusCode.MethodNotAllowed);
        }
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);
        var id = Guid.CreateVersion7();

        using var create = await client.PostAsJsonAsync(FiscalYearsRoot, new { });
        using var close = await client.PostAsJsonAsync($"{FiscalYearsRoot}/{id}/close", new { });
        using var reopen = await client.PostAsJsonAsync($"{FiscalYearsRoot}/{id}/reopen", new { });
        using var agm = await client.PostAsJsonAsync($"{FiscalYearsRoot}/{id}/approve-agm", new { });
        using var carry = await client.PostAsJsonAsync($"{FiscalYearsRoot}/{id}/carry-forward", new { });
        using var stage = await client.PostAsJsonAsync($"{FiscalYearsRoot}/{id}/closing-workflow/stages/1", new { });

        Assert.All(new[] { create, close, reopen, agm, carry, stage }, r => Assert.Equal(419, (int)r.StatusCode));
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

    private static async Task<string> CreateYearWithClosedPeriodsAsync(HttpClient http, int calendarYear, bool closePeriods)
    {
        var year = (await http.CreateFiscalYearAsync(calendarYear)).Id();
        for (var number = 1; number <= 12; number++)
        {
            _ = await http.CreateFiscalPeriodAsync(year, calendarYear, number);
        }

        if (closePeriods)
        {
            await ClosePeriodsAsync(http, year);
        }

        return year;
    }

    private static async Task<string> CreateClosedYearAsync(HttpClient http, int calendarYear)
    {
        var year = await CreateYearWithClosedPeriodsAsync(http, calendarYear, closePeriods: true);
        using var closed = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        return year;
    }
}
