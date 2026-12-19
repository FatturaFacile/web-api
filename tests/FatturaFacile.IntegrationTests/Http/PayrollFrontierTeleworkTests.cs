// <copyright file="PayrollFrontierTeleworkTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Globalization;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The teleworking ledger, the notices, the planned period check and the Art. 165 PDF of the payroll module over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollFrontierTeleworkTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root;

    /// <summary>Days are saved, replaced, read back and validated.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Logs_AreSaved_Replaced_AndRead()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTeleworkLogs");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var url = $"{Root}/frontier-workers/{anna}/telework-logs";
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var saved = await owner.PutAsJsonAsync(url, new
        {
            year = 2026,
            logs = new object[]
            {
                new { work_date = "2026-03-02", location = "swiss_office" },
                new { work_date = "2026-03-03", location = "italy_remote", day_fraction = 0.5, note = "Home" },
            },
        });
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        using var replaced = await owner.PutAsJsonAsync(url, new { year = 2026, logs = new object[] { new { work_date = "2026-03-03", location = "swiss_office" } } });
        using var listed = await owner.GetAsync($"{url}?year=2026");
        var listedData = (await listed.ReadJsonAsync()).GetProperty("data");
        using var otherYear = await owner.GetAsync($"{url}?year=2025");
        using var defaultYear = await owner.GetAsync(url);
        var stored = await factory.ReadWorkLogsAsync(anna);

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(2, data.GetProperty("logs").GetArrayLength());
        Assert.Equal("manual", data.GetProperty("logs")[1].GetProperty("source").GetString());
        Assert.Equal("Home", data.GetProperty("logs")[1].GetProperty("note").GetString());
        Assert.Equal(0.5d, data.GetProperty("summary").GetProperty("remote_days").GetDouble());
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        Assert.Equal(2, listedData.GetProperty("logs").GetArrayLength());
        Assert.Equal("swiss_office", listedData.GetProperty("logs")[1].GetProperty("location").GetString());
        Assert.Equal(0d, listedData.GetProperty("summary").GetProperty("remote_days").GetDouble());
        Assert.Equal(2, stored.Count);
        Assert.Equal(0, (await otherYear.ReadJsonAsync()).GetProperty("data").GetProperty("logs").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, defaultYear.StatusCode);

        using var empty = await owner.PutAsJsonAsync(url, new { year = 2026, logs = Array.Empty<object>() });
        using var missing = await owner.PutAsJsonAsync(url, new { });
        using var badYear = await owner.PutAsJsonAsync(url, new { year = 2023, logs = new object[] { new { work_date = "2023-03-03", location = "swiss_office" } } });
        using var notArray = await owner.PutAsJsonAsync(url, new { year = 2026, logs = "x" });
        using var nullLogs = await owner.PutAsJsonAsync(url, new { year = 2026, logs = (object?)null });
        using var items = await owner.PutAsJsonAsync(url, new
        {
            year = 2026,
            logs = new object?[]
            {
                new { work_date = "2026-04-01", location = "swiss_office" },
                new { work_date = "2026-04-01", location = "mars", day_fraction = 2, note = new string('n', 256) },
                new { work_date = "2025-04-01", location = "swiss_office" },
                new { location = "swiss_office" },
                new { work_date = "2026-04-05" },
                "text",
                new { work_date = "2026-04-07", location = "italy_remote", day_fraction = 0.1 },
            },
        });
        var errors = await items.ReadJsonAsync();
        using var tooMany = await owner.PutAsJsonAsync(url, new { year = 2026, logs = Enumerable.Range(0, 367).Select(i => new { work_date = new DateOnly(2026, 1, 1).AddDays(i % 365).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), location = "swiss_office" }).ToArray() });
        using var unknown = await owner.PutAsJsonAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/telework-logs", new { year = 2026, logs = new object[] { new { work_date = "2026-03-03", location = "swiss_office" } } });
        using var forbidden = await member.PutAsJsonAsync(url, new { year = 2026, logs = new object[] { new { work_date = "2026-03-03", location = "swiss_office" } } });
        using var forbiddenRead = await member.GetAsync(url);
        using var unauthorized = await anonymous.GetAsync(url);
        using var badQuery = await owner.GetAsync($"{url}?year=1999");
        using var missingEmployee = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/telework-logs");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notArray.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullLogs.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, items.StatusCode);
        Assert.True(errors.HasError("logs.1.work_date"));
        Assert.True(errors.HasError("logs.1.location"));
        Assert.True(errors.HasError("logs.1.day_fraction"));
        Assert.True(errors.HasError("logs.1.note"));
        Assert.True(errors.HasError("logs.2.work_date"));
        Assert.True(errors.HasError("logs.3.work_date"));
        Assert.True(errors.HasError("logs.4.location"));
        Assert.True(errors.HasError("logs.5.work_date"));
        Assert.True(errors.HasError("logs.6.day_fraction"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenRead.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badQuery.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingEmployee.StatusCode);
    }

    /// <summary>The import adds the clocked days and the remote days, keeps the days typed in and updates the earlier imports.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Import_BringsInTheAttendance()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTeleworkImport");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedClockedDaysAsync(world.Tenant, anna, ("2026-03-02", 480, "office"), ("2026-03-03", 200, "remote"), ("2026-03-04", 60, null), ("2026-03-05", 480, "office"));
        await factory.SeedWorkLogsAsync(world.Tenant, anna, ("2026-03-05", "business_travel_ch", 1m));
        await factory.SeedRemoteDaysAsync(world.Tenant, anna, ("2026-03-06", 1m));
        var url = $"{Root}/frontier-workers/{anna}/telework-logs/import-attendance";
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var first = await owner.PostAsync($"{url}?year=2026", content: null);
        var firstData = (await first.ReadJsonAsync()).GetProperty("data");
        var days = firstData.GetProperty("ledger").GetProperty("logs").EnumerateArray().ToDictionary(d => d.GetProperty("work_date").GetString()!);
        await factory.SeedRemoteDaysAsync(world.Tenant, anna, ("2026-03-02", 1m));
        using var second = await owner.PostAsJsonAsync(url, new { year = 2026 });
        var secondData = (await second.ReadJsonAsync()).GetProperty("data");
        using var third = await owner.PostAsync($"{url}?year=2026", new StringContent("{}", Encoding.UTF8, "application/json"));
        var thirdData = (await third.ReadJsonAsync()).GetProperty("data");
        using var noUser = await owner.PostAsync($"{Root}/frontier-workers/{ben}/telework-logs/import-attendance?year=2026", content: null);
        var noUserData = (await noUser.ReadJsonAsync()).GetProperty("data");
        using var badYear = await owner.PostAsync($"{url}?year=2023", content: null);
        using var unknown = await owner.PostAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/telework-logs/import-attendance", content: null);
        using var forbidden = await member.PostAsync($"{url}?year=2026", content: null);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(4, firstData.GetProperty("created").GetInt32());
        Assert.Equal(1, firstData.GetProperty("skipped").GetInt32());
        Assert.Equal(0, firstData.GetProperty("updated").GetInt32());
        Assert.Equal("swiss_office", days["2026-03-02"].GetProperty("location").GetString());
        Assert.Equal("attendance", days["2026-03-02"].GetProperty("source").GetString());
        Assert.Equal("italy_remote", days["2026-03-03"].GetProperty("location").GetString());
        Assert.Equal(0.5d, days["2026-03-03"].GetProperty("day_fraction").GetDouble());
        Assert.Equal(0.25d, days["2026-03-04"].GetProperty("day_fraction").GetDouble());
        Assert.Equal("business_travel_ch", days["2026-03-05"].GetProperty("location").GetString());
        Assert.Equal("italy_remote", days["2026-03-06"].GetProperty("location").GetString());
        Assert.Equal(1, secondData.GetProperty("updated").GetInt32());
        Assert.Equal(0, secondData.GetProperty("created").GetInt32());
        Assert.Equal(0, thirdData.GetProperty("updated").GetInt32());
        Assert.Equal(1, thirdData.GetProperty("skipped").GetInt32());
        Assert.Equal(0, noUserData.GetProperty("created").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A notice is recorded for a worker at the warning level and not below it.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Notice_IsRecorded_OnlyFromTheWarningLevel()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTeleworkNotice");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        await factory.SeedWorkLogsAsync(world.Tenant, ben, PayrollTeleworkSupport.RemoteWeekdays("2026-01-05", 53));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var below = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-notices", new { year = 2026, message = "Hello" });
        var belowData = (await below.ReadJsonAsync()).GetProperty("data");
        using var above = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{ben}/telework-notices", new { year = 2026, message = "Mind the 25 %." });
        var aboveData = (await above.ReadJsonAsync()).GetProperty("data");
        using var invalid = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{ben}/telework-notices", new { message = new string('m', 501) });
        var errors = await invalid.ReadJsonAsync();
        using var badYear = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{ben}/telework-notices", new { year = 2101 });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/telework-notices", new { year = 2026 });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/frontier-workers/{ben}/telework-notices", new { year = 2026 });
        var annaNotices = await factory.ReadNoticesAsync(anna);
        var benNotices = await factory.ReadNoticesAsync(ben);

        Assert.Equal(HttpStatusCode.OK, below.StatusCode);
        Assert.False(belowData.GetProperty("sent").GetBoolean());
        Assert.Equal("ok", belowData.GetProperty("level").GetString());
        Assert.Equal(JsonValueKind.Null, belowData.GetProperty("id").ValueKind);
        Assert.Empty(annaNotices);
        Assert.Equal(HttpStatusCode.OK, above.StatusCode);
        Assert.True(aboveData.GetProperty("sent").GetBoolean());
        Assert.Equal("warning", aboveData.GetProperty("level").GetString());
        Assert.Equal("Mind the 25 %.", aboveData.GetProperty("message").GetString());
        var notice = Assert.Single(benNotices);
        Assert.Equal("warning", notice.Level);
        Assert.Equal(2026, notice.Year);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(errors.HasError("year"));
        Assert.True(errors.HasError("message"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A planned period is checked against the threshold without saving anything.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Request_IsCheckedAgainstTheThreshold()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollTeleworkRequest");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var carlo = await factory.SeedEmployeeAsync(world.Tenant, "Carlo", "Neri");
        var dora = await factory.SeedEmployeeAsync(world.Tenant, "Dora", "Gialli", hired: "2026-03-04", terminated: "2026-03-05");
        await factory.SeedWorkLogsAsync(world.Tenant, anna, ("2026-03-03", "leave_holiday", 1m), ("2026-03-04", "swiss_office", 1m));
        await factory.SeedWorkLogsAsync(world.Tenant, carlo, PayrollTeleworkSupport.RemoteWeekdays("2026-01-05", 58));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var week = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-06" });
        var weekData = (await week.ReadJsonAsync()).GetProperty("data");
        using var withWeekend = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-08", include_weekends = true });
        var weekendData = (await withWeekend.ReadJsonAsync()).GetProperty("data");
        using var breach = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{carlo}/telework-requests/validate", new { start_date = "2026-09-01", end_date = "2026-09-30" });
        var breachData = (await breach.ReadJsonAsync()).GetProperty("data");
        using var brief = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{dora}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-08" });
        var briefData = (await brief.ReadJsonAsync()).GetProperty("data");
        using var invalid = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { });
        var errors = await invalid.ReadJsonAsync();
        using var reversed = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-06", end_date = "2026-03-02" });
        using var crossYear = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-12-28", end_date = "2027-01-05" });
        using var early = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2023-12-01", end_date = "2023-12-05" });
        using var badFlag = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-06", include_weekends = "x" });
        using var nullFlag = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-06", include_weekends = (bool?)null });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-06" });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/frontier-workers/{anna}/telework-requests/validate", new { start_date = "2026-03-02", end_date = "2026-03-06" });
        var stored = await factory.ReadWorkLogsAsync(anna);

        Assert.Equal(HttpStatusCode.OK, week.StatusCode);
        Assert.Equal(4d, weekData.GetProperty("requested_days").GetDouble());
        Assert.True(weekData.GetProperty("allowed").GetBoolean());
        Assert.Equal("ok", weekData.GetProperty("level").GetString());
        Assert.Equal(4d, weekData.GetProperty("projected").GetProperty("remote_days").GetDouble());
        Assert.Equal(1d, weekData.GetProperty("current").GetProperty("ch_days").GetDouble());
        Assert.Equal(0d, weekData.GetProperty("current").GetProperty("remote_days").GetDouble());
        Assert.Equal(6d, weekendData.GetProperty("requested_days").GetDouble());
        Assert.True(breachData.GetProperty("requested_days").GetDouble() >= 20d);
        Assert.False(breachData.GetProperty("allowed").GetBoolean());
        Assert.Equal("breach", breachData.GetProperty("level").GetString());
        Assert.Equal("warning", breachData.GetProperty("current").GetProperty("level").GetString());
        Assert.Equal(2d, briefData.GetProperty("requested_days").GetDouble());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.True(errors.HasError("start_date"));
        Assert.True(errors.HasError("end_date"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFlag.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nullFlag.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(2, stored.Count);
    }

    /// <summary>The Art. 165 statement is downloaded as a PDF, frozen or not.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Statement_IsDownloaded_AsPdf()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollStatementPdf");
        var bruno = await factory.SeedEmployeeAsync(world.Tenant, "Bruno", "Neri", hired: "2024-02-01");
        await factory.SeedProfileAsync(world.Tenant, bruno, p =>
        {
            p.ResidenceCountry = "IT";
            p.WorkCanton = "TI";
            p.SwissPermitType = "G";
            p.FrontierMunicipalityIstat = "012133";
            p.FrontierStatusValidFrom = new DateOnly(2024, 2, 1);
        });
        _ = await factory.SeedPayslipAsync(world.Tenant, bruno, (2026, 1), "Final", 40_000m, ("9000", -2_000m), ("9050", -3_000m));
        var url = $"{Root}/frontier-workers/{bruno}/tax-statement-art165";
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var plain = await owner.GetAsync($"{url}/pdf?year=2026&exchange_rate=1");
        using var frozen = await owner.PostAsync($"{url}?year=2026&exchange_rate=1", new StringContent("{}", Encoding.UTF8, "application/json"));
        using var afterFreeze = await owner.GetAsync($"{url}/pdf?year=2026&exchange_rate=1");
        using var noRate = await owner.GetAsync($"{url}/pdf?year=2026");
        using var missing = await owner.GetAsync($"{Root}/frontier-workers/{Guid.NewGuid()}/tax-statement-art165/pdf?exchange_rate=1");
        using var forbidden = await member.GetAsync($"{url}/pdf?exchange_rate=1");

        Assert.Equal(HttpStatusCode.OK, plain.StatusCode);
        Assert.Equal("application/pdf", plain.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Prospetto_art165_2026.pdf", plain.Content.Headers.ContentDisposition?.FileNameStar ?? plain.Content.Headers.ContentDisposition?.FileName);
        Assert.StartsWith("%PDF", Encoding.ASCII.GetString((await plain.Content.ReadAsByteArrayAsync())[..4]), StringComparison.Ordinal);
        Assert.True(frozen.IsSuccessStatusCode);
        Assert.Equal(HttpStatusCode.OK, afterFreeze.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noRate.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
