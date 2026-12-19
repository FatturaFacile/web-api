// <copyright file="HumanResourcesAnalyticsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The workforce analytics over HTTP: headcount, turnover, tenure, absenteeism, positions and upcoming expiries.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesAnalyticsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Analytics = "/api/v1/hr/analytics";

    /// <summary>The headcount is counted on a day by department, contract type and employment type, with a month-end series.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Headcount_IsCounted_OnADay()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsHeadcount");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var staff = await SeedAsync(world.Tenant);

        using var response = await owner.GetAtAsync($"{Analytics}/headcount?as_of=2026-08-31&from=2026-05-01&to=2026-08-31");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("2026-08-31", data.GetProperty("as_of").GetString());
        Assert.Equal(4, data.GetProperty("total").GetInt32());
        var departments = data.GetProperty("by_department").EnumerateArray().ToList();
        Assert.Equal(3, departments.Count);
        Assert.Equal(staff.Sales.ToString(), departments[0].GetProperty("department_id").GetString());
        Assert.Equal("Sales", departments[0].GetProperty("department_name").GetString());
        Assert.Equal(2, departments[0].GetProperty("headcount").GetInt32());
        Assert.Contains(departments, x => x.GetProperty("department_id").ValueKind == JsonValueKind.Null && x.GetProperty("department_name").ValueKind == JsonValueKind.Null);
        var contracts = data.GetProperty("by_contract_type").EnumerateArray().ToDictionary(x => x.GetProperty("contract_type").GetString()!, x => x.GetProperty("headcount").GetInt32());
        Assert.Equal(new Dictionary<string, int> { ["unknown"] = 2, ["permanent"] = 1, ["fixed_term"] = 1 }, contracts);
        Assert.Equal("unknown", data.GetProperty("by_contract_type")[0].GetProperty("contract_type").GetString());
        var employment = data.GetProperty("by_employment_type");
        Assert.Equal("full_time", employment[0].GetProperty("employment_type").GetString());
        Assert.Equal(3, employment[0].GetProperty("headcount").GetInt32());
        Assert.Equal("part_time", employment[1].GetProperty("employment_type").GetString());
        var series = data.GetProperty("series");
        Assert.Equal(["2026-05", "2026-06", "2026-07", "2026-08"], series.EnumerateArray().Select(x => x.GetProperty("period").GetString()));
        Assert.Equal(["2026-05-31", "2026-06-30", "2026-07-31", "2026-08-31"], series.EnumerateArray().Select(x => x.GetProperty("date").GetString()));
        Assert.Equal([5, 5, 4, 4], series.EnumerateArray().Select(x => x.GetProperty("headcount").GetInt32()));

        using var today = await owner.GetAtAsync($"{Analytics}/headcount");
        var current = (await today.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(12, current.GetProperty("series").GetArrayLength());
        Assert.Equal(DateOnly.FromDateTime(DateTime.UtcNow).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), current.GetProperty("as_of").GetString());
    }

    /// <summary>The turnover is measured by period, with the reasons of the leavers who were interviewed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Turnover_IsMeasured_ByPeriod()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsTurnover");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await SeedAsync(world.Tenant);

        using var quarterly = await owner.GetAtAsync($"{Analytics}/turnover?from=2026-01-01&to=2026-12-31&granularity=quarter");
        var data = (await quarterly.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("quarter", data.GetProperty("granularity").GetString());
        var periods = data.GetProperty("periods");
        Assert.Equal(["2026-Q1", "2026-Q2", "2026-Q3", "2026-Q4"], periods.EnumerateArray().Select(x => x.GetProperty("period").GetString()));
        Assert.Equal("2026-07-01", periods[2].GetProperty("start").GetString());
        Assert.Equal("2026-09-30", periods[2].GetProperty("end").GetString());
        Assert.Equal([4, 5, 5, 3], periods.EnumerateArray().Select(x => x.GetProperty("opening_headcount").GetInt32()));
        Assert.Equal([5, 5, 3, 3], periods.EnumerateArray().Select(x => x.GetProperty("closing_headcount").GetInt32()));
        Assert.Equal([0, 1, 1, 0], periods.EnumerateArray().Select(x => x.GetProperty("terminations").GetInt32()));
        Assert.Equal(0m, periods[0].GetProperty("turnover_rate").AsDecimal());
        Assert.Equal(4.5m, periods[0].GetProperty("average_headcount").AsDecimal());
        Assert.Equal(20m, periods[1].GetProperty("turnover_rate").AsDecimal());
        Assert.Equal(25m, periods[2].GetProperty("turnover_rate").AsDecimal());
        var totals = data.GetProperty("totals");
        Assert.Equal("total", totals.GetProperty("period").GetString());
        Assert.Equal(1, totals.GetProperty("hires").GetInt32());
        Assert.Equal(2, totals.GetProperty("terminations").GetInt32());
        Assert.Equal(3.5m, totals.GetProperty("average_headcount").AsDecimal());
        Assert.Equal(57.14m, totals.GetProperty("turnover_rate").AsDecimal());
        var reasons = data.GetProperty("by_reason");
        Assert.Equal(1, reasons.GetArrayLength());
        Assert.Equal("resignation_personal", reasons[0].GetProperty("reason_code").GetString());
        Assert.Equal(1, data.GetProperty("leavers_without_exit_interview").GetInt32());

        using var yearly = await owner.GetAtAsync($"{Analytics}/turnover?from=2026-01-01&to=2026-12-31&granularity=year");
        Assert.Equal(["2026"], (await yearly.ReadJsonAsync()).GetProperty("data").GetProperty("periods").EnumerateArray().Select(x => x.GetProperty("period").GetString()));
        using var monthly = await owner.GetAtAsync($"{Analytics}/turnover?from=2026-01-01&to=2026-12-31");
        Assert.Equal(12, (await monthly.ReadJsonAsync()).GetProperty("data").GetProperty("periods").GetArrayLength());
        using var nobody = await owner.GetAtAsync($"{Analytics}/turnover?from=2000-01-01&to=2000-01-31");
        var quiet = (await nobody.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, quiet.GetProperty("totals").GetProperty("turnover_rate").ValueKind);
        Assert.Equal(0, quiet.GetProperty("by_reason").GetArrayLength());
        Assert.Equal(0, quiet.GetProperty("leavers_without_exit_interview").GetInt32());
        using var tooLong = await owner.GetAtAsync($"{Analytics}/turnover?from=2000-01-01&to=2030-01-01");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
        Assert.True((await tooLong.ReadJsonAsync()).HasError("from"));
    }

    /// <summary>The length of service is measured by bucket and department, for the employed and for the leavers.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Tenure_IsMeasured_ByBucketAndDepartment()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsTenure");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await SeedAsync(world.Tenant);

        using var response = await owner.GetAtAsync($"{Analytics}/tenure?as_of=2026-08-31");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4, data.GetProperty("employees").GetInt32());
        var average = data.GetProperty("average_tenure_years").AsDecimal();
        Assert.InRange(average, 3.0m, 3.7m);
        Assert.InRange(data.GetProperty("average_tenure_leavers_years").AsDecimal(), 5.0m, 5.1m);
        var distribution = data.GetProperty("distribution");
        Assert.Equal(["lt_1", "from_1_to_3", "from_3_to_5", "from_5_to_10", "gte_10"], distribution.EnumerateArray().Select(x => x.GetProperty("bucket").GetString()));
        Assert.Equal([1, 1, 1, 1, 0], distribution.EnumerateArray().Select(x => x.GetProperty("employees").GetInt32()));
        Assert.Equal(3, data.GetProperty("by_department").GetArrayLength());
        Assert.All(data.GetProperty("by_department").EnumerateArray(), x => Assert.True(x.GetProperty("average_tenure_years").AsDecimal() > 0m));

        using var none = await owner.GetAtAsync($"{Analytics}/tenure?as_of=2000-01-01");
        var empty = (await none.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, empty.GetProperty("employees").GetInt32());
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("average_tenure_years").ValueKind);
        Assert.Equal(JsonValueKind.Null, empty.GetProperty("average_tenure_leavers_years").ValueKind);
        Assert.Equal(0, empty.GetProperty("by_department").GetArrayLength());

        using var current = await owner.GetAtAsync($"{Analytics}/tenure");
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
    }

    /// <summary>The absenteeism is measured from the approved leave, apart from the planned categories.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Absenteeism_IsMeasured_FromTheApprovedLeave()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsAbsenteeism");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var staff = await SeedAsync(world.Tenant);

        using var response = await owner.GetAtAsync($"{Analytics}/absenteeism?from=2026-03-01&to=2026-03-31");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(110, data.GetProperty("scheduled_days").GetInt32());
        Assert.Equal(4.8m, data.GetProperty("absence_days").AsDecimal());
        Assert.Equal(5m, data.GetProperty("planned_leave_days").AsDecimal());
        Assert.Equal(4.36m, data.GetProperty("absenteeism_rate").AsDecimal());
        Assert.Equal(8.91m, data.GetProperty("total_leave_rate").AsDecimal());
        var categories = data.GetProperty("by_category");
        Assert.Equal(["vacation", "sick"], categories.EnumerateArray().Select(x => x.GetProperty("category").GetString()));
        Assert.True(categories[0].GetProperty("planned").GetBoolean());
        Assert.False(categories[1].GetProperty("planned").GetBoolean());
        Assert.Equal(4.8m, categories[1].GetProperty("days").AsDecimal());
        var departments = data.GetProperty("by_department").EnumerateArray().ToList();
        Assert.Equal(3, departments.Count);
        var engineering = departments.Single(x => string.Equals(x.GetProperty("department_id").GetString(), staff.Engineering.ToString(), StringComparison.Ordinal));
        Assert.Equal(44, engineering.GetProperty("scheduled_days").GetInt32());
        Assert.Equal(4.8m, engineering.GetProperty("absence_days").AsDecimal());
        Assert.Equal(10.91m, engineering.GetProperty("absenteeism_rate").AsDecimal());
        var sales = departments.Single(x => string.Equals(x.GetProperty("department_id").GetString(), staff.Sales.ToString(), StringComparison.Ordinal));
        Assert.Equal(0m, sales.GetProperty("absenteeism_rate").AsDecimal());
        Assert.Equal("Sales", sales.GetProperty("department_name").GetString());

        using var quiet = await owner.GetAtAsync($"{Analytics}/absenteeism?from=2000-01-01&to=2000-01-31");
        var none = (await quiet.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, none.GetProperty("scheduled_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, none.GetProperty("absenteeism_rate").ValueKind);
        Assert.Equal(JsonValueKind.Null, none.GetProperty("total_leave_rate").ValueKind);
        Assert.Equal(0, none.GetProperty("by_category").GetArrayLength());

        using var current = await owner.GetAtAsync($"{Analytics}/absenteeism");
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
    }

    /// <summary>The positions show their budget against the people employed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Positions_ShowTheBudgetAgainstThePeople()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsPositions");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await SeedAsync(world.Tenant);

        using var response = await owner.GetAtAsync($"{Analytics}/positions?as_of=2026-08-31");
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(4, data.GetProperty("budget").GetInt32());
        Assert.Equal(2, data.GetProperty("filled").GetInt32());
        Assert.Equal(2, data.GetProperty("open").GetInt32());
        Assert.Equal(0, data.GetProperty("open_job_postings").GetInt32());
        var positions = data.GetProperty("positions");
        Assert.Equal(["POS-A", "POS-B"], positions.EnumerateArray().Select(x => x.GetProperty("code").GetString()));
        Assert.Equal(3, positions[0].GetProperty("budget").GetInt32());
        Assert.Equal(1, positions[0].GetProperty("filled").GetInt32());
        Assert.Equal(2, positions[0].GetProperty("open").GetInt32());
        Assert.Equal(0, positions[1].GetProperty("open").GetInt32());
        Assert.Equal(0, positions[1].GetProperty("open_postings").GetInt32());

        using var current = await owner.GetAtAsync($"{Analytics}/positions");
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
    }

    /// <summary>The probation periods and contracts about to end are listed within the window.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task UpcomingExpiries_AreListed_WithinTheWindow()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsExpiries");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var staff = await SeedAsync(world.Tenant, expiries: true);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        using var standard = await owner.GetAtAsync($"{Analytics}/upcoming-expiries");
        var data = (await standard.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(90, data.GetProperty("days").GetInt32());
        Assert.Equal(today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), data.GetProperty("from").GetString());
        Assert.Equal(today.AddDays(90).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), data.GetProperty("to").GetString());
        var probations = data.GetProperty("probation_ends");
        Assert.Equal(1, probations.GetArrayLength());
        Assert.Equal(staff.Probationer.ToString(), probations[0].GetProperty("employee_id").GetString());
        Assert.Equal(10, probations[0].GetProperty("days_remaining").GetInt32());
        Assert.Equal("EX-3", probations[0].GetProperty("employee_number").GetString());
        var contracts = data.GetProperty("contract_expiries");
        Assert.Equal(1, contracts.GetArrayLength());
        Assert.Equal("CTR-SOON", contracts[0].GetProperty("contract_number").GetString());
        Assert.Equal(30, contracts[0].GetProperty("days_remaining").GetInt32());
        Assert.Equal("EX-3 Person", contracts[0].GetProperty("full_name").GetString());

        using var wide = await owner.GetAtAsync($"{Analytics}/upcoming-expiries?days=365");
        var wideData = (await wide.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, wideData.GetProperty("probation_ends").GetArrayLength());
        Assert.Equal(["CTR-SOON", "CTR-LATER"], wideData.GetProperty("contract_expiries").EnumerateArray().Select(x => x.GetProperty("contract_number").GetString()));
        Assert.Equal(100, wideData.GetProperty("contract_expiries")[1].GetProperty("days_remaining").GetInt32());

        using var narrow = await owner.GetAtAsync($"{Analytics}/upcoming-expiries?days=5");
        var narrowData = (await narrow.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, narrowData.GetProperty("probation_ends").GetArrayLength());
        Assert.Equal(0, narrowData.GetProperty("contract_expiries").GetArrayLength());
    }

    /// <summary>Every analysis checks the query string and needs access to the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Analytics_ValidateTheQueryString_AndNeedAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAnalyticsRules");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        foreach (var name in new[] { "headcount", "turnover", "tenure", "absenteeism", "positions", "upcoming-expiries" })
        {
            using var badGranularity = await owner.GetAtAsync($"{Analytics}/{name}?granularity=week");
            using var zeroDays = await owner.GetAtAsync($"{Analytics}/{name}?days=0");
            using var tooManyDays = await owner.GetAtAsync($"{Analytics}/{name}?days=366");
            using var textDays = await owner.GetAtAsync($"{Analytics}/{name}?days=soon");
            using var badDate = await owner.GetAtAsync($"{Analytics}/{name}?as_of=31-12-2026");
            using var backwards = await owner.GetAtAsync($"{Analytics}/{name}?from=2026-02-01&to=2026-01-01");
            using var denied = await reader.GetAtAsync($"{Analytics}/{name}");
            Assert.True((await badGranularity.ReadJsonAsync()).HasError("granularity"), name);
            Assert.True((await zeroDays.ReadJsonAsync()).HasError("days"), name);
            Assert.True((await tooManyDays.ReadJsonAsync()).HasError("days"), name);
            Assert.True((await textDays.ReadJsonAsync()).HasError("days"), name);
            Assert.True((await badDate.ReadJsonAsync()).HasError("as_of"), name);
            Assert.True((await backwards.ReadJsonAsync()).HasError("to"), name);
            Assert.Equal(HttpStatusCode.UnprocessableEntity, backwards.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        }
    }

    private static Employee Person(string number, Guid? department, DateOnly hired, string status, string type, Guid? position, DateOnly? left = null) => new()
    {
        EmployeeNumber = number,
        FirstName = number,
        LastName = "Person",
        FullName = number + " Person",
        WorkEmail = number.ToLowerInvariant() + "@example.test",
        DepartmentId = department,
        HireDate = hired,
        EmploymentStatus = status,
        EmploymentType = type,
        PositionId = position,
        TerminationDate = left,
    };

    private static EmploymentContract Contract(Guid employee, string number, string type, DateOnly? end, bool active = true) => new()
    {
        EmployeeId = employee,
        ContractNumber = number,
        ContractType = type,
        StartDate = new DateOnly(2020, 1, 1),
        EndDate = end,
        IsActive = active,
    };

    private static LeaveRequest Leave(Guid employee, Guid type, string number, DateOnly start, DateOnly end, decimal days, string status) => new()
    {
        EmployeeId = employee,
        LeaveTypeId = type,
        RequestNumber = number,
        StartDate = start,
        EndDate = end,
        TotalDays = days,
        TotalHours = days * 8m,
        Status = status,
    };

    private Task<Staff> SeedAsync(Guid tenant, bool expiries = false) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            var engineering = new Department { Code = "ENG", Name = "Engineering" };
            var sales = new Department { Code = "SAL", Name = "Sales" };
            var posA = new Position { Code = "POS-A", Title = "Engineer", HeadcountBudget = 3, DepartmentId = engineering.Id };
            var posB = new Position { Code = "POS-B", Title = "Seller", HeadcountBudget = 1, DepartmentId = sales.Id };
            var posC = new Position { Code = "POS-C", Title = "Retired role", HeadcountBudget = 5, IsActive = false };
            var e1 = Person("EX-1", engineering.Id, new DateOnly(2020, 1, 1), EmploymentStatuses.Active, "full_time", posA.Id);
            var e2 = Person("EX-2", engineering.Id, new DateOnly(2021, 6, 15), EmploymentStatuses.Terminated, "full_time", posA.Id, new DateOnly(2026, 6, 30));
            var e3 = Person("EX-3", sales.Id, new DateOnly(2026, 2, 1), EmploymentStatuses.Probation, "part_time", posB.Id);
            e3.ProbationEndDate = today.AddDays(10);
            var e4 = Person("EX-4", null, new DateOnly(2025, 1, 1), EmploymentStatuses.Active, "full_time", null);
            var e5 = Person("EX-5", null, new DateOnly(2027, 1, 1), "candidate", "full_time", null);
            var e6 = Person("EX-6", sales.Id, new DateOnly(2022, 3, 1), EmploymentStatuses.Terminated, "full_time", null, new DateOnly(2026, 9, 1));
            var vacation = new LeaveType { Code = "VAC", Name = "Vacation", Category = "vacation" };
            var sick = new LeaveType { Code = "SICK", Name = "Sick", Category = "sick" };
            var people = new List<Employee> { e1, e2, e3, e4, e5, e6 };
            var records = new List<object>
            {
                engineering, sales, posA, posB, posC, vacation, sick,
                Contract(e1.Id, "CTR-PERM", "permanent", null),
                Contract(e1.Id, "CTR-OLD", "fixed_term", today.AddDays(20), active: false),
                Contract(e3.Id, "CTR-SOON", "fixed_term", today.AddDays(30)),
                Leave(e1.Id, sick.Id, "LR-1", new DateOnly(2026, 3, 2), new DateOnly(2026, 3, 4), 3m, LeaveRequestStatuses.Approved),
                Leave(e3.Id, vacation.Id, "LR-2", new DateOnly(2026, 3, 9), new DateOnly(2026, 3, 13), 5m, LeaveRequestStatuses.Approved),
                Leave(e1.Id, sick.Id, "LR-3", new DateOnly(2026, 3, 16), new DateOnly(2026, 3, 17), 2m, LeaveRequestStatuses.Pending),
                Leave(e2.Id, sick.Id, "LR-4", new DateOnly(2026, 2, 27), new DateOnly(2026, 3, 3), 3m, LeaveRequestStatuses.Approved),
                Leave(e1.Id, sick.Id, "LR-5", new DateOnly(2026, 1, 5), new DateOnly(2026, 1, 6), 2m, LeaveRequestStatuses.Approved),
            };
            if (expiries)
            {
                var e7 = Person("EX-7", null, new DateOnly(2026, 1, 1), EmploymentStatuses.Probation, "full_time", null);
                e7.ProbationEndDate = today.AddDays(200);
                var e8 = Person("EX-8", null, new DateOnly(2026, 1, 1), EmploymentStatuses.Active, "full_time", null);
                e8.ProbationEndDate = today.AddDays(5);
                e8.ConfirmationDate = today.AddDays(-1);
                var e9 = Person("EX-9", null, new DateOnly(2026, 1, 1), EmploymentStatuses.Terminated, "full_time", null, today.AddDays(-2));
                e9.ProbationEndDate = today.AddDays(3);
                people.AddRange([e7, e8, e9]);
                records.Add(Contract(e8.Id, "CTR-LATER", "fixed_term", today.AddDays(100)));
                records.Add(Contract(e4.Id, "CTR-PAST", "fixed_term", today.AddDays(-1)));
            }

            records.AddRange(people);

            records.Add(new ExitInterview { EmployeeId = e2.Id, ConductedOn = new DateOnly(2026, 6, 20), ReasonCode = ExitReasonCodes.ResignationPersonal });
            foreach (var record in records)
            {
                if (record is ITenantEntity scoped)
                {
                    scoped.AssignTenant(tenant);
                }

                db.Add(record);
            }

            await db.SaveChangesAsync();
            return new Staff(engineering.Id, sales.Id, e3.Id);
        });

    private sealed record Staff(Guid Engineering, Guid Sales, Guid Probationer);
}
