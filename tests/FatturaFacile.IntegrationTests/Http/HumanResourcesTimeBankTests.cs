// <copyright file="HumanResourcesTimeBankTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The time bank, the payroll reconciliation, the HCM dashboard, the own shifts and the onboarding checklists over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesTimeBankTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Bank = Hr + "/time-bank";
    private const string Reconciliation = Hr + "/payroll-reconciliation";
    private const string Rules = Hr + "/overtime-rules";
    private const string Events = Hr + "/time/events";

    /// <summary>The ledger is append-only: opening balance once, adjustments, time off against the balance, and the balance follows.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeBank_Ledger_FollowsTheLines()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrBankLedger");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        var opening = await owner.CreateAsync($"{Bank}/opening-balance", new { employee_id = memberId, minutes = 600, as_of = "2020-01-01", reason = "Start of the bank" });
        using var openingAgain = await owner.PostAsJsonAsync($"{Bank}/opening-balance", new { employee_id = memberId, minutes = 10, as_of = "2020-01-02", reason = "Again" });
        var credit = await owner.CreateAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 60, date = "2020-02-01", reason = "Correction" });
        var debit = await owner.CreateAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = -30, reason = "Correction back" });
        using var zero = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 0, reason = "Nothing" });
        using var shortReason = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 5, reason = "ab" });
        using var empty = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { });
        using var stranger = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = Guid.NewGuid(), minutes = 5, reason = "Nobody" });
        using var denied = await member.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 5, reason = "Self service" });
        var timeOff = await owner.CreateAsync($"{Bank}/time-off", new { employee_id = memberId, date = "2020-03-01", minutes = 120, reason = "A day at home" });
        using var tooMuch = await owner.PostAsJsonAsync($"{Bank}/time-off", new { employee_id = memberId, date = "2020-03-02", minutes = 90000 });
        using var badTimeOff = await owner.PostAsJsonAsync($"{Bank}/time-off", new { employee_id = memberId, date = "2020-03-02", minutes = 0 });

        Assert.Equal("opening", opening.GetProperty("entry_type").GetString());
        Assert.Equal(10m, opening.GetProperty("hours").AsDecimal());
        Assert.Equal(memberId.ToString(), opening.GetProperty("employee_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, openingAgain.StatusCode);
        Assert.True((await openingAgain.ReadJsonAsync()).HasError("minutes"));
        Assert.Equal("adjustment", credit.GetProperty("entry_type").GetString());
        Assert.Equal("2020-02-01", credit.GetProperty("effective_date").GetString());
        Assert.Equal(-30, debit.GetProperty("minutes").GetInt32());
        Assert.True((await zero.ReadJsonAsync()).HasError("minutes"));
        Assert.True((await shortReason.ReadJsonAsync()).HasError("reason"));
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "minutes", "reason" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal("time_off_debit", timeOff.GetProperty("entry_type").GetString());
        Assert.Equal(-120, timeOff.GetProperty("minutes").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("minutes"));
        Assert.True((await badTimeOff.ReadJsonAsync()).HasError("minutes"));

        using var own = await member.GetAtAsync($"{Bank}/balance");
        using var byOwner = await owner.GetAtAsync($"{Bank}/balance?employee_id={memberId}");
        using var foreign = await member.GetAtAsync($"{Bank}/balance?employee_id={world.Owner}");
        using var unknown = await owner.GetAtAsync($"{Bank}/balance?employee_id={Guid.NewGuid()}");
        using var badId = await owner.GetAtAsync($"{Bank}/balance?employee_id=nobody");
        var balance = (await own.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(510, balance.GetProperty("balance_minutes").GetInt32());
        Assert.Equal(510, balance.GetProperty("ledger_minutes").GetInt32());
        Assert.Equal(0, balance.GetProperty("expired_minutes").GetInt32());
        Assert.Equal(JsonValueKind.Null, balance.GetProperty("cap_minutes").ValueKind);
        Assert.Equal(510, (await byOwner.ReadJsonAsync()).GetProperty("data").GetProperty("balance_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.Forbidden, foreign.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badId.StatusCode);

        using var ledger = await member.GetAtAsync($"{Bank}/ledger");
        using var window = await owner.GetAtAsync($"{Bank}/ledger?employee_id={memberId}&from=2020-02-01&to=2020-03-31");
        using var reversed = await owner.GetAtAsync($"{Bank}/ledger?employee_id={memberId}&from=2020-03-01&to=2020-02-01");
        using var foreignLedger = await member.GetAtAsync($"{Bank}/ledger?employee_id={world.Owner}");
        var lines = (await ledger.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4, lines.GetArrayLength());
        Assert.Equal(2, (await window.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, foreignLedger.StatusCode);
    }

    /// <summary>The cap and the lifetime are saved, the overtime of a month is converted once and within the cap, and the expired credit is booked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeBank_Settings_Conversion_AndExpiry()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrBankConversion");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);
        var eligible = await owner.CreateAsync(Rules, new { code = "OT-D", name = "Daily", basis = "daily", threshold_minutes = 480, premium_percent = 25, wage_type_code = "1010", time_bank_eligible = true, time_bank_credit_percent = 50 });
        var second = await owner.CreateAsync(Rules, new { code = "OT-E", name = "Daily two", basis = "daily", threshold_minutes = 500, premium_percent = 50 });

        using var noLimits = await owner.PutAsJsonAsync($"{Bank}/settings/{memberId}", new { });
        using var badLimits = await owner.PutAsJsonAsync($"{Bank}/settings/{memberId}", new { cap_minutes = -1, expiry_months = 500 });
        using var deniedSettings = await member.PutAsJsonAsync($"{Bank}/settings/{memberId}", new { cap_minutes = 1, expiry_months = 1 });
        using var strangerSettings = await owner.PutAsJsonAsync($"{Bank}/settings/{Guid.NewGuid()}", new { cap_minutes = 1, expiry_months = 1 });
        using var saved = await owner.PutAsJsonAsync($"{Bank}/settings/{memberId}", new { cap_minutes = 100, expiry_months = 6 });
        Assert.True((await noLimits.ReadJsonAsync()).HasError("cap_minutes"));
        var badErrors = await badLimits.ReadJsonAsync();
        Assert.True(badErrors.HasError("cap_minutes"));
        Assert.True(badErrors.HasError("expiry_months"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedSettings.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strangerSettings.StatusCode);
        var settings = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(100, settings.GetProperty("cap_minutes").GetInt32());
        Assert.Equal(6, settings.GetProperty("expiry_months").GetInt32());

        using var noMonth = await owner.PostAsJsonAsync($"{Bank}/conversions", new { employee_id = memberId, month = "2020-13" });
        using var deniedConversion = await member.PostAsJsonAsync($"{Bank}/conversions", new { employee_id = memberId, month = "2020-06" });
        using var first = await owner.PostAsJsonAsync($"{Bank}/conversions", new { employee_id = memberId, month = "2020-06" });
        using var again = await owner.PostAsJsonAsync($"{Bank}/conversions", new { employee_id = memberId, month = "2020-06" });
        Assert.True((await noMonth.ReadJsonAsync()).HasError("month"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedConversion.StatusCode);
        var firstRun = (await first.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(10, firstRun.GetProperty("credited_minutes").GetInt32());
        Assert.Equal(0, firstRun.GetProperty("capped_minutes").GetInt32());
        var credit = firstRun.GetProperty("entries")[0];
        Assert.Equal("overtime_credit", credit.GetProperty("entry_type").GetString());
        Assert.Equal("overtime:2020-06:OT-D", credit.GetProperty("source_key").GetString());
        Assert.NotEqual(JsonValueKind.Null, credit.GetProperty("expires_on").ValueKind);
        var secondRun = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, secondRun.GetProperty("credited_minutes").GetInt32());
        Assert.Equal(0, secondRun.GetProperty("entries").GetArrayLength());

        using var flagged = await owner.PutAsJsonAsync($"{Rules}/{second.Id()}", new { time_bank_eligible = true, time_bank_credit_percent = 100 });
        using var tight = await owner.PutAsJsonAsync($"{Bank}/settings/{memberId}", new { cap_minutes = 15, expiry_months = (int?)null });
        using var capped = await owner.PostAsJsonAsync($"{Bank}/conversions", new { employee_id = memberId, month = "2020-06" });
        Assert.Equal(HttpStatusCode.OK, flagged.StatusCode);
        Assert.Equal(HttpStatusCode.OK, tight.StatusCode);
        var cappedRun = (await capped.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(5, cappedRun.GetProperty("credited_minutes").GetInt32());
        Assert.Equal(5, cappedRun.GetProperty("capped_minutes").GetInt32());
        Assert.Equal(eligible.Id(), eligible.Id());

        await SeedExpiredCreditAsync(world.Tenant, memberId);
        using var beforeSettling = await member.GetAtAsync($"{Bank}/balance");
        var before = (await beforeSettling.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(100, before.GetProperty("expired_minutes").GetInt32());
        Assert.Equal(115, before.GetProperty("ledger_minutes").GetInt32());
        Assert.Equal(15, before.GetProperty("balance_minutes").GetInt32());

        _ = await owner.CreateAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 1, date = "2020-07-01", reason = "Settles the expiry" });
        using var after = await member.GetAtAsync($"{Bank}/ledger?sort_by=effective_date");
        var types = (await after.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(x => x.GetProperty("entry_type").GetString()).ToList();
        Assert.Contains("expiry", types);
        using var settled = await member.GetAtAsync($"{Bank}/balance");
        var balance = (await settled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, balance.GetProperty("expired_minutes").GetInt32());
        Assert.Equal(16, balance.GetProperty("balance_minutes").GetInt32());
    }

    /// <summary>A closed month refuses the writes of the time bank.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TimeBank_RefusesWrites_IntoAClosedMonth()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrBankClosed");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var memberId = await UserIdAsync(world.MemberEmail);

        using var closing = await owner.PostAsJsonAsync($"{Hr}/time-closings", new { year = 2020, month = 4 });
        using var adjust = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 5, date = "2020-04-10", reason = "Too late" });
        using var opening = await owner.PostAsJsonAsync($"{Bank}/opening-balance", new { employee_id = memberId, minutes = 5, as_of = "2020-04-10", reason = "Too late" });
        using var timeOff = await owner.PostAsJsonAsync($"{Bank}/time-off", new { employee_id = memberId, date = "2020-04-10", minutes = 5 });
        using var open = await owner.PostAsJsonAsync($"{Bank}/adjustments", new { employee_id = memberId, minutes = 5, date = "2020-05-10", reason = "In time" });

        Assert.Equal(HttpStatusCode.Created, closing.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, adjust.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, opening.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, timeOff.StatusCode);
        Assert.Equal(HttpStatusCode.Created, open.StatusCode);
    }

    /// <summary>A month is checked, locked with an acknowledged override, exported in every format and refuses a second lock.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reconciliation_IsChecked_Locked_AndExported()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrReconciliation");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        await RecordWorkDayAsync(owner, memberId);
        _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = "In", occurred_at = "2020-06-04 08:00", reason = "Forgot the exit" });
        var linked = await SeedStaffAsync(world.Tenant, memberId);

        using var month = await owner.GetAtAsync($"{Reconciliation}/2020/6");
        var checkedMonth = await month.ReadJsonAsync();
        var data = checkedMonth.GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, month.StatusCode);
        Assert.Equal(2, data.GetProperty("summary").GetProperty("employees").GetInt32());
        Assert.True(data.GetProperty("summary").GetProperty("blocking_anomalies").GetInt32() > 0);
        Assert.False(data.GetProperty("summary").GetProperty("can_lock").GetBoolean());
        Assert.Equal("open", data.GetProperty("closing_status").GetString());
        Assert.Equal("2020-06-01", data.GetProperty("from").GetString());
        Assert.Equal(510, data.GetProperty("totals").GetProperty("worked_minutes").GetInt32());
        Assert.Equal(2, data.GetProperty("employees").GetArrayLength());
        var codes = data.GetProperty("anomalies").EnumerateArray().Select(x => x.GetProperty("code").GetString()).ToList();
        Assert.Contains("missing_clock_out", codes);
        Assert.Contains("no_time_account", codes);
        Assert.Contains("pending_leave_approval", codes);
        Assert.Contains("leave_overlap", codes);
        Assert.Equal(1, checkedMonth.GetProperty("meta").GetProperty("anomalies").GetProperty("current_page").GetInt32());

        using var warnings = await owner.GetAtAsync($"{Reconciliation}/2020/6?severity=warning&per_page=1&page=1");
        using var byCode = await owner.GetAtAsync($"{Reconciliation}/2020/6?code=missing_clock_out");
        using var byEmployee = await owner.GetAtAsync($"{Reconciliation}/2020/6?employee_id={linked}");
        using var badSeverity = await owner.GetAtAsync($"{Reconciliation}/2020/6?severity=loud&code=nothing&page=0&per_page=500");
        using var badMonth = await owner.GetAtAsync($"{Reconciliation}/2020/13");
        using var deniedCheck = await reader.GetAtAsync($"{Reconciliation}/2020/6");
        var warningPage = await warnings.ReadJsonAsync();
        Assert.Single(warningPage.GetProperty("data").GetProperty("anomalies").EnumerateArray());
        Assert.True(warningPage.GetProperty("meta").GetProperty("anomalies").GetProperty("total").GetInt32() >= 1);
        Assert.All((await byCode.ReadJsonAsync()).GetProperty("data").GetProperty("anomalies").EnumerateArray(), x => Assert.Equal("missing_clock_out", x.GetProperty("code").GetString()));
        Assert.All((await byEmployee.ReadJsonAsync()).GetProperty("data").GetProperty("anomalies").EnumerateArray(), x => Assert.Equal(linked.ToString(), x.GetProperty("employee_id").GetString()));
        var invalid = await badSeverity.ReadJsonAsync();
        foreach (var key in new[] { "severity", "code", "page", "per_page" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedCheck.StatusCode);

        using var notLocked = await owner.GetAtAsync($"{Reconciliation}/2020/6/export?format=lul_json");
        using var blocked = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { });
        using var shortReason = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { acknowledge_blocking_anomalies = true, override_reason = "short" });
        using var unacknowledged = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { override_reason = "A long enough reason" });
        using var deniedLock = await reader.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { });
        using var badLock = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { acknowledge_blocking_anomalies = "yes", transfer_to_payroll = "no" });
        Assert.Equal(HttpStatusCode.Conflict, notLocked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unacknowledged.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedLock.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLock.StatusCode);

        using var locked = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { acknowledge_blocking_anomalies = true, override_reason = "Reviewed with the payroll office", transfer_to_payroll = true });
        using var lockedAgain = await owner.PostAsJsonAsync($"{Reconciliation}/2020/6/lock", new { acknowledge_blocking_anomalies = true, override_reason = "Reviewed with the payroll office" });
        Assert.Equal(HttpStatusCode.Created, locked.StatusCode);
        var snapshot = (await locked.ReadJsonAsync()).GetProperty("data");
        Assert.True(snapshot.GetProperty("overridden").GetBoolean());
        Assert.Equal("Reviewed with the payroll office", snapshot.GetProperty("override_reason").GetString());
        Assert.Equal("active", snapshot.GetProperty("status").GetString());
        Assert.Equal(2, snapshot.GetProperty("employees").GetInt32());
        Assert.Equal(HttpStatusCode.Conflict, lockedAgain.StatusCode);

        using var after = await owner.GetAtAsync($"{Reconciliation}/2020/6");
        var closed = (await after.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("closed", closed.GetProperty("closing_status").GetString());
        Assert.True(closed.GetProperty("summary").GetProperty("locked").GetBoolean());

        foreach (var (format, type, extension) in new[] { ("lul_csv", "text/csv", ".csv"), ("lul_json", "application/json", ".json"), ("lul_xml", "application/xml", ".xml"), ("swissdec_elm", "application/xml", ".xml") })
        {
            using var export = await owner.GetAtAsync($"{Reconciliation}/2020/6/export?format={format}&jurisdiction=all");
            Assert.Equal(HttpStatusCode.OK, export.StatusCode);
            Assert.StartsWith(type, export.Content.Headers.ContentType!.MediaType, StringComparison.Ordinal);
            Assert.EndsWith(extension, export.Content.Headers.ContentDisposition!.FileName!.Trim('"'), StringComparison.Ordinal);
            Assert.Equal("false", export.Headers.GetValues("X-Swissdec-Certified").Single());
            var text = await export.Content.ReadAsStringAsync();
            if (!string.Equals(format, "lul_csv", StringComparison.Ordinal))
            {
                Assert.Contains("REC-1", text, StringComparison.Ordinal);
            }
        }

        using var defaultFormat = await owner.GetAtAsync($"{Reconciliation}/2020/6/export?format=lul_json");
        using var noFormat = await owner.GetAtAsync($"{Reconciliation}/2020/6/export");
        using var badFormat = await owner.GetAtAsync($"{Reconciliation}/2020/6/export?format=pdf&jurisdiction=FR");
        using var deniedExport = await reader.GetAtAsync($"{Reconciliation}/2020/6/export?format=lul_json");
        Assert.Equal(HttpStatusCode.OK, defaultFormat.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noFormat.StatusCode);
        Assert.True((await badFormat.ReadJsonAsync()).HasError("format"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedExport.StatusCode);
    }

    /// <summary>A month with no blocking anomaly locks without a body and keeps the history of the working time.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reconciliation_LocksACleanMonth_WithoutABody()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrReconciliationClean");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await SeedStaffAsync(world.Tenant, await UserIdAsync(world.MemberEmail));

        using var locked = await owner.PostAsync(new Uri($"{Reconciliation}/2018/5/lock", UriKind.Relative), content: null);
        Assert.Equal(HttpStatusCode.Created, locked.StatusCode);
        var snapshot = (await locked.ReadJsonAsync()).GetProperty("data");
        Assert.False(snapshot.GetProperty("overridden").GetBoolean());
        Assert.Equal(0, snapshot.GetProperty("blocking_anomalies").GetInt32());
        Assert.Equal(JsonValueKind.Null, snapshot.GetProperty("override_reason").ValueKind);

        var history = await factory.InGlobalScopeAsync(db => db.Set<TimeAuditRecord>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant && x.EntityType == "PayrollReconciliation").ToListAsync());
        Assert.Equal(["Locked"], history.Select(x => x.Action));
    }

    /// <summary>The dashboard counts the headcount, what expires, the leave that waits and the readiness of the payroll month.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task HcmDashboard_SumsUpThePeople()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrDashboard");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        _ = await SeedStaffAsync(world.Tenant, memberId);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var staff = await db.Set<Employee>().IgnoreQueryFilters().Where(x => x.TenantId == world.Tenant && x.UserId == memberId).FirstAsync();
            staff.ProbationEndDate = today.AddDays(5);
            var contract = new EmploymentContract { EmployeeId = staff.Id, ContractNumber = "C-DASH", IsActive = true, Status = "active", StartDate = new DateOnly(2019, 1, 1), EndDate = today.AddDays(10) };
            contract.AssignTenant(world.Tenant);
            var permit = new WorkPermitProfile { EmployeeId = staff.Id, PermitType = "B", PermitExpiryDate = today.AddDays(-3) };
            permit.AssignTenant(world.Tenant);
            var certificate = new Certification { EmployeeId = staff.Id, Code = "FIRE", Name = "Fire safety", ExpiryDate = today.AddDays(20), Status = "active" };
            certificate.AssignTenant(world.Tenant);
            db.AddRange(contract, permit, certificate);
            return await db.SaveChangesAsync();
        });

        using var dashboard = await owner.GetAtAsync($"{Hr}/hcm-dashboard");
        using var narrow = await owner.GetAtAsync($"{Hr}/hcm-dashboard?days=7&year=2020&month=6");
        using var badDays = await owner.GetAtAsync($"{Hr}/hcm-dashboard?days=0");
        using var halfPeriod = await owner.GetAtAsync($"{Hr}/hcm-dashboard?year=2020");
        using var badMonth = await owner.GetAtAsync($"{Hr}/hcm-dashboard?year=1900&month=13");
        using var denied = await reader.GetAtAsync($"{Hr}/hcm-dashboard");

        var data = (await dashboard.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(60, data.GetProperty("window_days").GetInt32());
        Assert.Equal(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), data.GetProperty("as_of").GetString());
        Assert.True(data.GetProperty("headcount").GetProperty("total").GetInt32() >= 2);
        Assert.Equal(1, data.GetProperty("expiring").GetProperty("contracts").GetProperty("count").GetInt32());
        Assert.Equal(1, data.GetProperty("expiring").GetProperty("probations").GetProperty("count").GetInt32());
        var permit = data.GetProperty("expiring").GetProperty("work_permits").GetProperty("items")[0];
        Assert.Equal("expired", permit.GetProperty("status").GetString());
        Assert.Equal(-3, permit.GetProperty("days_remaining").GetInt32());
        Assert.Equal(1, data.GetProperty("expiring").GetProperty("safety_certificates").GetProperty("count").GetInt32());
        Assert.Equal(0, data.GetProperty("expiring").GetProperty("medical_visits").GetProperty("count").GetInt32());
        Assert.True(data.GetProperty("pending_leave_approvals").GetProperty("count").GetInt32() >= 1);
        var readiness = data.GetProperty("payroll_readiness");
        Assert.Equal("open", readiness.GetProperty("closing_status").GetString());
        Assert.True(readiness.GetProperty("year").GetInt32() >= 2026);

        var window = (await narrow.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(7, window.GetProperty("window_days").GetInt32());
        Assert.Equal(0, window.GetProperty("expiring").GetProperty("contracts").GetProperty("count").GetInt32());
        Assert.Equal(6, window.GetProperty("payroll_readiness").GetProperty("month").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDays.StatusCode);
        Assert.True((await halfPeriod.ReadJsonAsync()).HasError("month"));
        Assert.True((await badMonth.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    /// <summary>An employee reads only their own published shifts.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MyShifts_AreTheOwnPublishedShifts()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrMyShifts");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var linked = await SeedStaffAsync(world.Tenant, memberId);
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var early = new ShiftType { Code = "EARLY", Name = "Early", Category = ShiftCategories.Working, StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0), BreakMinutes = 30 };
            early.AssignTenant(world.Tenant);
            db.Add(early);
            await db.SaveChangesAsync();
            var published = new Shift { EmployeeId = linked, ShiftTypeId = early.Id, WorkDate = new DateOnly(2027, 3, 1), StartsAt = new DateTime(2027, 3, 1, 5, 0, 0, DateTimeKind.Utc), EndsAt = new DateTime(2027, 3, 1, 13, 0, 0, DateTimeKind.Utc), BreakMinutes = 30, PlannedMinutes = 450, Status = ShiftStatuses.Published };
            var draft = new Shift { EmployeeId = linked, ShiftTypeId = early.Id, WorkDate = new DateOnly(2027, 3, 2), PlannedMinutes = 450, Status = ShiftStatuses.Draft };
            var outside = new Shift { EmployeeId = linked, ShiftTypeId = early.Id, WorkDate = new DateOnly(2027, 5, 1), PlannedMinutes = 450, Status = ShiftStatuses.Published };
            var others = new Shift { EmployeeId = Guid.NewGuid(), ShiftTypeId = early.Id, WorkDate = new DateOnly(2027, 3, 1), PlannedMinutes = 450, Status = ShiftStatuses.Published };
            foreach (var shift in new[] { published, draft, outside, others })
            {
                shift.AssignTenant(world.Tenant);
                db.Add(shift);
            }

            return await db.SaveChangesAsync();
        });

        using var mine = await member.GetAtAsync($"{Hr}/time/my-shifts?from=2027-03-01&to=2027-03-31");
        using var nobody = await owner.GetAtAsync($"{Hr}/time/my-shifts?from=2027-03-01&to=2027-03-31");
        using var noPeriod = await member.GetAtAsync($"{Hr}/time/my-shifts");
        using var reversed = await member.GetAtAsync($"{Hr}/time/my-shifts?from=2027-03-31&to=2027-03-01");
        using var tooLong = await member.GetAtAsync($"{Hr}/time/my-shifts?from=2027-01-01&to=2028-06-01");
        using var badDate = await member.GetAtAsync($"{Hr}/time/my-shifts?from=soon&to=2027-03-01");

        var rows = (await mine.ReadJsonAsync()).GetProperty("data");
        var shift = Assert.Single(rows.EnumerateArray());
        Assert.Equal("EARLY", shift.GetProperty("code").GetString());
        Assert.Equal("2027-03-01", shift.GetProperty("work_date").GetString());
        Assert.Equal(450, shift.GetProperty("planned_minutes").GetInt32());
        Assert.Equal("published", shift.GetProperty("status").GetString());
        Assert.StartsWith("2027-03-01T06:00:00", shift.GetProperty("starts_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(0, (await nobody.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        var errors = await noPeriod.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("to"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
    }

    /// <summary>Onboarding templates are created and validated, checklists are listed with their tasks and a task is completed once.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Onboarding_Templates_Checklists_AndTasks()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrOnboarding");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var employee = await SeedStaffAsync(world.Tenant, await UserIdAsync(world.MemberEmail));

        var template = await owner.CreateAsync($"{Hr}/onboarding-templates", new { name = "Office starter", tasks = new object[] { new { title = "Laptop", due_after_days = 1 }, new { title = "Badge" } } });
        using var duplicate = await owner.PostAsJsonAsync($"{Hr}/onboarding-templates", new { name = "Office starter", tasks = new[] { new { title = "Again" } } });
        using var empty = await owner.PostAsJsonAsync($"{Hr}/onboarding-templates", new { });
        using var noTasks = await owner.PostAsJsonAsync($"{Hr}/onboarding-templates", new { name = "Empty", tasks = Array.Empty<object>() });
        using var badTask = await owner.PostAsJsonAsync($"{Hr}/onboarding-templates", new { name = "Bad", tasks = new object[] { new { due_after_days = 400 }, new { title = new string('t', 181), due_after_days = -91 } } });
        using var notAnArray = await owner.PostAsJsonAsync($"{Hr}/onboarding-templates", new { name = "Bad", tasks = "laptop" });
        using var denied = await reader.PostAsJsonAsync($"{Hr}/onboarding-templates", new { name = "Denied", tasks = new[] { new { title = "x" } } });
        Assert.Equal("onboarding", template.GetProperty("kind").GetString());
        Assert.Equal(2, template.GetProperty("tasks").GetArrayLength());
        Assert.Equal(1, template.GetProperty("tasks")[0].GetProperty("due_after_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, template.GetProperty("tasks")[1].GetProperty("due_after_days").ValueKind);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        var emptyErrors = await empty.ReadJsonAsync();
        Assert.True(emptyErrors.HasError("name"));
        Assert.True(emptyErrors.HasError("tasks"));
        Assert.True((await noTasks.ReadJsonAsync()).HasError("tasks"));
        var badErrors = await badTask.ReadJsonAsync();
        Assert.True(badErrors.HasError("tasks.0.title"));
        Assert.True(badErrors.HasError("tasks.0.due_after_days"));
        Assert.True(badErrors.HasError("tasks.1.title"));
        Assert.True((await notAnArray.ReadJsonAsync()).HasError("tasks"));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        var (first, last) = await SeedChecklistAsync(world.Tenant, employee);
        using var listed = await owner.GetAtAsync($"{Hr}/onboarding-checklists");
        using var filtered = await owner.GetAtAsync($"{Hr}/onboarding-checklists?employee_id={employee}");
        using var otherEmployee = await owner.GetAtAsync($"{Hr}/onboarding-checklists?employee_id={Guid.NewGuid()}");
        using var badEmployee = await owner.GetAtAsync($"{Hr}/onboarding-checklists?employee_id=nobody");
        using var deniedList = await reader.GetAtAsync($"{Hr}/onboarding-checklists");
        var checklists = (await listed.ReadJsonAsync()).GetProperty("data");
        var checklist = Assert.Single(checklists.EnumerateArray());
        Assert.Equal("onboarding", checklist.GetProperty("kind").GetString());
        Assert.Equal(["Laptop", "Badge"], [.. checklist.GetProperty("tasks").EnumerateArray().Select(x => x.GetProperty("title").GetString() ?? string.Empty)]);
        Assert.Single((await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(0, (await otherEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        using var done = await owner.PostAsJsonAsync($"{Hr}/onboarding-tasks/{first}/complete", new { });
        using var doneAgain = await owner.PostAsJsonAsync($"{Hr}/onboarding-tasks/{first}/complete", new { });
        using var open = await owner.GetAtAsync($"{Hr}/onboarding-checklists");
        using var closing = await owner.PostAsJsonAsync($"{Hr}/onboarding-tasks/{last}/complete", new { });
        using var complete = await owner.GetAtAsync($"{Hr}/onboarding-checklists");
        using var unknown = await owner.PostAsJsonAsync($"{Hr}/onboarding-tasks/{Guid.NewGuid()}/complete", new { });
        using var deniedComplete = await reader.PostAsJsonAsync($"{Hr}/onboarding-tasks/{last}/complete", new { });
        var firstDone = (await done.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, done.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, firstDone.GetProperty("completed_at").ValueKind);
        Assert.Equal(firstDone.GetProperty("completed_at").GetString(), (await doneAgain.ReadJsonAsync()).GetProperty("data").GetProperty("completed_at").GetString());
        Assert.Equal(JsonValueKind.Null, (await open.ReadJsonAsync()).GetProperty("data")[0].GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, closing.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await complete.ReadJsonAsync()).GetProperty("data")[0].GetProperty("completed_at").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedComplete.StatusCode);
    }

    private static async Task RecordWorkDayAsync(HttpClient owner, Guid memberId)
    {
        foreach (var (type, at) in new[] { ("In", "2020-06-02 08:00"), ("BreakStart", "2020-06-02 12:00"), ("BreakEnd", "2020-06-02 13:00"), ("Out", "2020-06-02 17:30") })
        {
            _ = await owner.CreateAsync(Events, new { employee_id = memberId, event_type = type, occurred_at = at, reason = "Forgot to clock" });
        }
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    private Task SeedExpiredCreditAsync(Guid tenant, Guid userId) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var credit = new TimeBankEntry { UserId = userId, EntryType = TimeBankEntryTypes.OvertimeCredit, Minutes = 100, EffectiveDate = new DateOnly(2019, 1, 1), ExpiresOn = new DateOnly(2020, 1, 1), SourceKey = "overtime:2019-01:OLD", ActorName = "seed" };
            credit.AssignTenant(tenant);
            db.Add(credit);
            return await db.SaveChangesAsync();
        });

    /// <summary>Seeds an employee linked to the user and an unlinked one, with pending and overlapping leave in June 2020.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="userId">The user the employee is linked to.</param>
    /// <returns>The linked employee id.</returns>
    private async Task<Guid> SeedStaffAsync(Guid tenant, Guid userId)
    {
        return await factory.InGlobalScopeAsync(async db =>
        {
            var linked = new Employee { EmployeeNumber = "REC-1", FirstName = "Ada", LastName = "Linked", FullName = "Ada Linked", WorkEmail = "ada.linked@example.test", UserId = userId, HireDate = new DateOnly(2019, 1, 1) };
            linked.AssignTenant(tenant);
            var unlinked = new Employee { EmployeeNumber = "REC-2", FirstName = "Bob", LastName = "Unlinked", FullName = "Bob Unlinked", WorkEmail = "bob.unlinked@example.test" };
            unlinked.AssignTenant(tenant);
            var vacation = new LeaveType { Code = "VAC", Name = "Vacation", Category = "vacation", IsPaid = true };
            vacation.AssignTenant(tenant);
            var sick = new LeaveType { Code = "SICK", Name = "Sick", Category = "sick", IsPaid = true };
            sick.AssignTenant(tenant);
            db.AddRange(linked, unlinked, vacation, sick);
            await db.SaveChangesAsync();
            var requests = new[]
            {
                new LeaveRequest { EmployeeId = linked.Id, LeaveTypeId = vacation.Id, RequestNumber = "LR-1", StartDate = new DateOnly(2020, 6, 10), EndDate = new DateOnly(2020, 6, 11), Status = LeaveRequestStatuses.Pending },
                new LeaveRequest { EmployeeId = linked.Id, LeaveTypeId = sick.Id, RequestNumber = "LR-2", StartDate = new DateOnly(2020, 6, 15), EndDate = new DateOnly(2020, 6, 15), Status = LeaveRequestStatuses.Approved },
                new LeaveRequest { EmployeeId = linked.Id, LeaveTypeId = vacation.Id, RequestNumber = "LR-3", StartDate = new DateOnly(2020, 6, 15), EndDate = new DateOnly(2020, 6, 16), Status = LeaveRequestStatuses.Approved },
            };
            foreach (var request in requests)
            {
                request.AssignTenant(tenant);
                db.Add(request);
            }

            await db.SaveChangesAsync();
            return linked.Id;
        });
    }

    /// <summary>Seeds an onboarding checklist with two tasks and an offboarding checklist that the list leaves out.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="employee">The employee.</param>
    /// <returns>The ids of the first and of the last task.</returns>
    private async Task<(Guid First, Guid Last)> SeedChecklistAsync(Guid tenant, Guid employee)
    {
        return await factory.InGlobalScopeAsync(async db =>
        {
            var checklist = new OnboardingChecklist { EmployeeId = employee, Kind = OnboardingKinds.Onboarding, ReferenceDate = new DateOnly(2026, 1, 5) };
            checklist.AssignTenant(tenant);
            var leaving = new OnboardingChecklist { EmployeeId = employee, Kind = OnboardingKinds.Offboarding };
            leaving.AssignTenant(tenant);
            db.AddRange(checklist, leaving);
            await db.SaveChangesAsync();
            var tasks = new[]
            {
                new OnboardingTask { OnboardingChecklistId = checklist.Id, Title = "Laptop", SortOrder = 0, DueOn = new DateOnly(2026, 1, 6) },
                new OnboardingTask { OnboardingChecklistId = checklist.Id, Title = "Badge", SortOrder = 1 },
                new OnboardingTask { OnboardingChecklistId = leaving.Id, Title = "Return the laptop", SortOrder = 0 },
            };
            foreach (var task in tasks)
            {
                task.AssignTenant(tenant);
                db.Add(task);
            }

            await db.SaveChangesAsync();
            return (tasks[0].Id, tasks[1].Id);
        });
    }
}
