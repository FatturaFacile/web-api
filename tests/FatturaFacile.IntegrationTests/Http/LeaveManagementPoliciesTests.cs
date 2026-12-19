// <copyright file="LeaveManagementPoliciesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The entitlement policies, the holiday calendars and catalog, the accrual ledgers and the payroll summary of leave management over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class LeaveManagementPoliciesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/leave-management";
    private const string Policies = Base + "/policies";
    private const string Calendars = Base + "/holiday-calendars";
    private const string Ledgers = Base + "/ledgers";
    private const string Accruals = Ledgers + "/calculate-monthly";
    private const string Employees = "/api/v1/hr/employees";
    private const string Types = "/api/v1/hr/leave-types";
    private const string Requests = "/api/v1/hr/leave-requests";
    private const string Vacation = "AnnualVacation_Ferie_Ferien";

    /// <summary>A policy is created with the Laravel defaults, listed, replaced and deleted; the rules, the code and the access are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Policies_AreCreated_Listed_Replaced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmPolicies");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var minimal = await owner.CreateAsync(Policies, Policy("CH-VAC"));
        var id = minimal.Id();
        Assert.Equal(8m, minimal.GetProperty("hours_per_workday").AsDecimal());
        Assert.True(minimal.GetProperty("prorate_by_fte").GetBoolean());
        Assert.True(minimal.GetProperty("prorate_hire_termination").GetBoolean());
        Assert.Equal(15, minimal.GetProperty("min_days_worked_in_month_for_accrual").GetInt32());
        Assert.Equal(100m, minimal.GetProperty("employer_indemnity_percent").AsDecimal());
        Assert.Equal(0m, minimal.GetProperty("insurer_indemnity_percent").AsDecimal());
        Assert.Equal(12, minimal.GetProperty("comporto_window_months").GetInt32());
        Assert.Equal(1, minimal.GetProperty("ch_curtailment_grace_months").GetInt32());
        Assert.True(minimal.GetProperty("requires_approval").GetBoolean());
        Assert.True(minimal.GetProperty("is_paid").GetBoolean());
        Assert.True(minimal.GetProperty("is_active").GetBoolean());
        Assert.Equal(JsonValueKind.Null, minimal.GetProperty("max_carry_over").ValueKind);
        Assert.Equal(JsonValueKind.Null, minimal.GetProperty("comporto_max_days").ValueKind);

        var full = await owner.CreateAsync(Policies, new
        {
            code = "IT-SICK",
            name = "Malattia",
            country = "IT",
            leave_type = "SickLeave_Malattia",
            ccnl_or_contract_ref = "CCNL Commercio",
            unit_mode = "hours",
            annual_entitlement = 0,
            annual_entitlement_under_20 = 5,
            annual_entitlement_over_50 = 7.5,
            hours_per_workday = 7.5,
            accrual_frequency = "none",
            prorate_by_fte = false,
            prorate_hire_termination = false,
            min_days_worked_in_month_for_accrual = 10,
            max_carry_over = 3,
            expiration_months = 18,
            inps_18_month_alert_enabled = true,
            requires_approval = false,
            requires_medical_certificate = true,
            requires_inps_puc = true,
            waiting_period_days = 3,
            employer_indemnity_percent = 50,
            insurer_indemnity_percent = 40,
            insurer_indemnity_percent_tier2 = 30,
            comporto_max_days = 180,
            comporto_window_months = 36,
            ch_curtailment_grace_months = 2,
            ch_curtailment_enabled = true,
            legge_104_monthly_days_limit = 3,
            is_paid = false,
            is_active = false,
            metadata = new { source = "ccnl" },
        });
        Assert.Equal("hours", full.GetProperty("unit_mode").GetString());
        Assert.Equal(7.5m, full.GetProperty("annual_entitlement_over_50").AsDecimal());
        Assert.False(full.GetProperty("prorate_by_fte").GetBoolean());
        Assert.Equal(180, full.GetProperty("comporto_max_days").GetInt32());
        Assert.Equal(30m, full.GetProperty("insurer_indemnity_percent_tier2").AsDecimal());
        Assert.False(full.GetProperty("is_active").GetBoolean());

        using var listed = await member.GetAtAsync(Policies);
        using var swiss = await owner.GetAtAsync($"{Policies}?country=ch");
        using var sick = await owner.GetAtAsync($"{Policies}?leave_type=SickLeave_Malattia");
        using var none = await owner.GetAtAsync($"{Policies}?country=CH&leave_type=SickLeave_Malattia");
        using var sorted = await owner.GetAtAsync($"{Policies}?sort_by=code");
        using var values = await owner.GetAtAsync($"{Policies}?grid_values=country");
        Assert.Equal(["CH-VAC", "IT-SICK"], (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(x => x.GetProperty("code").GetString()));
        Assert.Equal("CH-VAC", Assert.Single((await swiss.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal("IT-SICK", Assert.Single((await sick.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var clash = await owner.PostAsJsonAsync(Policies, Policy("CH-VAC"));
        using var empty = await owner.PostAsJsonAsync(Policies, new { });
        using var broken = await owner.PostAsJsonAsync(Policies, new { code = new string('c', 61), name = "x", country = "FR", leave_type = "Nope", unit_mode = "weeks", annual_entitlement = 3001, accrual_frequency = "daily", comporto_max_days = 0, ch_curtailment_grace_months = 13 });
        using var types = await owner.PostAsJsonAsync(Policies, new { code = "T", name = "x", country = "CH", leave_type = Vacation, unit_mode = "days", annual_entitlement = "lots", accrual_frequency = "monthly", prorate_by_fte = "maybe", metadata = "text", comporto_window_months = "soon" });
        using var byMember = await member.PostAsJsonAsync(Policies, Policy("BY-MEMBER"));
        using var byReader = await reader.PostAsJsonAsync(Policies, Policy("BY-READER"));
        Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var invalid = await broken.ReadJsonAsync();
        foreach (var key in new[] { "code", "country", "leave_type", "unit_mode", "annual_entitlement", "accrual_frequency", "comporto_max_days", "ch_curtailment_grace_months" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        var wrongTypes = await types.ReadJsonAsync();
        foreach (var key in new[] { "annual_entitlement", "prorate_by_fte", "metadata", "comporto_window_months" })
        {
            Assert.True(wrongTypes.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        using var replaced = await owner.PutAsJsonAsync($"{Policies}/{id}", new
        {
            code = "CH-VAC",
            name = "Vacation v2",
            country = "CH",
            leave_type = Vacation,
            unit_mode = "days",
            annual_entitlement = 27.5,
            accrual_frequency = "yearly",
            max_carry_over = 5,
            expiration_months = 3,
            is_active = false,
        });
        using var again = await owner.PutAsJsonAsync($"{Policies}/{id}", new { code = "CH-VAC", name = "Vacation v3", country = "CH", leave_type = Vacation, unit_mode = "days", annual_entitlement = 20, accrual_frequency = "monthly" });
        var changed = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Vacation v2", changed.GetProperty("name").GetString());
        Assert.Equal(27.5m, changed.GetProperty("annual_entitlement").AsDecimal());
        Assert.Equal("yearly", changed.GetProperty("accrual_frequency").GetString());
        Assert.Equal(5m, changed.GetProperty("max_carry_over").AsDecimal());
        Assert.Equal(3, changed.GetProperty("expiration_months").GetInt32());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        var kept = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, kept.GetProperty("max_carry_over").ValueKind);
        Assert.Equal(JsonValueKind.Null, kept.GetProperty("expiration_months").ValueKind);
        Assert.False(kept.GetProperty("is_active").GetBoolean());

        using var codeClash = await owner.PutAsJsonAsync($"{Policies}/{id}", Policy("IT-SICK"));
        using var missing = await owner.PutAsJsonAsync($"{Policies}/{Guid.NewGuid()}", Policy("NOPE"));
        using var invalidPut = await owner.PutAsJsonAsync($"{Policies}/{id}", new { name = string.Empty });
        using var putByMember = await member.PutAsJsonAsync($"{Policies}/{id}", Policy("CH-VAC"));
        Assert.Equal(HttpStatusCode.Conflict, codeClash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, putByMember.StatusCode);

        using var deletedByMember = await member.DeleteAtAsync($"{Policies}/{id}");
        using var deleted = await owner.DeleteAtAsync($"{Policies}/{id}");
        using var deletedAgain = await owner.DeleteAtAsync($"{Policies}/{id}");
        using var after = await owner.GetAtAsync(Policies);
        Assert.Equal(HttpStatusCode.Forbidden, deletedByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("IT-SICK", Assert.Single((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        using var reuse = await owner.PostAsJsonAsync(Policies, Policy("CH-VAC"));
        Assert.Equal(HttpStatusCode.Created, reuse.StatusCode);
    }

    /// <summary>The catalog lists the Swiss and Italian holidays and refuses a country, canton or day that does not exist.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task HolidayCatalog_GeneratesTheStatutoryHolidays()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmCatalog");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var swiss = await member.GetAtAsync($"{Base}/holidays/catalog?country=ch&year=2027&canton_or_province_code=ti");
        using var italian = await owner.GetAtAsync($"{Base}/holidays/catalog?country=IT&year=2027&municipality_name=Milano");
        using var custom = await owner.GetAtAsync($"{Base}/holidays/catalog?country=IT&year=2027&municipality_patron_saint_date=05-10&municipality_patron_saint_name=San%20Bassiano");
        using var defaults = await owner.GetAtAsync($"{Base}/holidays/catalog");
        var ticino = (await swiss.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH", ticino.GetProperty("country").GetString());
        Assert.Equal(2027, ticino.GetProperty("year").GetInt32());
        Assert.Equal(15, ticino.GetProperty("holidays").GetArrayLength());
        Assert.Equal(26, ticino.GetProperty("cantons").GetArrayLength());
        Assert.Equal(12, ticino.GetProperty("italian_patron_saints").GetProperty("milano").GetProperty("month").GetInt32());
        Assert.Equal("MI", ticino.GetProperty("italian_patron_saints").GetProperty("milano").GetProperty("province").GetString());
        var first = ticino.GetProperty("holidays")[0];
        Assert.Equal("2027-01-01", first.GetProperty("date").GetString());
        Assert.Equal("federal", first.GetProperty("scope").GetString());
        Assert.False(first.GetProperty("is_half_day").GetBoolean());

        var milan = (await italian.ReadJsonAsync()).GetProperty("data").GetProperty("holidays").EnumerateArray().ToArray();
        Assert.Equal(13, milan.Length);
        var patron = Assert.Single(milan, x => string.Equals(x.GetProperty("scope").GetString(), "patron_saint", StringComparison.Ordinal));
        Assert.Equal("2027-12-07", patron.GetProperty("date").GetString());
        var easter = Assert.Single(milan, x => string.Equals(x.GetProperty("name").GetString(), "Pasqua", StringComparison.Ordinal));
        Assert.True(easter.GetProperty("is_sunday").GetBoolean());
        Assert.True(easter.GetProperty("paid_compensation_applicable").GetBoolean());
        var named = (await custom.ReadJsonAsync()).GetProperty("data").GetProperty("holidays").EnumerateArray().First(x => string.Equals(x.GetProperty("scope").GetString(), "patron_saint", StringComparison.Ordinal));
        Assert.Equal("San Bassiano", named.GetProperty("name").GetString());
        var current = (await defaults.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH", current.GetProperty("country").GetString());
        Assert.Equal(DateTime.UtcNow.Year, current.GetProperty("year").GetInt32());

        using var country = await owner.GetAtAsync($"{Base}/holidays/catalog?country=FR");
        using var year = await owner.GetAtAsync($"{Base}/holidays/catalog?year=1999");
        using var notAYear = await owner.GetAtAsync($"{Base}/holidays/catalog?year=soon");
        using var canton = await owner.GetAtAsync($"{Base}/holidays/catalog?country=CH&canton_or_province_code=XX");
        using var impossible = await owner.GetAtAsync($"{Base}/holidays/catalog?country=IT&municipality_patron_saint_date=02-30");
        Assert.True((await country.ReadJsonAsync()).HasError("country"));
        Assert.True((await year.ReadJsonAsync()).HasError("year"));
        Assert.True((await notAYear.ReadJsonAsync()).HasError("year"));
        Assert.True((await canton.ReadJsonAsync()).HasError("canton_or_province_code"));
        Assert.True((await impossible.ReadJsonAsync()).HasError("municipality_patron_saint_date"));
    }

    /// <summary>A holiday calendar is created with the statutory holidays or the ones sent, replaced and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task HolidayCalendars_AreCreated_Replaced_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmCalendars");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var generated = await owner.CreateAsync(Calendars, new { code = "CH-TI-2027", name = "Ticino 2027", country = "CH", canton_or_province_code = "ti", year = 2027 });
        var id = generated.Id();
        Assert.Equal("TI", generated.GetProperty("canton_or_province_code").GetString());
        Assert.Equal(15, generated.GetProperty("holidays").GetArrayLength());
        Assert.Equal("compensatory_pay_or_day", generated.GetProperty("sunday_holiday_rule").GetString());
        Assert.Equal(["MON", "TUE", "WED", "THU", "FRI"], generated.GetProperty("working_days").EnumerateArray().Select(x => x.GetString()));
        Assert.True(generated.GetProperty("is_active").GetBoolean());

        var given = await owner.CreateAsync(Calendars, new
        {
            code = "IT-MI-2027",
            name = "Milano 2027",
            country = "IT",
            municipality_name = "Milano",
            municipality_patron_saint_date = "12-07",
            municipality_patron_saint_name = "Sant'Ambrogio",
            year = 2027,
            sunday_holiday_rule = "none",
            holidays = new object[] { new { date = "2027-12-07", name = "Sant'Ambrogio", scope = "custom" } },
            working_days = new[] { "MON", "TUE" },
            is_active = false,
        });
        Assert.Single(given.GetProperty("holidays").EnumerateArray());
        Assert.Equal("custom", given.GetProperty("holidays")[0].GetProperty("scope").GetString());
        Assert.Equal(["MON", "TUE"], given.GetProperty("working_days").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal("none", given.GetProperty("sunday_holiday_rule").GetString());
        Assert.False(given.GetProperty("is_active").GetBoolean());

        var italian = await owner.CreateAsync(Calendars, new { code = "IT-MI-2028", name = "Milano 2028", country = "IT", municipality_name = "Milano", year = 2028 });
        Assert.Equal(13, italian.GetProperty("holidays").GetArrayLength());
        var nextYear = await owner.CreateAsync(Calendars, new { code = "CH-TI-2027", name = "Ticino 2028", country = "CH", year = 2028 });
        Assert.Equal(2028, nextYear.GetProperty("year").GetInt32());

        using var clash = await owner.PostAsJsonAsync(Calendars, new { code = "CH-TI-2027", name = "Again", country = "CH", year = 2027 });
        using var empty = await owner.PostAsJsonAsync(Calendars, new { });
        using var broken = await owner.PostAsJsonAsync(Calendars, new { code = "x", name = "x", country = "FR", year = 1999, sunday_holiday_rule = "always", municipality_patron_saint_date = "13-40" });
        using var types = await owner.PostAsJsonAsync(Calendars, new { code = "x", name = "x", country = "CH", year = "soon", holidays = "none", working_days = new object[] { 1 }, is_active = "maybe" });
        using var canton = await owner.PostAsJsonAsync(Calendars, new { code = "BAD-CANTON", name = "x", country = "CH", canton_or_province_code = "XX", year = 2027 });
        using var day = await owner.PostAsJsonAsync(Calendars, new { code = "BAD-DAY", name = "x", country = "IT", municipality_patron_saint_date = "02-30", year = 2027 });
        using var byMember = await member.PostAsJsonAsync(Calendars, new { code = "M", name = "x", country = "CH", year = 2027 });
        using var byReader = await reader.PostAsJsonAsync(Calendars, new { code = "R", name = "x", country = "CH", year = 2027 });
        Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        var invalid = await broken.ReadJsonAsync();
        foreach (var key in new[] { "country", "year", "sunday_holiday_rule", "municipality_patron_saint_date" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        var wrongTypes = await types.ReadJsonAsync();
        foreach (var key in new[] { "year", "holidays", "working_days.0", "is_active" })
        {
            Assert.True(wrongTypes.HasError(key), key);
        }

        Assert.True((await canton.ReadJsonAsync()).HasError("canton_or_province_code"));
        Assert.True((await day.ReadJsonAsync()).HasError("municipality_patron_saint_date"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        using var replaced = await owner.PutAsJsonAsync($"{Calendars}/{id}", new { code = "CH-TI-2027", name = "Ticino renamed", country = "CH", canton_or_province_code = "zh", year = 2027, working_days = new[] { "MON" }, is_active = false });
        var changed = (await replaced.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Ticino renamed", changed.GetProperty("name").GetString());
        Assert.Equal("CH", changed.GetProperty("country").GetString());
        Assert.Equal("ZH", changed.GetProperty("canton_or_province_code").GetString());
        Assert.Equal(15, changed.GetProperty("holidays").GetArrayLength());
        Assert.Equal(["MON"], changed.GetProperty("working_days").EnumerateArray().Select(x => x.GetString()));
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.Equal("compensatory_pay_or_day", changed.GetProperty("sunday_holiday_rule").GetString());

        using var withHolidays = await owner.PutAsJsonAsync($"{Calendars}/{id}", new { code = "CH-TI-2027", name = "Ticino", country = "CH", year = 2027, sunday_holiday_rule = "compensatory_pay", holidays = Array.Empty<object>(), is_active = true });
        var emptied = (await withHolidays.ReadJsonAsync()).GetProperty("data");
        Assert.Empty(emptied.GetProperty("holidays").EnumerateArray());
        Assert.Equal("compensatory_pay", emptied.GetProperty("sunday_holiday_rule").GetString());
        Assert.True(emptied.GetProperty("is_active").GetBoolean());

        using var codeClash = await owner.PutAsJsonAsync($"{Calendars}/{id}", new { code = "IT-MI-2027", name = "x", country = "IT", year = 2027 });
        using var missing = await owner.PutAsJsonAsync($"{Calendars}/{Guid.NewGuid()}", new { code = "N", name = "x", country = "IT", year = 2027 });
        using var invalidPut = await owner.PutAsJsonAsync($"{Calendars}/{id}", new { name = string.Empty });
        using var putByMember = await member.PutAsJsonAsync($"{Calendars}/{id}", new { code = "CH-TI-2027", name = "x", country = "CH", year = 2027 });
        Assert.Equal(HttpStatusCode.Conflict, codeClash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, putByMember.StatusCode);

        using var deletedByMember = await member.DeleteAtAsync($"{Calendars}/{id}");
        using var deleted = await owner.DeleteAtAsync($"{Calendars}/{id}");
        using var deletedAgain = await owner.DeleteAtAsync($"{Calendars}/{id}");
        using var listed = await owner.GetAtAsync(Calendars);
        Assert.Equal(HttpStatusCode.Forbidden, deletedByMember.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(3, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    /// <summary>The monthly accrual follows the policies, the full-time share and the days employed, carries the balance over and never accrues a month twice.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MonthlyAccruals_AccrueByPolicy_CarryOver_AndAreIdempotent()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmAccruals");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", memberId, e =>
        {
            e.HireDate = new DateOnly(2019, 1, 1);
            e.Currency = "CHF";
        });
        var bo = await HireAsync(owner, "Bo", "Neri", null, e =>
        {
            e.HireDate = new DateOnly(2020, 3, 10);
            e.FteRatio = 0.5m;
        });
        _ = await HireAsync(owner, "Cy", "Blu", null, e =>
        {
            e.HireDate = new DateOnly(2020, 3, 11);
            e.Currency = "CHF";
        });
        _ = await HireAsync(owner, "Dan", "Verdi", null, e =>
        {
            e.HireDate = new DateOnly(2018, 1, 1);
            e.TerminationDate = new DateOnly(2020, 3, 10);
            e.Currency = "CHF";
        });
        _ = await HireAsync(owner, "Eve", "Gialli", null, e =>
        {
            e.HireDate = new DateOnly(2018, 1, 1);
            e.TerminationDate = new DateOnly(2019, 11, 30);
        });
        _ = await owner.CreateAsync(Policies, new { code = "CH-VAC", name = "Ferien", country = "CH", leave_type = Vacation, unit_mode = "days", annual_entitlement = 24, accrual_frequency = "monthly", max_carry_over = 5, expiration_months = 1 });
        _ = await owner.CreateAsync(Policies, new { code = "IT-FER", name = "Ferie", country = "IT", leave_type = Vacation, unit_mode = "days", annual_entitlement = 24, accrual_frequency = "monthly", inps_18_month_alert_enabled = true });
        _ = await owner.CreateAsync(Policies, new { code = "IT-ROL", name = "ROL", country = "IT", leave_type = "IT_PermessiROL", unit_mode = "hours", annual_entitlement = 10, accrual_frequency = "yearly" });
        _ = await owner.CreateAsync(Policies, new { code = "IT-EXF", name = "Ex festivita", country = "IT", leave_type = "IT_ExFestivita", unit_mode = "hours", annual_entitlement = 32, accrual_frequency = "none" });
        _ = await owner.CreateAsync(Policies, new { code = "IT-OLD", name = "Old", country = "IT", leave_type = "SickLeave_Malattia", unit_mode = "days", annual_entitlement = 10, accrual_frequency = "monthly", is_active = false });

        var december = await AccrueAsync(owner, new { fiscal_year = 2019, month = 12 });
        Assert.Equal(2, december.GetProperty("processed_ledgers").GetInt32());

        var march = await AccrueAsync(owner, new { fiscal_year = 2020, month = 3 });
        Assert.Equal(5, march.GetProperty("processed_ledgers").GetInt32());
        var adaVacation = Ledger(march, "Ada Rossi", Vacation);
        Assert.Equal(2m, adaVacation.GetProperty("prior_year_carry_over").AsDecimal());
        Assert.Equal(2m, adaVacation.GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal(24m, adaVacation.GetProperty("annual_entitlement_target").AsDecimal());
        Assert.Equal(4m, adaVacation.GetProperty("projected_year_end_balance").AsDecimal());
        Assert.Equal(2m, adaVacation.GetProperty("expiring_carry_over_amount").AsDecimal());
        Assert.Equal("2020-01-31", adaVacation.GetProperty("expiration_deadline_date").GetString());
        Assert.Equal("expired", adaVacation.GetProperty("deadline_alert_level").GetString());
        Assert.Equal("2020-03", adaVacation.GetProperty("last_accrued_period").GetString());
        var journal = adaVacation.GetProperty("accrual_journal").GetProperty("2020-03");
        Assert.Equal(2m, journal.GetProperty("amount").AsDecimal());
        Assert.Equal(1m, journal.GetProperty("fte_factor").AsDecimal());
        Assert.Equal("days", adaVacation.GetProperty("unit_mode").GetString());
        Assert.Equal("CH", adaVacation.GetProperty("country").GetString());
        Assert.Equal(0.65m, Ledger(march, "Dan Verdi", Vacation).GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal(2.65m, Ledger(march, "Dan Verdi", Vacation).GetProperty("projected_year_end_balance").AsDecimal());
        var cy = Ledger(march, "Cy Blu", Vacation);
        Assert.Equal(1.35m, cy.GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal(0.68m, cy.GetProperty("accrual_journal").GetProperty("2020-03").GetProperty("service_factor").AsDecimal());
        Assert.Equal("none", cy.GetProperty("deadline_alert_level").GetString());
        var boVacation = Ledger(march, "Bo Neri", Vacation);
        Assert.Equal(1m, boVacation.GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal(12m, boVacation.GetProperty("annual_entitlement_target").AsDecimal());
        Assert.Equal(0.5m, boVacation.GetProperty("accrual_journal").GetProperty("2020-03").GetProperty("fte_factor").AsDecimal());
        var boRol = Ledger(march, "Bo Neri", "IT_PermessiROL");
        Assert.Equal(5m, boRol.GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal("hours", boRol.GetProperty("unit_mode").GetString());

        var repeated = await AccrueAsync(owner, new { fiscal_year = 2020, month = 3 });
        Assert.Equal(5, repeated.GetProperty("processed_ledgers").GetInt32());
        Assert.Equal(2m, Ledger(repeated, "Ada Rossi", Vacation).GetProperty("accrued_ytd").AsDecimal());
        _ = Assert.Single(Ledger(repeated, "Ada Rossi", Vacation).GetProperty("accrual_journal").EnumerateObject());

        var april = await AccrueAsync(owner, new { fiscal_year = 2020, month = 4 });
        Assert.Equal(4, april.GetProperty("processed_ledgers").GetInt32());
        Assert.Equal(4m, Ledger(april, "Ada Rossi", Vacation).GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal("2020-04", Ledger(april, "Ada Rossi", Vacation).GetProperty("last_accrued_period").GetString());
        Assert.Equal(5m, Ledger(april, "Bo Neri", "IT_PermessiROL").GetProperty("accrued_ytd").AsDecimal());
        var onlyAda = await AccrueAsync(owner, new { fiscal_year = 2020, month = 3, employee_id = ada });
        Assert.Equal(1, onlyAda.GetProperty("processed_ledgers").GetInt32());

        using var all = await owner.GetAtAsync($"{Ledgers}?fiscal_year=2020");
        using var swiss = await owner.GetAtAsync($"{Ledgers}?fiscal_year=2020&country=ch");
        using var rol = await owner.GetAtAsync($"{Ledgers}?leave_type=IT_PermessiROL");
        using var byEmployee = await owner.GetAtAsync($"{Ledgers}?employee_id={bo}");
        using var nobody = await owner.GetAtAsync($"{Ledgers}?employee_id=nope");
        using var year = await owner.GetAtAsync($"{Ledgers}?fiscal_year=2019");
        using var notAYear = await owner.GetAtAsync($"{Ledgers}?fiscal_year=soon");
        using var sorted = await owner.GetAtAsync($"{Ledgers}?sort_by=country");
        using var values = await owner.GetAtAsync($"{Ledgers}?grid_values=leave_type");
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(5, rows.Length);
        Assert.Equal("IT_PermessiROL", rows[^1].GetProperty("leave_type").GetString());
        Assert.Equal(3, (await swiss.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Single((await rol.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2, (await byEmployee.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await nobody.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(2, (await year.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Empty((await notAYear.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var own = await member.GetAtAsync($"{Ledgers}?employee_id={bo}");
        using var strangers = await reader.GetAtAsync(Ledgers);
        var mine = (await own.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(2, mine.Length);
        Assert.All(mine, x => Assert.Equal("Ada Rossi", x.GetProperty("employee_name").GetString()));
        Assert.Empty((await strangers.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        var italian = await AccrueAsync(owner, new { fiscal_year = 2020, month = 3, country = "IT" });
        Assert.Equal(8, italian.GetProperty("processed_ledgers").GetInt32());

        using var noBody = await owner.PostAsJsonAsync(Accruals, new { });
        using var broken = await owner.PostAsJsonAsync(Accruals, new { fiscal_year = 1999, month = 13, country = "FR" });
        using var types = await owner.PostAsJsonAsync(Accruals, new { fiscal_year = "soon", month = "May", employee_id = "nope" });
        using var byMember = await member.PostAsJsonAsync(Accruals, new { fiscal_year = 2020, month = 3 });
        using var byReader = await reader.PostAsJsonAsync(Accruals, new { fiscal_year = 2020, month = 3 });
        var missing = await noBody.ReadJsonAsync();
        Assert.True(missing.HasError("fiscal_year"));
        Assert.True(missing.HasError("month"));
        var invalid = await broken.ReadJsonAsync();
        Assert.True(invalid.HasError("fiscal_year"));
        Assert.True(invalid.HasError("month"));
        Assert.True(invalid.HasError("country"));
        var wrongTypes = await types.ReadJsonAsync();
        Assert.True(wrongTypes.HasError("fiscal_year"));
        Assert.True(wrongTypes.HasError("month"));
        Assert.True(wrongTypes.HasError("employee_id"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>The payroll summary adds the approved absences of the month by employee, keeps the employees with a curtailment and is for managers only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task PayrollSummary_AddsTheApprovedAbsences_OfTheMonth()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmPayroll");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", null, e => e.Currency = "CHF");
        var bo = await HireAsync(owner, "Bo", "Neri", null, _ => { });
        var cy = await HireAsync(owner, "Cy", "Blu", null, e => e.Currency = "CHF");
        var bank = (await owner.CreateAsync(Types, new { code = "BANK", name = "Hours bank", category = "other", annual_entitlement_hours = 0, accrual_frequency = "none" })).Id();
        var first = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type_id = bank, start_date = "2027-03-10", end_date = "2027-03-12", total_hours = 24 });
        var second = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type_id = bank, start_date = "2027-03-20", end_date = "2027-03-20", total_hours = 8 });
        var italian = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type_id = bank, start_date = "2027-03-15", end_date = "2027-03-15", total_hours = 8 });
        _ = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type_id = bank, start_date = "2027-03-16", end_date = "2027-03-16", total_hours = 8 });
        foreach (var request in new[] { first, second, italian })
        {
            using var approved = await owner.PostAtAsync($"{Requests}/{request.Id()}/approve");
            Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        }

        await SeedAsync(
            world.Tenant,
            new LmAccrualLedger { EmployeeId = Guid.Parse(cy), FiscalYear = 2027, Country = "CH", LeaveType = Vacation, CurtailmentReductionYtd = 1.5m },
            new LmAccrualLedger { EmployeeId = Guid.Parse(ada), FiscalYear = 2027, Country = "CH", LeaveType = Vacation, CurtailmentReductionYtd = 0.5m },
            new LmAccrualLedger { EmployeeId = Guid.Parse(ada), FiscalYear = 2027, Country = "CH", LeaveType = LmLeaveTypeCodes.ItExFestivita, CurtailmentReductionYtd = 0.25m },
            new LmAccrualLedger { EmployeeId = Guid.NewGuid(), FiscalYear = 2027, Country = "CH", LeaveType = Vacation });

        using var summary = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=3");
        using var swiss = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=3&country=ch");
        using var italy = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=3&country=IT");
        using var quiet = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=7");
        using var current = await owner.GetAtAsync($"{Base}/integrations/payroll-summary");
        var rows = (await summary.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(3, rows.Length);
        var adaRow = Assert.Single(rows, x => string.Equals(x.GetProperty("employee_name").GetString(), "Ada Rossi", StringComparison.Ordinal));
        Assert.Equal("CH", adaRow.GetProperty("country").GetString());
        Assert.Equal(2027, adaRow.GetProperty("year").GetInt32());
        Assert.Equal(3, adaRow.GetProperty("month").GetInt32());
        Assert.Equal(32m, adaRow.GetProperty("total_absence_hours").AsDecimal());
        Assert.Equal(first.GetProperty("total_days").AsDecimal() + second.GetProperty("total_days").AsDecimal(), adaRow.GetProperty("total_absence_days").AsDecimal());
        Assert.Equal(32m, adaRow.GetProperty("by_leave_type").GetProperty("BANK").AsDecimal());
        Assert.Equal(0.75m, adaRow.GetProperty("curtailment_reduction_days").AsDecimal());
        Assert.Empty(adaRow.GetProperty("inps_puc_protocols").EnumerateArray());
        Assert.Empty(adaRow.GetProperty("suva_claims").EnumerateArray());
        Assert.Empty(adaRow.GetProperty("inail_claims").EnumerateArray());
        var boRow = Assert.Single(rows, x => string.Equals(x.GetProperty("employee_name").GetString(), "Bo Neri", StringComparison.Ordinal));
        Assert.Equal("IT", boRow.GetProperty("country").GetString());
        Assert.Equal(8m, boRow.GetProperty("total_absence_hours").AsDecimal());
        var cyRow = Assert.Single(rows, x => string.Equals(x.GetProperty("employee_name").GetString(), "Cy Blu", StringComparison.Ordinal));
        Assert.Equal("CH", cyRow.GetProperty("country").GetString());
        Assert.Equal(0m, cyRow.GetProperty("total_absence_hours").AsDecimal());
        Assert.Equal(1.5m, cyRow.GetProperty("curtailment_reduction_days").AsDecimal());
        Assert.Empty(cyRow.GetProperty("by_leave_type").EnumerateObject());
        Assert.Equal(2, (await swiss.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("Bo Neri", Assert.Single((await italy.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("employee_name").GetString());
        Assert.Equal(2, (await quiet.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);

        using var month = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=13");
        using var year = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=1999");
        using var country = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?country=FR");
        using var byMember = await member.GetAtAsync($"{Base}/integrations/payroll-summary");
        using var byReader = await reader.GetAtAsync($"{Base}/integrations/payroll-summary");
        Assert.True((await month.ReadJsonAsync()).HasError("month"));
        Assert.True((await year.ReadJsonAsync()).HasError("year"));
        Assert.True((await country.ReadJsonAsync()).HasError("country"));
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
    }

    /// <summary>The comporto and curtailment take the window, ceiling, grace months and vacation entitlement from the policies, list the vacation deadlines and write the curtailment to the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Comporto_AndCurtailment_FollowThePolicies_AndWriteTheLedger()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmPolicyComporto");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", memberId, e =>
        {
            e.HireDate = new DateOnly(2019, 1, 1);
            e.Currency = "CHF";
        });
        var bo = await HireAsync(owner, "Bo", "Neri", null, e => e.HireDate = new DateOnly(2019, 1, 1));
        _ = await owner.CreateAsync(Policies, new { code = "CH-VAC", name = "Ferien", country = "CH", leave_type = Vacation, unit_mode = "days", annual_entitlement = 25, accrual_frequency = "monthly", ch_curtailment_grace_months = 0, expiration_months = 1 });
        _ = await owner.CreateAsync(Policies, new { code = "IT-SICK", name = "Malattia", country = "IT", leave_type = "SickLeave_Malattia", unit_mode = "days", annual_entitlement = 0, accrual_frequency = "none", comporto_window_months = 6, comporto_max_days = 30 });
        _ = await owner.CreateAsync(Policies, new { code = "IT-SICK-OLD", name = "Old", country = "IT", leave_type = "SickLeave_Malattia", unit_mode = "days", annual_entitlement = 0, accrual_frequency = "none", comporto_max_days = 10, is_active = false });
        var military = (await owner.CreateAsync(Types, new { code = "MIL", name = "Military", category = "military", annual_entitlement_hours = 0, accrual_frequency = "none" })).Id();
        var sick = (await owner.CreateAsync(Types, new { code = "SICK", name = "Sick", category = "sick", annual_entitlement_hours = 0, accrual_frequency = "none", requires_approval = false, is_paid = false })).Id();
        var service = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type_id = military, start_date = "2027-01-01", end_date = "2027-04-10", total_hours = 800 });
        var today = DateTime.UtcNow.Date;
        var illness = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type_id = sick, start_date = Day(today.AddDays(-20)), end_date = Day(today.AddDays(-16)), total_hours = 40 });
        using var approved = await owner.PostAtAsync($"{Requests}/{service.Id()}/approve");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);

        var before = (await EvaluateAsync(owner, $"employee_id={ada}&country=CH&fiscal_year=2027&apply_curtailment=true")).GetProperty("swiss_curtailment");
        Assert.Equal(0, before.GetProperty("grace_months").GetInt32());
        Assert.Equal(25m, before.GetProperty("art329a_base_entitlement_days").AsDecimal());
        Assert.Equal(100m, before.GetProperty("qualifying_absence_days").AsDecimal());
        Assert.Equal(3, before.GetProperty("reducible_months").GetInt32());
        Assert.Equal("3/12", before.GetProperty("reduction_fraction").GetString());
        Assert.Equal(6.25m, before.GetProperty("reduction_days").AsDecimal());
        Assert.Equal(18.75m, before.GetProperty("net_entitlement_days").AsDecimal());
        Assert.False(before.GetProperty("applied_to_ledger").GetBoolean());

        _ = await AccrueAsync(owner, new { fiscal_year = 2026, month = 12 });
        _ = await AccrueAsync(owner, new { fiscal_year = 2027, month = 4 });
        var applied = await EvaluateAsync(owner, $"employee_id={ada}&country=CH&fiscal_year=2027&apply_curtailment=true");
        Assert.True(applied.GetProperty("swiss_curtailment").GetProperty("applied_to_ledger").GetBoolean());
        var alert = Assert.Single(applied.GetProperty("vacation_deadline_alerts").EnumerateArray());
        Assert.Equal(Vacation, alert.GetProperty("leave_type").GetString());
        Assert.Equal(2027, alert.GetProperty("fiscal_year").GetInt32());
        Assert.Equal("2027-01-31", alert.GetProperty("deadline_date").GetString());
        Assert.Equal(2.08m, alert.GetProperty("expiring_amount").AsDecimal());
        Assert.Equal(AlertLevel(new DateOnly(2027, 1, 31).DayNumber - DateOnly.FromDateTime(DateTime.UtcNow).DayNumber), alert.GetProperty("alert_level").GetString());
        var again = await EvaluateAsync(owner, $"employee_id={ada}&country=CH&fiscal_year=2027&apply_curtailment=1");
        Assert.True(again.GetProperty("swiss_curtailment").GetProperty("applied_to_ledger").GetBoolean());

        using var ledgers = await owner.GetAtAsync($"{Ledgers}?employee_id={ada}&fiscal_year=2027");
        var ledger = Assert.Single((await ledgers.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(6.25m, ledger.GetProperty("curtailment_reduction_ytd").AsDecimal());
        Assert.Equal(2.08m, ledger.GetProperty("prior_year_carry_over").AsDecimal());
        Assert.Equal(2.08m, ledger.GetProperty("accrued_ytd").AsDecimal());
        Assert.Equal(-2.09m, ledger.GetProperty("projected_year_end_balance").AsDecimal());

        var swissOwn = await EvaluateAsync(member, $"employee_id={ada}&country=CH&fiscal_year=2027");
        Assert.Equal(6.25m, swissOwn.GetProperty("swiss_curtailment").GetProperty("reduction_days").AsDecimal());
        var withoutAlerts = await EvaluateAsync(owner, $"employee_id={ada}&country=CH&fiscal_year=2026");
        Assert.Empty(withoutAlerts.GetProperty("vacation_deadline_alerts").EnumerateArray());

        var comporto = (await EvaluateAsync(owner, $"employee_id={bo}")).GetProperty("italian_comporto");
        var sickDays = illness.GetProperty("total_days").AsDecimal();
        Assert.True(comporto.GetProperty("applicable").GetBoolean());
        Assert.Equal(6, comporto.GetProperty("window_months").GetInt32());
        Assert.Equal(30, comporto.GetProperty("max_days").GetInt32());
        Assert.Equal(sickDays, comporto.GetProperty("sick_days_in_window").AsDecimal());
        Assert.Equal(30m - sickDays, comporto.GetProperty("remaining_days").AsDecimal());
        Assert.Equal(decimal.Round(sickDays / 30m * 100m, 2, MidpointRounding.AwayFromZero), comporto.GetProperty("utilization_percent").AsDecimal());
    }

    private static string AlertLevel(int daysLeft) => daysLeft switch
    {
        < 0 => "expired",
        <= 30 => "critical",
        <= 90 => "warning",
        _ => "none",
    };

    private static string Day(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static object Policy(string code, string country = "CH") => new
    {
        code,
        name = $"Policy {code}",
        country,
        leave_type = Vacation,
        unit_mode = "days",
        annual_entitlement = 25,
        accrual_frequency = "monthly",
    };

    private static JsonElement Ledger(JsonElement run, string employee, string leaveType) =>
        run.GetProperty("ledgers").EnumerateArray().First(x =>
            string.Equals(x.GetProperty("employee_name").GetString(), employee, StringComparison.Ordinal)
            && string.Equals(x.GetProperty("leave_type").GetString(), leaveType, StringComparison.Ordinal));

    private static async Task<JsonElement> EvaluateAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Base}/comporto-curtailment?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> AccrueAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Accruals, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private async Task<string> HireAsync(HttpClient owner, string first, string last, Guid? userId, Action<Employee> change)
    {
        var email = $"{first}.{last}.{Guid.NewGuid():N}@example.test".ToLowerInvariant();
        var created = userId is { } user
            ? await owner.CreateAsync(Employees, new { first_name = first, last_name = last, work_email = email, base_annual_salary = 30000, user_id = user })
            : await owner.CreateAsync(Employees, new { first_name = first, last_name = last, work_email = email, base_annual_salary = 30000 });
        var id = Guid.Parse(created.Id());
        _ = await factory.InGlobalScopeAsync(async db =>
        {
            var employee = await db.Set<Employee>().IgnoreQueryFilters().FirstAsync(x => x.Id == id);
            change(employee);
            return await db.SaveChangesAsync();
        });
        return id.ToString();
    }

    private Task SeedAsync(Guid tenant, params LmAccrualLedger[] rows) =>
        factory.InGlobalScopeAsync(async db =>
        {
            foreach (var row in rows)
            {
                row.AssignTenant(tenant);
                _ = db.Add(row);
            }

            return await db.SaveChangesAsync();
        });

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}
