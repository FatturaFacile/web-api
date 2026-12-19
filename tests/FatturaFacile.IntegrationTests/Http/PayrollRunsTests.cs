// <copyright file="PayrollRunsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0300

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The payroll runs, their reports, the cost allocation, the labour book, the delivery and the payment batches over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class PayrollRunsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PayrollTestSupport.Root + "/payroll";

    /// <summary>A month is calculated, recalculated, approved, closed, delivered and reopened; every step is on the trail.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Run_IsCalculated_Approved_Closed_AndReopened()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunLifecycle");
        var other = await factory.SeedPurchasesWorldAsync("PayrollRunLifecycleOther");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi", hired: "2026-03-16");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        await factory.UpdateEmployeeAsync(ben, e => e.BaseAnnualSalary = 60_000m);
        _ = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri", hired: "2026-05-01");
        _ = await factory.SeedEmployeeAsync(world.Tenant, "Dino", "Gialli", terminated: "2026-02-10");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherOwner = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var bonus = await owner.PostAsJsonAsync($"{Root}/inputs", new { employee_id = anna, wage_type_code = "1100", year = 2026, month = 3, amount = 500, note = "Bonus" });

        using var calculated = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3, payment_date = "2026-03-25" });
        var run = (await calculated.ReadJsonAsync()).GetProperty("data");
        var id = run.GetProperty("id").GetString();
        using var again = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });
        var againRun = (await again.ReadJsonAsync()).GetProperty("data");
        using var notApproved = await owner.PostAsync($"{Root}/runs/{id}/finalize", content: null);
        using var notFinalDelivery = await owner.PostAsync($"{Root}/runs/{id}/deliver-payslips", content: null);

        Assert.Equal(HttpStatusCode.Created, bonus.StatusCode);
        Assert.Equal(HttpStatusCode.OK, calculated.StatusCode);
        Assert.Equal("Calculated", run.GetProperty("status").GetString());
        Assert.Equal("CHF", run.GetProperty("currency").GetString());
        Assert.Equal("2026-03-25", run.GetProperty("payment_date").GetString());
        Assert.Equal(2, run.GetProperty("employees_count").GetInt32());
        Assert.Equal("13000.00", run.GetProperty("total_gross").GetString());
        Assert.Equal(id, againRun.GetProperty("id").GetString());
        Assert.Equal("2026-03-25", againRun.GetProperty("payment_date").GetString());
        Assert.Equal(HttpStatusCode.Conflict, notApproved.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, notFinalDelivery.StatusCode);

        using var shown = await owner.GetAsync($"{Root}/runs/{id}");
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        var payslips = detail.GetProperty("payslips").EnumerateArray().ToArray();
        Assert.Equal(2, payslips.Length);
        Assert.Equal("Anna Verdi", payslips[0].GetProperty("employee_name").GetString());
        Assert.Equal("10500.00", payslips[0].GetProperty("gross_salary").GetString());
        Assert.Equal("2500.00", payslips[1].GetProperty("gross_salary").GetString());
        Assert.Equal(2, detail.GetProperty("events").GetArrayLength());
        Assert.Equal("calculated", detail.GetProperty("events")[0].GetProperty("action").GetString());

        var annaSlip = payslips[0].GetProperty("id").GetString();
        using var slip = await owner.GetAsync($"{Root}/payslips/{annaSlip}");
        var lines = (await slip.ReadJsonAsync()).GetProperty("data").GetProperty("lines").EnumerateArray().ToArray();
        var ahv = Line(lines, "9000");
        var salary = Line(lines, "1000");
        Assert.Equal("-556.50", ahv.GetProperty("amount").GetString());
        Assert.Equal("deduction", ahv.GetProperty("kind").GetString());
        Assert.Equal("10000.00", salary.GetProperty("amount").GetString());
        Assert.Equal("Bonus", Line(lines, "1100").GetProperty("description").GetString());

        using var approved = await owner.PostAsync($"{Root}/runs/{id}/approve", content: null);
        var approvedRun = (await approved.ReadJsonAsync()).GetProperty("data");
        using var approvedAgain = await owner.PostAsync($"{Root}/runs/{id}/approve", content: null);
        using var locked = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });
        using var closed = await owner.PostAsync($"{Root}/runs/{id}/finalize", content: null);
        var closedRun = (await closed.ReadJsonAsync()).GetProperty("data");
        using var closedAgain = await owner.PostAsync($"{Root}/runs/{id}/finalize", content: null);
        using var delivered = await owner.PostAsync($"{Root}/runs/{id}/deliver-payslips", content: null);
        var deliveries = (await delivered.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal("Approved", approvedRun.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approvedRun.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, approvedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
        Assert.Equal("Final", closedRun.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, closedRun.GetProperty("finalized_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, closedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.OK, delivered.StatusCode);
        Assert.Equal(2, deliveries.Length);
        Assert.All(deliveries, d => Assert.Equal("recorded", d.GetProperty("status").GetString()));

        using var shortReason = await owner.PostAsJsonAsync($"{Root}/runs/{id}/reopen", new { reason = "no" });
        using var noBody = await owner.PostAsync($"{Root}/runs/{id}/reopen", content: null);
        using var reopened = await owner.PostAsJsonAsync($"{Root}/runs/{id}/reopen", new { reason = "A correction of the bonus" });
        var reopenedRun = (await reopened.ReadJsonAsync()).GetProperty("data");
        using var reopenedAgain = await owner.PostAsJsonAsync($"{Root}/runs/{id}/reopen", new { reason = "Once more please" });
        using var afterReopen = await owner.GetAsync($"{Root}/runs/{id}");
        var actions = (await afterReopen.ReadJsonAsync()).GetProperty("data").GetProperty("events").EnumerateArray().Select(e => e.GetProperty("action").GetString()!).ToArray();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, shortReason.StatusCode);
        Assert.True((await shortReason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        Assert.Equal("Calculated", reopenedRun.GetProperty("status").GetString());
        Assert.Equal(1, reopenedRun.GetProperty("reopen_count").GetInt32());
        Assert.Equal("A correction of the bonus", reopenedRun.GetProperty("reopen_reason").GetString());
        Assert.Equal(JsonValueKind.Null, reopenedRun.GetProperty("finalized_at").ValueKind);
        Assert.Equal(HttpStatusCode.Conflict, reopenedAgain.StatusCode);
        Assert.Equal(["calculated", "calculated", "approved", "finalized", "payslips_delivered", "reopened"], actions);

        using var listed = await owner.GetAsync($"{Root}/runs?year=2026");
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var emptyYear = await owner.GetAsync($"{Root}/runs?year=2025");
        using var otherList = await otherOwner.GetAsync($"{Root}/runs");
        using var foreignShow = await otherOwner.GetAsync($"{Root}/runs/{id}");
        using var foreignApprove = await otherOwner.PostAsync($"{Root}/runs/{id}/approve", content: null);
        Assert.Single(rows);
        Assert.Equal(3, rows[0].GetProperty("month").GetInt32());
        Assert.Equal(0, (await emptyYear.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherList.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, foreignShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignApprove.StatusCode);
    }

    /// <summary>The routes of a run answer 404, 422, 403 and 401 as they should.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Runs_RejectBadRequests_AndStrangers()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunErrors");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var unknown = Guid.NewGuid();

        using var noEmployees = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });
        using var badMonth = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 13 });
        using var badYear = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 1999, month = 3 });
        using var badDate = await owner.PostAsJsonAsync($"{Root}/runs/calculate", new { payment_date = "tomorrow" });
        using var badList = await owner.GetAsync($"{Root}/runs?year=1999");
        using var unknownShow = await owner.GetAsync($"{Root}/runs/{unknown}");
        using var unknownApprove = await owner.PostAsync($"{Root}/runs/{unknown}/approve", content: null);
        using var unknownFinalize = await owner.PostAsync($"{Root}/runs/{unknown}/finalize", content: null);
        using var unknownReopen = await owner.PostAsJsonAsync($"{Root}/runs/{unknown}/reopen", new { reason = "Because of a mistake" });
        using var unknownDeliver = await owner.PostAsync($"{Root}/runs/{unknown}/deliver-payslips", content: null);
        using var unknownAllocation = await owner.GetAsync($"{Root}/runs/{unknown}/cost-allocation");
        using var unknownBook = await owner.GetAsync($"{Root}/runs/{unknown}/labour-book");
        using var unknownBatches = await owner.PostAsJsonAsync($"{Root}/runs/{unknown}/payment-batches", new { allocations = new[] { new { bank_account_id = unknown } } });
        using var forbiddenList = await member.GetAsync($"{Root}/runs");
        using var forbiddenCalculate = await member.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });
        using var forbiddenPreview = await member.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = unknown });
        using var unauthorized = await anonymous.GetAsync($"{Root}/runs");
        using var unauthorizedCalculate = await anonymous.PostAsJsonAsync($"{Root}/runs/calculate", new { year = 2026, month = 3 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEmployees.StatusCode);
        Assert.True((await noEmployees.ReadJsonAsync()).HasError("month"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownShow.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownApprove.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownFinalize.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownReopen.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDeliver.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownAllocation.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownBook.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownBatches.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenList.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenCalculate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPreview.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorizedCalculate.StatusCode);
    }

    /// <summary>A payslip is previewed for one employee and the month is simulated for one or everybody, without storing anything.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Payroll_IsPreviewed_AndSimulated()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunPreview");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi", hired: "2099-01-01");
        await factory.UpdateEmployeeAsync(anna, e => e.BaseAnnualSalary = 120_000m);
        await factory.SeedProfileAsync(world.Tenant, anna, p =>
        {
            p.IsWithholdingTaxSubject = true;
            p.WithholdingTaxRatePercent = 10m;
            p.WithholdingTaxCode = "A0N";
            p.WorkCanton = "TI";
        });
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var preview = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = anna, target_month = "2026-04-15" });
        var data = (await preview.ReadJsonAsync()).GetProperty("data");
        using var simulatedOne = await owner.PostAsJsonAsync($"{Root}/runs/simulate", new { employee_id = anna });
        var one = (await simulatedOne.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var simulatedAll = await owner.PostAsync($"{Root}/runs/simulate", content: null);
        var all = (await simulatedAll.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var stored = await owner.GetAsync($"{Root}/runs");

        Assert.Equal(HttpStatusCode.OK, preview.StatusCode);
        Assert.Equal(anna.ToString(), data.GetProperty("employee_id").GetString());
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(4, data.GetProperty("month").GetInt32());
        Assert.Equal("Anna Verdi", data.GetProperty("employee_name").GetString());
        Assert.Equal("30.00", data.GetProperty("paid_days").GetString());
        Assert.Equal("10000.00", data.GetProperty("gross_salary").GetString());
        Assert.Equal("10000.00", data.GetProperty("withholding_tax_basis").GetString());
        Assert.Equal("A0N", data.GetProperty("withholding_tax_code").GetString());
        Assert.Equal("TI", data.GetProperty("withholding_tax_canton").GetString());
        var lines = data.GetProperty("lines").EnumerateArray().ToArray();
        Assert.Equal("-1000.00", Line(lines, "9050").GetProperty("amount").GetString());
        Assert.Equal("-530.00", Line(lines, "9000").GetProperty("amount").GetString());
        Assert.Equal("employer", Line(lines, "9500").GetProperty("kind").GetString());
        Assert.Equal(HttpStatusCode.OK, simulatedOne.StatusCode);
        Assert.Single(one);
        Assert.Equal(anna.ToString(), one[0].GetProperty("employee_id").GetString());
        Assert.Equal(HttpStatusCode.OK, simulatedAll.StatusCode);
        Assert.Single(all);
        Assert.Equal(0, (await stored.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var notEmployed = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = ben, target_month = "2026-04-15" });
        using var missing = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { });
        using var noBody = await owner.PostAsync($"{Root}/runs/preview", content: null);
        using var badDate = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = anna, target_month = "April" });
        using var badYear = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = anna, target_month = "1999-04-15" });
        using var unknown = await owner.PostAsJsonAsync($"{Root}/runs/preview", new { employee_id = Guid.NewGuid() });
        using var unknownSimulation = await owner.PostAsJsonAsync($"{Root}/runs/simulate", new { employee_id = Guid.NewGuid() });
        using var badSimulation = await owner.PostAsJsonAsync($"{Root}/runs/simulate", new { employee_id = "x" });
        using var unauthorized = await anonymous.PostAsJsonAsync($"{Root}/runs/simulate", new { });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notEmployed.StatusCode);
        Assert.True((await notEmployed.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("employee_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownSimulation.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSimulation.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The labour cost and the year end report are built from the closed runs.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task Reports_SummarizeTheClosedRuns()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunReports");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        var engineering = await factory.SeedDepartmentAsync(world.Tenant, "Engineering");
        await factory.UpdateEmployeeAsync(anna, e => e.DepartmentId = engineering);
        await factory.UpdateEmployeeAsync(ben, e => e.DepartmentId = engineering);
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.WorkCanton = "TI");
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.WorkCanton = "ZH");
        _ = await factory.SeedRunAsync(world.Tenant, (2026, 3), "Final", (anna, 5000m, 600m, 4000m), (ben, 3000m, 300m, 2500m), (cleo, 1000m, 100m, 900m));
        _ = await factory.SeedRunAsync(world.Tenant, (2026, 4), "Final", (anna, 5000m, 600m, 4000m));
        _ = await factory.SeedRunAsync(world.Tenant, (2026, 5), "Calculated", (anna, 9000m, 900m, 8000m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var byDepartment = await owner.GetAsync($"{Root}/reports/labour-cost?year=2026");
        var department = (await byDepartment.ReadJsonAsync()).GetProperty("data");
        using var bySite = await owner.GetAsync($"{Root}/reports/labour-cost?year=2026&month=3&group_by=site");
        var site = (await bySite.ReadJsonAsync()).GetProperty("data");
        using var yearEnd = await owner.GetAsync($"{Root}/reports/year-end?year=2026&version=5.0");
        var summary = (await yearEnd.ReadJsonAsync()).GetProperty("data");
        using var csv = await owner.GetAsync($"{Root}/reports/year-end?year=2026&format=csv");
        var csvText = await csv.Content.ReadAsStringAsync();
        using var accepted = new HttpRequestMessage(HttpMethod.Get, $"{Root}/reports/year-end?year=2026");
        accepted.Headers.Accept.ParseAdd("text/csv");
        using var acceptedResponse = await owner.SendAsync(accepted);

        Assert.Equal(HttpStatusCode.OK, byDepartment.StatusCode);
        Assert.Equal("department", department.GetProperty("group_by").GetString());
        Assert.Equal(JsonValueKind.Null, department.GetProperty("month").ValueKind);
        Assert.Equal(3, department.GetProperty("total_employees").GetInt32());
        Assert.Equal("14000.00", department.GetProperty("total_gross_salary").GetString());
        Assert.Equal("1600.00", department.GetProperty("total_employer_contributions").GetString());
        Assert.Equal("15600.00", department.GetProperty("total_cost").GetString());
        var rows = department.GetProperty("rows").EnumerateArray().ToArray();
        Assert.Equal(2, rows.Length);
        Assert.Equal("Engineering", rows[0].GetProperty("label").GetString());
        Assert.Equal(2, rows[0].GetProperty("employees").GetInt32());
        Assert.Equal(3, rows[0].GetProperty("payslips").GetInt32());
        Assert.Equal("14500.00", rows[0].GetProperty("total_cost").GetString());
        Assert.Equal(string.Empty, rows[1].GetProperty("label").GetString());
        Assert.Equal("1100.00", rows[1].GetProperty("total_cost").GetString());
        Assert.Equal(HttpStatusCode.OK, bySite.StatusCode);
        Assert.Equal(3, site.GetProperty("month").GetInt32());
        Assert.Equal("site", site.GetProperty("group_by").GetString());
        Assert.Equal(3, site.GetProperty("rows").GetArrayLength());
        Assert.Equal("TI", site.GetProperty("rows")[0].GetProperty("key").GetString());

        Assert.Equal(HttpStatusCode.OK, yearEnd.StatusCode);
        Assert.Equal(2026, summary.GetProperty("year").GetInt32());
        var people = summary.GetProperty("employees").EnumerateArray().ToArray();
        Assert.Equal(3, people.Length);
        Assert.Equal("Anna Verdi", people[0].GetProperty("employee_name").GetString());
        Assert.Equal("10000.00", people[0].GetProperty("gross_salary").GetString());
        Assert.Equal(2, people[0].GetProperty("payslips").GetInt32());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType?.MediaType);
        Assert.Contains("employee;ahv_number", csvText, StringComparison.Ordinal);
        Assert.Contains("Anna Verdi", csvText, StringComparison.Ordinal);
        Assert.Equal("text/csv", acceptedResponse.Content.Headers.ContentType?.MediaType);

        using var noYear = await owner.GetAsync($"{Root}/reports/labour-cost");
        using var badMonth = await owner.GetAsync($"{Root}/reports/labour-cost?year=2026&month=13");
        using var badGroup = await owner.GetAsync($"{Root}/reports/labour-cost?year=2026&group_by=team");
        using var badYear = await owner.GetAsync($"{Root}/reports/labour-cost?year=1999");
        using var noYearEnd = await owner.GetAsync($"{Root}/reports/year-end");
        using var badVersion = await owner.GetAsync($"{Root}/reports/year-end?year=2026&version=7.0");
        using var badCsv = await owner.GetAsync($"{Root}/reports/year-end?year=1999&format=csv");
        using var forbidden = await member.GetAsync($"{Root}/reports/labour-cost?year=2026");
        using var forbiddenYearEnd = await member.GetAsync($"{Root}/reports/year-end?year=2026");
        using var unauthorized = await anonymous.GetAsync($"{Root}/reports/year-end?year=2026");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYear.StatusCode);
        Assert.True((await noYear.ReadJsonAsync()).HasError("year"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badMonth.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badGroup.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badYear.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noYearEnd.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badVersion.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badCsv.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenYearEnd.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthorized.StatusCode);
    }

    /// <summary>The cost of a run is allocated to the cost centers and the labour book is rendered as PDF.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task CostAllocation_AndLabourBook_AreBuilt()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunAllocation");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        var sales = await factory.SeedCostCenterAsync(world.Tenant, "CC1", "Sales");
        await factory.UpdateEmployeeAsync(anna, e => e.CostCenterId = sales);
        await factory.UpdateEmployeeAsync(ben, e => e.CostCenterId = sales);
        var run = await factory.SeedRunAsync(world.Tenant, (2026, 3), "Calculated", (anna, 5000m, 600m, 4000m), (ben, 3000m, 300m, 2500m), (cleo, 1000m, 100m, 900m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var allocation = await owner.GetAsync($"{Root}/runs/{run}/cost-allocation");
        var data = (await allocation.ReadJsonAsync()).GetProperty("data");
        var rows = data.GetProperty("rows").EnumerateArray().ToArray();
        using var book = await owner.GetAsync($"{Root}/runs/{run}/labour-book");
        var bytes = await book.Content.ReadAsByteArrayAsync();
        using var forbidden = await member.GetAsync($"{Root}/runs/{run}/cost-allocation");
        using var forbiddenBook = await member.GetAsync($"{Root}/runs/{run}/labour-book");

        Assert.Equal(HttpStatusCode.OK, allocation.StatusCode);
        Assert.Equal(run.ToString(), data.GetProperty("payroll_run_id").GetString());
        Assert.Equal("CHF", data.GetProperty("currency").GetString());
        Assert.Equal("10000.00", data.GetProperty("total_cost").GetString());
        Assert.Equal(2, rows.Length);
        Assert.Equal("CC1", rows[0].GetProperty("code").GetString());
        Assert.Equal("Sales", rows[0].GetProperty("name").GetString());
        Assert.Equal(2, rows[0].GetProperty("employees").GetInt32());
        Assert.Equal("8900.00", rows[0].GetProperty("total_cost").GetString());
        Assert.Equal(JsonValueKind.Null, rows[1].GetProperty("cost_center_id").ValueKind);
        Assert.Equal("1100.00", rows[1].GetProperty("total_cost").GetString());
        Assert.Equal(HttpStatusCode.OK, book.StatusCode);
        Assert.Equal("application/pdf", book.Content.Headers.ContentType?.MediaType);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenBook.StatusCode);
    }

    /// <summary>The salaries of a closed run are put into payment batches, one for every bank account.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task PaymentBatches_AreCreated_FromTheAllocations()
    {
        var world = await factory.SeedPurchasesWorldAsync("PayrollRunPayments");
        var anna = await factory.SeedEmployeeAsync(world.Tenant, "Anna", "Verdi");
        var ben = await factory.SeedEmployeeAsync(world.Tenant, "Ben", "Rossi");
        var cleo = await factory.SeedEmployeeAsync(world.Tenant, "Cleo", "Neri");
        var dino = await factory.SeedEmployeeAsync(world.Tenant, "Dino", "Gialli");
        var engineering = await factory.SeedDepartmentAsync(world.Tenant, "Engineering");
        await factory.UpdateEmployeeAsync(ben, e => e.DepartmentId = engineering);
        await factory.UpdateEmployeeAsync(cleo, e => e.Iban = "CH93 0076 2011 6238 5295 7");
        await factory.SeedProfileAsync(world.Tenant, anna, p => p.Iban = "CH5604835012345678009");
        await factory.SeedProfileAsync(world.Tenant, ben, p => p.Iban = "CH4431999123000889012");
        var first = await factory.AddBankAccountAsync(world.Tenant, ledgerAccountId: null);
        var second = await factory.AddBankAccountAsync(world.Tenant, ledgerAccountId: null, iban: "CH5604835012345678009", isDefault: false);
        var closed = await factory.SeedRunAsync(world.Tenant, (2026, 3), "Final", (anna, 5000m, 600m, 4000m), (ben, 3000m, 300m, 2500.05m), (cleo, 1000m, 100m, 900m), (dino, 500m, 50m, 450m));
        var draft = await factory.SeedRunAsync(world.Tenant, (2026, 4), "Approved", (anna, 5000m, 600m, 4000m));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new
        {
            allocations = new object[]
            {
                new { bank_account_id = first, department_id = engineering },
                new { bank_account_id = second },
            },
        });
        var batches = (await created.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(2, batches.Length);
        Assert.Equal(first.ToString(), batches[0].GetProperty("bank_account_id").GetString());
        Assert.Equal("2500.05", batches[0].GetProperty("total_amount").GetString());
        Assert.Equal(1, batches[0].GetProperty("item_count").GetInt32());
        Assert.Equal("draft", batches[0].GetProperty("status").GetString());
        Assert.StartsWith("PAYROLL-202603-", batches[0].GetProperty("batch_reference").GetString(), StringComparison.Ordinal);
        Assert.Equal(second.ToString(), batches[1].GetProperty("bank_account_id").GetString());
        Assert.Equal("4900.00", batches[1].GetProperty("total_amount").GetString());
        Assert.Equal(2, batches[1].GetProperty("item_count").GetInt32());

        using var byEmployee = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new[] { new { bank_account_id = first, employee_ids = new[] { anna } } } });
        var single = (await byEmployee.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        using var noIban = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new[] { new { bank_account_id = first, employee_ids = new[] { dino } } } });
        using var notFinal = await owner.PostAsJsonAsync($"{Root}/runs/{draft}/payment-batches", new { allocations = new[] { new { bank_account_id = first } } });
        using var unknownAccount = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new[] { new { bank_account_id = Guid.NewGuid() } } });
        using var unknownEmployee = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new[] { new { bank_account_id = first, employee_ids = new[] { Guid.NewGuid() } } } });
        using var noAllocations = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = Array.Empty<object>() });
        using var noBody = await owner.PostAsync($"{Root}/runs/{closed}/payment-batches", content: null);
        using var noAccount = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new object[] { new { department_id = engineering } } });
        using var badEmployees = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new object[] { new { bank_account_id = first, employee_ids = new[] { "x" } } } });
        using var tooMany = await owner.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = Enumerable.Range(0, 51).Select(_ => new { bank_account_id = first }).ToArray() });
        using var forbidden = await member.PostAsJsonAsync($"{Root}/runs/{closed}/payment-batches", new { allocations = new[] { new { bank_account_id = first } } });

        Assert.Equal(HttpStatusCode.Created, byEmployee.StatusCode);
        Assert.Single(single);
        Assert.Equal("4000.00", single[0].GetProperty("total_amount").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noIban.StatusCode);
        Assert.True((await noIban.ReadJsonAsync()).HasError("allocations"));
        Assert.Equal(HttpStatusCode.Conflict, notFinal.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownAccount.StatusCode);
        Assert.True((await unknownAccount.ReadJsonAsync()).HasError("allocations.0.bank_account_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownEmployee.StatusCode);
        Assert.True((await unknownEmployee.ReadJsonAsync()).HasError("allocations.0.employee_ids"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAllocations.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBody.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAccount.StatusCode);
        Assert.True((await noAccount.ReadJsonAsync()).HasError("allocations.0.bank_account_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEmployees.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static JsonElement Line(IEnumerable<JsonElement> lines, string code) =>
        lines.Single(l => string.Equals(l.GetProperty("wage_type_code").GetString(), code, StringComparison.Ordinal));
}
