// <copyright file="LeaveManagementCalendarsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The department calendar, the comporto and curtailment evaluation and the holiday calendars of leave management over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class LeaveManagementCalendarsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/leave-management";
    private const string Employees = "/api/v1/hr/employees";
    private const string Types = "/api/v1/hr/leave-types";
    private const string Requests = "/api/v1/hr/leave-requests";

    /// <summary>The calendar counts the absences of the department day by day, marks holidays and weekends and the days below the minimum staffing.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DepartmentCalendar_CountsAbsences_Holidays_AndTheStaffingMinimum()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmGantt");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var department = (await owner.CreateAsync("/api/v1/hr/departments", new { code = "OPS", name = "Operations" })).Id();
        var ada = (await owner.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada.lm@example.test", base_annual_salary = 30000, department_id = department })).Id();
        var bo = (await owner.CreateAsync(Employees, new { first_name = "Bo", last_name = "Neri", work_email = "bo.lm@example.test", base_annual_salary = 30000, department_id = department })).Id();
        _ = await owner.CreateAsync(Employees, new { first_name = "Cy", last_name = "Blu", work_email = "cy.lm@example.test", base_annual_salary = 30000 });
        var bank = (await owner.CreateAsync(Types, new { code = "BANK", name = "Hours bank", category = "other", annual_entitlement_hours = 0, accrual_frequency = "none" })).Id();
        _ = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type_id = bank, start_date = "2027-03-10", end_date = "2027-03-12", total_hours = 24 });
        _ = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type_id = bank, start_date = "2027-03-11", end_date = "2027-03-11", total_hours = 8 });
        await SeedAsync(
            world.Tenant,
            new LmStaffingThreshold { DepartmentId = Guid.Parse(department), MinPresentCount = 2, MinPresentPercent = 0m, EnforceHardBlock = true },
            new LmHolidayCalendar
            {
                Code = "CH-TI-2027",
                Name = "Ticino 2027",
                Country = "CH",
                CantonOrProvinceCode = "TI",
                Year = 2027,
                HolidaysJson = """[{"date":"2027-03-12","name":"Custom holiday","scope":"cantonal"}]""",
            });

        using var response = await owner.GetAtAsync($"{Base}/department-calendar?from=2027-03-08&to=2027-03-14&department_id={department}&canton_or_province_code=ti");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var days = data.GetProperty("days").EnumerateArray().ToArray();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, data.GetProperty("total_employees").GetInt32());
        Assert.Equal("CH", data.GetProperty("country").GetString());
        Assert.Equal(7, days.Length);
        Assert.Equal(2, data.GetProperty("threshold").GetProperty("effective_min_required").GetInt32());
        Assert.True(data.GetProperty("threshold").GetProperty("enforce_hard_block").GetBoolean());

        Assert.Equal("Mon", days[0].GetProperty("weekday").GetString());
        Assert.False(days[0].GetProperty("threshold_breached").GetBoolean());
        Assert.Equal("Wed", days[2].GetProperty("weekday").GetString());
        Assert.Equal(1, days[2].GetProperty("absent_count").GetInt32());
        Assert.Equal(1, days[2].GetProperty("present_count").GetInt32());
        Assert.True(days[2].GetProperty("threshold_breached").GetBoolean());
        Assert.Equal(2, days[3].GetProperty("absent_count").GetInt32());
        Assert.Equal(0, days[3].GetProperty("present_count").GetInt32());
        Assert.Equal("Custom holiday", days[4].GetProperty("holiday").GetProperty("name").GetString());
        Assert.False(days[4].GetProperty("threshold_breached").GetBoolean());
        Assert.True(days[5].GetProperty("is_weekend").GetBoolean());
        Assert.Equal(JsonValueKind.Null, days[5].GetProperty("holiday").ValueKind);

        var rows = data.GetProperty("employees").EnumerateArray().ToArray();
        Assert.Equal(["Ada Rossi", "Bo Neri"], rows.Select(x => x.GetProperty("employee_name").GetString()));
        Assert.Equal("Operations", rows[0].GetProperty("department_name").GetString());
        var absence = Assert.Single(rows[0].GetProperty("absences").EnumerateArray());
        Assert.Equal("BANK", absence.GetProperty("leave_type").GetString());
        Assert.Equal("2027-03-10", absence.GetProperty("start_date").GetString());
        Assert.Equal(3m, absence.GetProperty("requested_days").AsDecimal());
        Assert.Equal(24m, absence.GetProperty("requested_hours").AsDecimal());
        Assert.Equal("pending_approval", absence.GetProperty("status").GetString());

        using var company = await reader.GetAtAsync($"{Base}/department-calendar?from=2027-03-08&to=2027-03-08");
        using var swiss = await owner.GetAtAsync($"{Base}/department-calendar?from=2028-08-01&to=2028-08-01&country=ch");
        using var italy = await owner.GetAtAsync($"{Base}/department-calendar?from=2027-03-29&to=2027-04-25&country=IT");
        using var thisMonth = await owner.GetAtAsync($"{Base}/department-calendar");
        using var unknownDepartment = await owner.GetAtAsync($"{Base}/department-calendar?department_id={Guid.NewGuid()}");
        using var malformedDepartment = await owner.GetAtAsync($"{Base}/department-calendar?department_id=nope");
        var all = (await company.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(3, all.GetProperty("total_employees").GetInt32());
        Assert.Equal(JsonValueKind.Null, all.GetProperty("threshold").ValueKind);
        var national = (await swiss.ReadJsonAsync()).GetProperty("data").GetProperty("days")[0].GetProperty("holiday");
        Assert.Equal("federal", national.GetProperty("scope").GetString());
        var italian = (await italy.ReadJsonAsync()).GetProperty("data").GetProperty("days").EnumerateArray().Where(x => x.GetProperty("holiday").ValueKind == JsonValueKind.Object).ToArray();
        Assert.Equal(["Lunedì dell'Angelo", "Festa della Liberazione"], italian.Select(x => x.GetProperty("holiday").GetProperty("name").GetString()));
        Assert.True(italian[1].GetProperty("holiday").GetProperty("is_sunday").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, thisMonth.StatusCode);
        Assert.Equal(0, (await unknownDepartment.ReadJsonAsync()).GetProperty("data").GetProperty("total_employees").GetInt32());
        Assert.Equal(0, (await malformedDepartment.ReadJsonAsync()).GetProperty("data").GetProperty("total_employees").GetInt32());
    }

    /// <summary>The calendar refuses days that are not days, a period that is reversed or longer than a year and an unknown country.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task DepartmentCalendar_RefusesAnInvalidPeriod()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmGanttInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var garbage = await owner.GetAtAsync($"{Base}/department-calendar?from=01/03/2027&to=later&country=FR");
        using var reversed = await owner.GetAtAsync($"{Base}/department-calendar?from=2027-03-10&to=2027-03-01");
        using var tooLong = await owner.GetAtAsync($"{Base}/department-calendar?from=2025-01-01&to=2027-06-01");
        using var openEnd = await owner.GetAtAsync($"{Base}/department-calendar?from=2001-01-01");

        var errors = await garbage.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True(errors.HasError("country"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await openEnd.ReadJsonAsync()).HasError("to"));
    }

    /// <summary>The comporto counts the sick days of the window and the curtailment the approved absences of the year.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Comporto_AndCurtailment_AreEvaluatedFromTheLeaveRequests()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmComporto");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var today = DateTime.UtcNow.Date;
        var year = today.Year;
        var sickEmployee = (await owner.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada.sick@example.test", base_annual_salary = 30000, user_id = memberId })).Id();
        var armyEmployee = (await owner.CreateAsync(Employees, new { first_name = "Bo", last_name = "Neri", work_email = "bo.army@example.test", base_annual_salary = 30000 })).Id();
        var sick = (await owner.CreateAsync(Types, new { code = "SICK", name = "Sick", category = "sick", annual_entitlement_hours = 0, accrual_frequency = "none", requires_approval = false, is_paid = false })).Id();
        var military = (await owner.CreateAsync(Types, new { code = "MIL", name = "Military", category = "military", annual_entitlement_hours = 0, accrual_frequency = "none" })).Id();
        var illness = await owner.CreateAsync(Requests, new { employee_id = sickEmployee, leave_type_id = sick, start_date = Day(today.AddDays(-20)), end_date = Day(today.AddDays(-16)), total_hours = 40 });
        var service = await owner.CreateAsync(Requests, new { employee_id = armyEmployee, leave_type_id = military, start_date = $"{year.ToString(CultureInfo.InvariantCulture)}-01-01", end_date = $"{year.ToString(CultureInfo.InvariantCulture)}-04-10", total_hours = 800 });
        var sickDays = illness.GetProperty("total_days").AsDecimal();

        var italian = await EvaluateAsync(owner, $"employee_id={sickEmployee}&fiscal_year={year.ToString(CultureInfo.InvariantCulture)}");
        var comporto = italian.GetProperty("italian_comporto");
        Assert.Equal("IT", italian.GetProperty("country").GetString());
        Assert.Equal("Ada Rossi", italian.GetProperty("employee_name").GetString());
        Assert.True(comporto.GetProperty("applicable").GetBoolean());
        Assert.Equal(sickDays, comporto.GetProperty("sick_days_in_window").AsDecimal());
        Assert.Equal(180m - sickDays, comporto.GetProperty("remaining_days").AsDecimal());
        Assert.Equal("ok", comporto.GetProperty("status").GetString());
        Assert.False(italian.GetProperty("swiss_curtailment").GetProperty("applicable").GetBoolean());
        Assert.Empty(italian.GetProperty("vacation_deadline_alerts").EnumerateArray());

        var swiss = await EvaluateAsync(owner, $"employee_id={sickEmployee}&country=ch");
        Assert.False(swiss.GetProperty("italian_comporto").GetProperty("applicable").GetBoolean());
        Assert.True(swiss.GetProperty("swiss_curtailment").GetProperty("applicable").GetBoolean());
        Assert.Equal(year, swiss.GetProperty("fiscal_year").GetInt32());

        var beforeApproval = await EvaluateAsync(owner, $"employee_id={armyEmployee}&country=CH&fiscal_year={year.ToString(CultureInfo.InvariantCulture)}");
        Assert.Equal(0m, beforeApproval.GetProperty("swiss_curtailment").GetProperty("qualifying_absence_days").AsDecimal());
        using var approved = await owner.PostAtAsync($"{Requests}/{service.Id()}/approve");
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        var curtailed = (await EvaluateAsync(owner, $"employee_id={armyEmployee}&country=CH&fiscal_year={year.ToString(CultureInfo.InvariantCulture)}")).GetProperty("swiss_curtailment");
        var served = DateTime.IsLeapYear(year) ? 101m : 100m;
        Assert.Equal(served, curtailed.GetProperty("qualifying_absence_days").AsDecimal());
        Assert.Equal(3, curtailed.GetProperty("full_absence_months").GetInt32());
        Assert.Equal(2, curtailed.GetProperty("reducible_months").GetInt32());
        Assert.Equal("2/12", curtailed.GetProperty("reduction_fraction").GetString());
        Assert.Equal(20m, curtailed.GetProperty("art329a_base_entitlement_days").AsDecimal());
        Assert.Equal(3.33m, curtailed.GetProperty("reduction_days").AsDecimal());
        Assert.Equal(16.67m, curtailed.GetProperty("net_entitlement_days").AsDecimal());
        Assert.False(curtailed.GetProperty("applied_to_ledger").GetBoolean());

        var applied = (await EvaluateAsync(owner, $"employee_id={armyEmployee}&country=CH&fiscal_year={year.ToString(CultureInfo.InvariantCulture)}&apply_curtailment=true")).GetProperty("swiss_curtailment");
        Assert.False(applied.GetProperty("applied_to_ledger").GetBoolean());

        var own = await EvaluateAsync(member, $"employee_id={sickEmployee}");
        Assert.Equal(sickDays, own.GetProperty("italian_comporto").GetProperty("sick_days_in_window").AsDecimal());
        using var someoneElse = await member.GetAtAsync($"{Base}/comporto-curtailment?employee_id={armyEmployee}");
        using var ownApply = await member.GetAtAsync($"{Base}/comporto-curtailment?employee_id={sickEmployee}&apply_curtailment=1");
        using var byReader = await reader.GetAtAsync($"{Base}/comporto-curtailment?employee_id={sickEmployee}");
        using var strangerId = await member.GetAtAsync($"{Base}/comporto-curtailment?employee_id=nope");
        Assert.Equal(HttpStatusCode.Forbidden, someoneElse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownApply.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, strangerId.StatusCode);

        using var missing = await owner.GetAtAsync($"{Base}/comporto-curtailment");
        using var unknown = await owner.GetAtAsync($"{Base}/comporto-curtailment?employee_id={Guid.NewGuid()}");
        using var malformed = await owner.GetAtAsync($"{Base}/comporto-curtailment?employee_id=nope");
        using var badYear = await owner.GetAtAsync($"{Base}/comporto-curtailment?employee_id={sickEmployee}&fiscal_year=1999");
        using var notAYear = await owner.GetAtAsync($"{Base}/comporto-curtailment?employee_id={sickEmployee}&fiscal_year=soon&country=FR");
        Assert.True((await missing.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, malformed.StatusCode);
        Assert.True((await badYear.ReadJsonAsync()).HasError("fiscal_year"));
        var wrong = await notAYear.ReadJsonAsync();
        Assert.True(wrong.HasError("fiscal_year"));
        Assert.True(wrong.HasError("country"));
    }

    /// <summary>The holiday calendars are listed latest year first and narrowed by country, year and canton.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task HolidayCalendars_AreListed_AndNarrowed()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmHolidays");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        await SeedAsync(
            world.Tenant,
            new LmHolidayCalendar { Code = "CH-TI-2026", Name = "Ticino 2026", Country = "CH", CantonOrProvinceCode = "TI", Year = 2026, HolidaysJson = """[{"date":"2026-08-01","name":"National Day","scope":"federal","is_sunday":true}]""", WorkingDaysJson = """["MON","TUE"]""" },
            new LmHolidayCalendar { Code = "CH-ZH-2027", Name = "Zurich 2027", Country = "CH", CantonOrProvinceCode = "ZH", Year = 2027, SundayHolidayRule = LmSundayHolidayRules.None },
            new LmHolidayCalendar { Code = "IT-MI-2027", Name = "Milano 2027", Country = "IT", CantonOrProvinceCode = "MI", Year = 2027, IsActive = false });

        using var all = await member.GetAtAsync($"{Base}/holiday-calendars");
        using var swiss = await owner.GetAtAsync($"{Base}/holiday-calendars?country=ch");
        using var year = await owner.GetAtAsync($"{Base}/holiday-calendars?year=2026");
        using var canton = await owner.GetAtAsync($"{Base}/holiday-calendars?canton_or_province_code=zh&country=CH&year=2027");
        using var none = await owner.GetAtAsync($"{Base}/holiday-calendars?country=IT&year=2026");
        using var sorted = await owner.GetAtAsync($"{Base}/holiday-calendars?sort_by=code");
        using var values = await owner.GetAtAsync($"{Base}/holiday-calendars?grid_values=country");

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        Assert.Equal(["CH-ZH-2027", "IT-MI-2027", "CH-TI-2026"], rows.Select(x => x.GetProperty("code").GetString()));
        var ticino = rows[2];
        Assert.Equal("compensatory_pay_or_day", ticino.GetProperty("sunday_holiday_rule").GetString());
        var holiday = Assert.Single(ticino.GetProperty("holidays").EnumerateArray());
        Assert.Equal("2026-08-01", holiday.GetProperty("date").GetString());
        Assert.True(holiday.GetProperty("is_sunday").GetBoolean());
        Assert.Equal(["MON", "TUE"], ticino.GetProperty("working_days").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(["MON", "TUE", "WED", "THU", "FRI"], rows[0].GetProperty("working_days").EnumerateArray().Select(x => x.GetString()));
        Assert.Empty(rows[0].GetProperty("holidays").EnumerateArray());
        Assert.Equal("none", rows[0].GetProperty("sunday_holiday_rule").GetString());
        Assert.False(rows[1].GetProperty("is_active").GetBoolean());

        Assert.Equal(2, (await swiss.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal("CH-TI-2026", Assert.Single((await year.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        Assert.Equal("CH-ZH-2027", Assert.Single((await canton.ReadJsonAsync()).GetProperty("data").EnumerateArray()).GetProperty("code").GetString());
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    private static string Day(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static async Task<JsonElement> EvaluateAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Base}/comporto-curtailment?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private Task SeedAsync(Guid tenant, params ITenantEntity[] rows) =>
        factory.InGlobalScopeAsync(async db =>
        {
            foreach (var row in rows)
            {
                row.AssignTenant(tenant);
                _ = db.Add((object)row);
            }

            return await db.SaveChangesAsync();
        });

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);
}
