// <copyright file="LedgerFiscalPeriodsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerFiscalPeriodsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Create_Returns201WithAnOpenPeriod()
    {
        var world = await factory.SeedLedgerWorldAsync("FpCreate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();

        using var response = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 1, period_name = "January", start_date = "2026-01-01", end_date = "2026-01-31" });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal((year, 1, "January", "2026-01-01", "2026-01-31", "open", false), (data.GetProperty("fiscal_year_id").GetString(), data.GetProperty("period_number").GetInt32(), data.GetProperty("period_name").GetString(), data.GetProperty("start_date").GetString(), data.GetProperty("end_date").GetString(), data.GetProperty("status").GetString(), data.GetProperty("is_fiduciary_locked").GetBoolean()));
    }

    [Fact]
    public async Task Create_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("FpInvalid");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();

        using var empty = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { });
        using var unknownYear = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = Guid.NewGuid(), period_number = 1, period_name = "x", start_date = "2026-01-01", end_date = "2026-01-31" });
        using var number = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 14, period_name = "x", start_date = "2026-01-01", end_date = "2026-01-31" });
        using var backwards = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 1, period_name = "x", start_date = "2026-02-01", end_date = "2026-01-31" });
        using var tooLong = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 1, period_name = new string('p', 101), start_date = "2026-01-01", end_date = "2026-01-31" });
        using var wrongTypes = await http.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = "nope", period_number = "one", period_name = 5, start_date = "x", end_date = "y" });

        Assert.All(new[] { empty, unknownYear, number, backwards, tooLong, wrongTypes }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.Equal(["end_date", "fiscal_year_id", "period_name", "period_number", "start_date"], (await empty.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.True((await unknownYear.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fiscal_year_id", out _));
        Assert.True((await number.ReadJsonAsync()).GetProperty("errors").TryGetProperty("period_number", out _));
        Assert.True((await backwards.ReadJsonAsync()).GetProperty("errors").TryGetProperty("end_date", out _));
        Assert.True((await tooLong.ReadJsonAsync()).GetProperty("errors").TryGetProperty("period_name", out _));
    }

    [Fact]
    public async Task Create_WithAnIdempotencyKey_CreatesThePeriodOnlyOnce()
    {
        var world = await factory.SeedLedgerWorldAsync("FpIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();
        var key = "fp-" + Guid.NewGuid().ToString("N");
        var body = new { fiscal_year_id = year, period_number = 1, period_name = "January", start_date = "2026-01-01", end_date = "2026-01-31" };

        using var first = await http.PostIdempotentAsync(FiscalPeriodsRoot, body, key);
        using var replay = await http.PostIdempotentAsync(FiscalPeriodsRoot, body, key);
        var list = await http.ReadDataAsync(FiscalPeriodsRoot);

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
        Assert.Equal(1, list.GetArrayLength());
    }

    [Fact]
    public async Task List_FiltersByYearAndOrdersByNumber()
    {
        var world = await factory.SeedLedgerWorldAsync("FpList");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = (await http.CreateFiscalYearAsync(2025)).Id();
        var second = (await http.CreateFiscalYearAsync(2026)).Id();
        _ = await http.CreateFiscalPeriodAsync(second, 2026, 3);
        _ = await http.CreateFiscalPeriodAsync(second, 2026, 1);
        _ = await http.CreateFiscalPeriodAsync(first, 2025, 1);

        var all = await http.ReadDataAsync(FiscalPeriodsRoot);
        var ofSecond = await http.ReadDataAsync($"{FiscalPeriodsRoot}?fiscal_year_id={second}");
        var unknown = await http.ReadDataAsync($"{FiscalPeriodsRoot}?fiscal_year_id={Guid.NewGuid()}");
        var malformed = await http.ReadDataAsync($"{FiscalPeriodsRoot}?fiscal_year_id=nope");

        Assert.Equal(3, all.GetArrayLength());
        Assert.Equal([1, 3], ofSecond.EnumerateArray().Select(p => p.GetProperty("period_number").GetInt32()));
        Assert.Equal(0, unknown.GetArrayLength());
        Assert.Equal(0, malformed.GetArrayLength());
    }

    [Fact]
    public async Task Show_ReturnsThePeriodAnd404ForAnUnknownOne()
    {
        var world = await factory.SeedLedgerWorldAsync("FpShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);

        using var shown = await http.GetAtAsync($"{FiscalPeriodsRoot}/{period}");
        using var unknown = await http.GetAtAsync($"{FiscalPeriodsRoot}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        Assert.Equal(period, (await shown.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task CloseAndReopen_ChangeTheStatus()
    {
        var world = await factory.SeedLedgerWorldAsync("FpCloseReopen");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);

        using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        using var closedAgain = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        using var reopened = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/reopen", new { reason = "Late supplier invoice" });

        Assert.Equal("closed", (await closed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, closedAgain.StatusCode);
        Assert.Equal("open", (await reopened.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Close_IsRefusedWhileABlockingTaskIsOpen()
    {
        var world = await factory.SeedLedgerWorldAsync("FpCloseBlocked");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);
        _ = await AddTaskAsync(http, period, new { title = "Sign off" });

        using var refused = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });

        Assert.Equal(HttpStatusCode.Conflict, refused.StatusCode);
    }

    [Fact]
    public async Task Reopen_IsRefusedWhenTheYearIsClosed()
    {
        var world = await factory.SeedLedgerWorldAsync("FpReopenClosedYear");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();
        string? last = null;
        for (var number = 1; number <= 12; number++)
        {
            last = (await http.CreateFiscalPeriodAsync(year, 2026, number)).Id();
            using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{last}/close", new { });
            Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        }

        using var closeYear = await http.PostAsJsonAsync($"{FiscalYearsRoot}/{year}/close", new { });
        using var reopen = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{last}/reopen", new { });

        Assert.Equal(HttpStatusCode.OK, closeYear.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, reopen.StatusCode);
    }

    [Fact]
    public async Task CloseAndReopen_Answer404ForAnUnknownPeriod()
    {
        var world = await factory.SeedLedgerWorldAsync("FpUnknown");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var id = Guid.NewGuid();

        using var close = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close", new { });
        using var reopen = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/reopen", new { });
        using var checklist = await http.GetAtAsync($"{FiscalPeriodsRoot}/{id}/close-checklist");
        using var addTask = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close-tasks", new { title = "x" });
        using var status = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close-tasks/{Guid.NewGuid()}/status", new { status = "done" });

        Assert.All(new[] { close, reopen, checklist, addTask, status }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
    }

    [Fact]
    public async Task Checklist_ShowsTheChecksAndTheTasks()
    {
        var world = await factory.SeedLedgerWorldAsync("FpChecklist");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);

        using var empty = await http.GetAtAsync($"{FiscalPeriodsRoot}/{period}/close-checklist");
        _ = await AddTaskAsync(http, period, new { title = "Sign off" });
        using var withTask = await http.GetAtAsync($"{FiscalPeriodsRoot}/{period}/close-checklist");
        var emptyData = (await empty.ReadJsonAsync()).GetProperty("data");
        var taskData = (await withTask.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.True(emptyData.GetProperty("can_close").GetBoolean());
        Assert.Equal(6, emptyData.GetProperty("checks").GetArrayLength());
        Assert.False(taskData.GetProperty("can_close").GetBoolean());
        Assert.Equal(1, taskData.GetProperty("tasks").GetArrayLength());
    }

    [Fact]
    public async Task AddTask_Returns201AndKeepsTheOptionalFields()
    {
        var world = await factory.SeedLedgerWorldAsync("FpAddTask");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);

        using var minimal = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { title = "Sign off" });
        using var full = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { title = "Review", description = "Look", is_blocking = false });
        var minimalData = (await minimal.ReadJsonAsync()).GetProperty("data");
        var fullData = (await full.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, minimal.StatusCode);
        Assert.Equal((true, "open"), (minimalData.GetProperty("is_blocking").GetBoolean(), minimalData.GetProperty("status").GetString()));
        Assert.Equal(("Look", false), (fullData.GetProperty("description").GetString(), fullData.GetProperty("is_blocking").GetBoolean()));
    }

    [Fact]
    public async Task AddTask_RejectsInvalidFieldsAndAClosedPeriod()
    {
        var world = await factory.SeedLedgerWorldAsync("FpAddTaskBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);
        var closed = await CreatePeriodAsync(http, 2027);
        using var closing = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{closed}/close", new { });

        using var empty = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { });
        using var tooLong = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { title = new string('t', 191), description = new string('d', 1001) });
        using var wrongTypes = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { title = 5, is_blocking = "yes" });
        using var locked = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{closed}/close-tasks", new { title = "Late" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("title", out _));
        Assert.Equal(["description", "title"], (await tooLong.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
    }

    [Fact]
    public async Task UpdateTaskStatus_CompletesWaivesAndReopensATask()
    {
        var world = await factory.SeedLedgerWorldAsync("FpTaskStatus");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);
        var task = await AddTaskAsync(http, period, new { title = "Sign off" });
        var path = $"{FiscalPeriodsRoot}/{period}/close-tasks/{task}/status";

        using var done = await http.PostAsJsonAsync(path, new { status = "done", note = "All good" });
        using var waived = await http.PostAsJsonAsync(path, new { status = "waived", note = "Not needed" });
        using var reopened = await http.PostAsJsonAsync(path, new { status = "open" });
        using var closes = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        var doneData = (await done.ReadJsonAsync()).GetProperty("data");
        var reopenedData = (await reopened.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.Equal(("done", "All good"), (doneData.GetProperty("status").GetString(), doneData.GetProperty("completion_note").GetString()));
        Assert.NotEqual(JsonValueKind.Null, doneData.GetProperty("completed_at").ValueKind);
        Assert.Equal("waived", (await waived.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, reopenedData.GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, closes.StatusCode);
    }

    [Fact]
    public async Task UpdateTaskStatus_ValidatesTheInputAndTheReferences()
    {
        var world = await factory.SeedLedgerWorldAsync("FpTaskStatusBad");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(http);
        var other = await CreatePeriodAsync(http, 2027);
        var task = await AddTaskAsync(http, period, new { title = "Sign off" });
        var path = $"{FiscalPeriodsRoot}/{period}/close-tasks/{task}/status";

        using var missing = await http.PostAsJsonAsync(path, new { });
        using var invalid = await http.PostAsJsonAsync(path, new { status = "finished" });
        using var waivedNoNote = await http.PostAsJsonAsync(path, new { status = "waived" });
        using var longNote = await http.PostAsJsonAsync(path, new { status = "done", note = new string('n', 1001) });
        using var unknownTask = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks/{Guid.NewGuid()}/status", new { status = "done" });
        using var foreignPeriodTask = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{other}/close-tasks/{task}/status", new { status = "done" });
        using var closing = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        using var settled = await http.PostAsJsonAsync(path, new { status = "done" });
        using var closed = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        using var afterClose = await http.PostAsJsonAsync(path, new { status = "open" });

        Assert.All(new[] { missing, invalid, waivedNoNote, longNote }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("status", out _));
        Assert.True((await waivedNoNote.ReadJsonAsync()).GetProperty("errors").TryGetProperty("note", out _));
        Assert.Equal(HttpStatusCode.NotFound, unknownTask.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignPeriodTask.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, closing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, settled.StatusCode);
        Assert.Equal(HttpStatusCode.OK, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, afterClose.StatusCode);
    }

    [Fact]
    public async Task EveryEndpoint_IsIsolatedPerTenant()
    {
        var world = await factory.SeedLedgerWorldAsync("FpIsolation");
        var other = await factory.SeedLedgerWorldAsync("FpIsolationOther");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var year = (await http.CreateFiscalYearAsync(2026)).Id();
        var period = (await http.CreateFiscalPeriodAsync(year, 2026, 1)).Id();
        var task = await AddTaskAsync(http, period, new { title = "Sign off" });

        var foreignList = await otherHttp.ReadDataAsync(FiscalPeriodsRoot);
        var foreignFiltered = await otherHttp.ReadDataAsync($"{FiscalPeriodsRoot}?fiscal_year_id={year}");
        using var show = await otherHttp.GetAtAsync($"{FiscalPeriodsRoot}/{period}");
        using var close = await otherHttp.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close", new { });
        using var reopen = await otherHttp.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/reopen", new { });
        using var checklist = await otherHttp.GetAtAsync($"{FiscalPeriodsRoot}/{period}/close-checklist");
        using var addTask = await otherHttp.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks", new { title = "x" });
        using var status = await otherHttp.PostAsJsonAsync($"{FiscalPeriodsRoot}/{period}/close-tasks/{task}/status", new { status = "done" });
        using var intoForeignYear = await otherHttp.PostAsJsonAsync(FiscalPeriodsRoot, new { fiscal_year_id = year, period_number = 2, period_name = "x", start_date = "2026-02-01", end_date = "2026-02-28" });

        Assert.Equal(0, foreignList.GetArrayLength());
        Assert.Equal(0, foreignFiltered.GetArrayLength());
        Assert.All(new[] { show, close, reopen, checklist, addTask, status }, r => Assert.Equal(HttpStatusCode.NotFound, r.StatusCode));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, intoForeignYear.StatusCode);
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("FpAccess");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = await CreatePeriodAsync(owner);
        var task = await AddTaskAsync(owner, period, new { title = "Sign off" });
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var item = $"{FiscalPeriodsRoot}/{period}";
        var writes = new[] { FiscalPeriodsRoot, item + "/close", item + "/reopen", item + "/close-tasks", $"{item}/close-tasks/{task}/status" };
        var reads = new[] { FiscalPeriodsRoot, item, item + "/close-checklist" };
        var body = new { title = "x", status = "done" };

        foreach (var path in reads)
        {
            using var anonymousRead = await anonymous.GetAtAsync(path);
            using var deniedRead = await denied.GetAtAsync(path);
            using var readerRead = await reader.GetAtAsync(path);
            Assert.Equal(HttpStatusCode.Unauthorized, anonymousRead.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, deniedRead.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readerRead.StatusCode);
        }

        foreach (var path in writes)
        {
            using var anonymousWrite = await anonymous.PostAsJsonAsync(path, body);
            using var deniedWrite = await denied.PostAsJsonAsync(path, body);
            using var readerWrite = await reader.PostAsJsonAsync(path, body);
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

        using var create = await client.PostAsJsonAsync(FiscalPeriodsRoot, new { });
        using var close = await client.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close", new { });
        using var reopen = await client.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/reopen", new { });
        using var addTask = await client.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close-tasks", new { });
        using var status = await client.PostAsJsonAsync($"{FiscalPeriodsRoot}/{id}/close-tasks/{id}/status", new { });

        Assert.All(new[] { create, close, reopen, addTask, status }, r => Assert.Equal(419, (int)r.StatusCode));
    }

    private static async Task<string> CreatePeriodAsync(HttpClient http, int year = 2026)
    {
        var fiscalYear = (await http.CreateFiscalYearAsync(year)).Id();
        return (await http.CreateFiscalPeriodAsync(fiscalYear, year, 1)).Id();
    }

    private static async Task<string> AddTaskAsync(HttpClient http, string periodId, object body)
    {
        using var response = await http.PostAsJsonAsync($"{FiscalPeriodsRoot}/{periodId}/close-tasks", body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }
}
