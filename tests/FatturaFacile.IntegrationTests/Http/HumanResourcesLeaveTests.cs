// <copyright file="HumanResourcesLeaveTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Leave configuration, balances, accrual and requests over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesLeaveTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Types = "/api/v1/hr/leave-types";
    private const string Policies = "/api/v1/hr/leave-accrual-policies";
    private const string Balances = "/api/v1/hr/leave-balances";
    private const string Requests = "/api/v1/hr/leave-requests";
    private const string Calendar = "/api/v1/hr/leave-calendar";
    private const string Employees = "/api/v1/hr/employees";

    /// <summary>Leave types and accrual policies are created, changed, listed and deleted.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Configuration_IsCreated_Changed_AndListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrLeaveConfig");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var vacation = await client.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "vacation", annual_entitlement_hours = 208 });
        var sick = await client.CreateAsync(Types, new { code = "SICK", name = "Sick", category = "sick", annual_entitlement_hours = 0, accrual_frequency = "none", requires_approval = false, is_paid = false });
        using var duplicate = await client.PostAsJsonAsync(Types, new { code = "VAC", name = "Again", category = "other", annual_entitlement_hours = 1 });
        using var invalid = await client.PostAsJsonAsync(Types, new { category = "holiday", annual_entitlement_hours = 1.234, accrual_frequency = "weekly" });
        using var denied = await reader.PostAsJsonAsync(Types, new { code = "X", name = "X", category = "other", annual_entitlement_hours = 1 });
        using var readOnly = await reader.GetAtAsync(Types);
        using var changed = await client.PutAsJsonAsync($"{Types}/{vacation.Id()}", new { name = "Paid vacation", max_carryover_hours = 40, is_active = true });
        using var clash = await client.PutAsJsonAsync($"{Types}/{sick.Id()}", new { code = "VAC" });
        using var badChange = await client.PutAsJsonAsync($"{Types}/{sick.Id()}", new { name = string.Empty });
        using var missing = await client.PutAsJsonAsync($"{Types}/{Guid.NewGuid()}", new { name = "x" });
        using var listed = await client.GetAtAsync($"{Types}?sort_by=name");
        using var values = await client.GetAtAsync($"{Types}?grid_values=category");

        var policy = await client.CreateAsync(Policies, new
        {
            leave_type_id = vacation.Id(),
            code = "VAC-FT",
            name = "Full time",
            employment_type = "full_time",
            annual_entitlement_hours = 208,
            valid_from = "2027-01-01",
            source_reference = "CCNL art. 10",
        });
        using var policyClash = await client.PostAsJsonAsync(Policies, new { leave_type_id = vacation.Id(), code = "VAC-FT", name = "Again", annual_entitlement_hours = 1, valid_from = "2027-01-01" });
        using var unknownType = await client.PostAsJsonAsync(Policies, new { leave_type_id = Guid.NewGuid(), code = "U", name = "U", annual_entitlement_hours = 1, valid_from = "2027-01-01" });
        using var invalidPolicy = await client.PostAsJsonAsync(Policies, new { employment_type = "x", accrual_frequency = "none", valid_to = "nonsense" });
        using var reversed = await client.PostAsJsonAsync(Policies, new { leave_type_id = vacation.Id(), code = "R", name = "R", annual_entitlement_hours = 1, valid_from = "2027-05-01", valid_to = "2027-04-01" });
        using var policyChanged = await client.PutAsJsonAsync($"{Policies}/{policy.Id()}", new { max_balance_hours = 300, valid_to = "2027-12-31", employment_type = (string?)null });
        using var storedReversed = await client.PutAsJsonAsync($"{Policies}/{policy.Id()}", new { valid_to = "2026-12-31" });
        using var policyMissing = await client.PutAsJsonAsync($"{Policies}/{Guid.NewGuid()}", new { name = "x" });
        using var policyList = await client.GetAtAsync(Policies);
        using var deleted = await client.DeleteAtAsync($"{Policies}/{policy.Id()}");
        using var deletedAgain = await client.DeleteAtAsync($"{Policies}/{policy.Id()}");
        using var afterDelete = await client.GetAtAsync(Policies);

        Assert.Equal(208m, vacation.GetProperty("annual_entitlement_hours").AsDecimal());
        Assert.False(sick.GetProperty("requires_approval").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "category", "accrual_frequency", "annual_entitlement_hours" })
        {
            Assert.True(errors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("Paid vacation", (await changed.ReadJsonAsync()).GetProperty("data").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.True((await badChange.ReadJsonAsync()).HasError("name"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(["Paid vacation", "Sick"], (await listed.ReadJsonAsync()).Strings("name"));
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        Assert.Equal("CCNL art. 10", policy.GetProperty("source_reference").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, policyClash.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        var policyErrors = await invalidPolicy.ReadJsonAsync();
        foreach (var key in new[] { "leave_type_id", "code", "name", "employment_type", "accrual_frequency", "annual_entitlement_hours", "valid_from", "valid_to" })
        {
            Assert.True(policyErrors.HasError(key), key);
        }

        Assert.True((await reversed.ReadJsonAsync()).HasError("valid_to"));
        var updated = (await policyChanged.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(300m, updated.GetProperty("max_balance_hours").AsDecimal());
        Assert.Equal(JsonValueKind.Null, updated.GetProperty("employment_type").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, storedReversed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, policyMissing.StatusCode);
        Assert.Equal(["VAC-FT"], (await policyList.ReadJsonAsync()).Strings("code"));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Empty((await afterDelete.ReadJsonAsync()).Strings("code"));
    }

    /// <summary>A request reserves hours, is decided or withdrawn, and the balance follows.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_ReserveUseAndReturnHours()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrLeaveRequests");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var employee = (await client.CreateAsync(Employees, new { first_name = "Ada", last_name = "Rossi", work_email = "ada@example.test", base_annual_salary = 52000, weekly_hours = 40 })).Id();
        var vacation = (await client.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "vacation", annual_entitlement_hours = 40 })).Id();
        var sick = (await client.CreateAsync(Types, new { code = "SICK", name = "Sick", category = "sick", annual_entitlement_hours = 0, accrual_frequency = "none", requires_approval = false })).Id();
        var retired = (await client.CreateAsync(Types, new { code = "OLD", name = "Old", category = "other", annual_entitlement_hours = 0, is_active = false })).Id();

        var first = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-06-01", end_date = "2099-06-02", total_hours = 16, reason = "Trip", medical_certificate_ref = "CERT-1" });
        using var overlap = await client.PostAsJsonAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-06-02", end_date = "2099-06-03", total_hours = 8 });
        using var tooMany = await client.PostAsJsonAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-07-01", end_date = "2099-07-09", total_hours = 30 });
        using var invalid = await client.PostAsJsonAsync(Requests, new { employee_id = Guid.NewGuid(), leave_type_id = "x", start_date = "2099-07-05", end_date = "2099-07-01", total_hours = 0.25, reason = new string('x', 1001) });
        using var empty = await client.PostAsJsonAsync(Requests, new { });
        using var inactive = await client.PostAsJsonAsync(Requests, new { employee_id = employee, leave_type_id = retired, start_date = "2099-08-01", end_date = "2099-08-01", total_hours = 8 });
        using var unknownType = await client.PostAsJsonAsync(Requests, new { employee_id = employee, leave_type_id = Guid.NewGuid(), start_date = "2099-08-01", end_date = "2099-08-01", total_hours = 8 });
        using var denied = await reader.PostAsJsonAsync(Requests, new { });
        using var afterFirst = await client.GetAtAsync($"{Balances}?employee_id={employee}");
        using var nobody = await client.GetAtAsync($"{Balances}?employee_id=nonsense");

        using var approved = await client.PostAtAsync($"{Requests}/{first.Id()}/approve");
        using var approvedAgain = await client.PostAtAsync($"{Requests}/{first.Id()}/approve");
        using var rejectApproved = await client.PostAsJsonAsync($"{Requests}/{first.Id()}/reject", new { reason = "no" });
        using var afterApprove = await client.GetAtAsync($"{Balances}?employee_id={employee}");

        var second = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-09-01", end_date = "2099-09-01", total_hours = 8 });
        using var rejected = await client.PostAsJsonAsync($"{Requests}/{second.Id()}/reject", new { reason = "Busy period" });
        using var rejectedAgain = await client.PostAtAsync($"{Requests}/{second.Id()}/reject");
        using var approveRejected = await client.PostAtAsync($"{Requests}/{second.Id()}/approve");
        using var cancelRejected = await client.PostAsJsonAsync($"{Requests}/{second.Id()}/cancel", new { reason = "Changed my mind" });
        var third = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-10-01", end_date = "2099-10-01", total_hours = 8 });
        using var defaultReject = await client.PostAtAsync($"{Requests}/{third.Id()}/reject");
        var fourth = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2099-11-01", end_date = "2099-11-01", total_hours = 8 });
        using var shortReason = await client.PostAsJsonAsync($"{Requests}/{fourth.Id()}/cancel", new { reason = "x" });
        using var noReason = await client.PostAsJsonAsync($"{Requests}/{fourth.Id()}/cancel", new { });
        using var cancelledPending = await client.PostAsJsonAsync($"{Requests}/{fourth.Id()}/cancel", new { reason = "Plans changed" });
        using var cancelledFuture = await client.PostAsJsonAsync($"{Requests}/{first.Id()}/cancel", new { reason = "Plans changed" });
        using var afterCancel = await client.GetAtAsync($"{Balances}?employee_id={employee}");

        var illness = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = sick, start_date = "2020-03-02", end_date = "2020-03-03", total_hours = 16 });
        using var cancelStarted = await client.PostAsJsonAsync($"{Requests}/{illness.Id()}/cancel", new { reason = "Mistaken entry" });
        using var missing = await client.PostAtAsync($"{Requests}/{Guid.NewGuid()}/approve");
        using var missingReject = await client.PostAtAsync($"{Requests}/{Guid.NewGuid()}/reject");
        using var missingCancel = await client.PostAsJsonAsync($"{Requests}/{Guid.NewGuid()}/cancel", new { reason = "none" });
        using var listed = await client.GetAtAsync($"{Requests}?sort_by=request_number");
        using var values = await client.GetAtAsync($"{Requests}?grid_values=status");

        Assert.Equal("pending_approval", first.GetProperty("status").GetString());
        Assert.Equal(2m, first.GetProperty("total_days").AsDecimal());
        Assert.Equal("Ada Rossi", first.GetProperty("employee_name").GetString());
        Assert.Equal("Vacation", first.GetProperty("leave_type_name").GetString());
        Assert.Equal("Trip", first.GetProperty("reason").GetString());
        Assert.False(first.TryGetProperty("medical_certificate_ref", out _));
        Assert.StartsWith("LVR-", first.GetProperty("request_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMany.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "leave_type_id", "end_date", "total_hours", "reason" })
        {
            Assert.True(errors.HasError(key), key);
        }

        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "leave_type_id", "start_date", "end_date", "total_hours" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, inactive.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownType.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var reserved = (await afterFirst.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal("Ada Rossi", reserved.GetProperty("employee_name").GetString());
        Assert.Equal(16m, reserved.GetProperty("pending_hours").AsDecimal());
        Assert.Equal(24m, reserved.GetProperty("available_hours").AsDecimal());
        Assert.Empty((await nobody.ReadJsonAsync()).GetProperty("data").EnumerateArray());

        var decided = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", decided.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, decided.GetProperty("approved_at").ValueKind);
        Assert.Equal(HttpStatusCode.OK, approvedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rejectApproved.StatusCode);
        var used = (await afterApprove.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(0m, used.GetProperty("pending_hours").AsDecimal());
        Assert.Equal(16m, used.GetProperty("used_hours").AsDecimal());
        Assert.Equal(24m, used.GetProperty("available_hours").AsDecimal());

        Assert.Equal("rejected", (await rejected.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, rejectedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, approveRejected.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, cancelRejected.StatusCode);
        Assert.Equal("rejected", (await defaultReject.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.True((await shortReason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await noReason.ReadJsonAsync()).HasError("reason"));
        Assert.Equal("cancelled", (await cancelledPending.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("cancelled", (await cancelledFuture.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var returned = (await afterCancel.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(0m, returned.GetProperty("used_hours").AsDecimal());
        Assert.Equal(0m, returned.GetProperty("pending_hours").AsDecimal());
        Assert.Equal(40m, returned.GetProperty("available_hours").AsDecimal());

        Assert.Equal("approved", illness.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, cancelStarted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingReject.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingCancel.StatusCode);
        Assert.Equal(5, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    /// <summary>The accrual run adds hours once per month, follows the policy and the calendar shows absences.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Accrual_RunsOncePerMonth_AndTheCalendarListsAbsences()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrLeaveAccrual");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var department = (await client.CreateAsync("/api/v1/hr/departments", new { code = "OPS", name = "Operations" })).Id();
        var employee = (await client.CreateAsync(Employees, new { first_name = "Bo", last_name = "Neri", work_email = "bo@example.test", base_annual_salary = 30000, department_id = department })).Id();
        var other = (await client.CreateAsync(Employees, new { first_name = "Cy", last_name = "Blu", work_email = "cy@example.test", base_annual_salary = 30000 })).Id();
        var bank = (await client.CreateAsync(Types, new { code = "BANK", name = "Hours bank", category = "other", annual_entitlement_hours = 0, accrual_frequency = "none" })).Id();
        var vacation = (await client.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "vacation", annual_entitlement_hours = 120 })).Id();
        _ = await client.CreateAsync(Policies, new { leave_type_id = bank, code = "BANK-P", name = "Bank", annual_entitlement_hours = 240, max_balance_hours = 25, valid_from = "2098-01-01" });

        _ = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = bank, start_date = "2098-02-02", end_date = "2098-02-02", total_hours = 1 });
        var absence = await client.CreateAsync(Requests, new { employee_id = employee, leave_type_id = vacation, start_date = "2098-03-10", end_date = "2098-03-12", total_hours = 24 });
        _ = await client.CreateAsync(Requests, new { employee_id = other, leave_type_id = vacation, start_date = "2098-03-11", end_date = "2098-03-11", total_hours = 8 });

        using var march = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = 2098, month = 3 });
        using var marchAgain = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = 2098, month = 3 });
        using var april = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = 2098, month = 4 });
        using var badYear = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = 1999 });
        using var badType = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = "soon" });
        using var current = await client.PostAtAsync($"{Balances}/accrue");
        using var wrongMonth = await client.PostAsJsonAsync($"{Balances}/accrue", new { fiscal_year = 2098, month = 99 });
        using var balances = await client.GetAtAsync($"{Balances}?employee_id={employee}&sort_by=leave_type_id");
        using var values = await client.GetAtAsync($"{Balances}?grid_values=fiscal_year");

        using var all = await client.GetAtAsync($"{Calendar}?from=2098-03-01&to=2098-03-31");
        using var narrowed = await client.GetAtAsync($"{Calendar}?from=2098-03-01&to=2098-03-31&department_id={department}");
        using var outside = await client.GetAtAsync($"{Calendar}?from=2098-05-01&to=2098-05-31");
        using var missing = await client.GetAtAsync(Calendar);
        using var tooLong = await client.GetAtAsync($"{Calendar}?from=2098-01-01&to=2100-01-01");
        using var unknownDepartment = await client.GetAtAsync($"{Calendar}?from=2098-03-01&to=2098-03-31&department_id={Guid.NewGuid()}");

        Assert.Equal(3, (await march.ReadJsonAsync()).GetProperty("data").GetProperty("balances_accrued").GetInt32());
        Assert.Equal(0, (await marchAgain.ReadJsonAsync()).GetProperty("data").GetProperty("balances_accrued").GetInt32());
        Assert.Equal(3, (await april.ReadJsonAsync()).GetProperty("data").GetProperty("balances_accrued").GetInt32());
        Assert.True((await badYear.ReadJsonAsync()).HasError("fiscal_year"));
        Assert.True((await badType.ReadJsonAsync()).HasError("fiscal_year"));
        Assert.Equal(HttpStatusCode.OK, current.StatusCode);
        Assert.Equal(HttpStatusCode.OK, wrongMonth.StatusCode);

        var rows = (await balances.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToDictionary(x => x.GetProperty("leave_type_id").GetString()!);
        var banked = rows[bank];
        Assert.Equal(26m, banked.GetProperty("accrued_hours").AsDecimal());
        Assert.Equal(25m, banked.GetProperty("available_hours").AsDecimal());
        Assert.Equal(120m, rows[vacation].GetProperty("accrued_hours").AsDecimal());
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        var entries = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, entries.GetArrayLength());
        Assert.Equal("Bo Neri", entries[0].GetProperty("employee_name").GetString());
        Assert.Equal("VAC", entries[0].GetProperty("leave_type_code").GetString());
        Assert.Equal(absence.Id(), entries[0].GetProperty("id").GetString());
        Assert.False(entries[0].TryGetProperty("reason", out _));
        Assert.Equal(["Bo Neri"], (await narrowed.ReadJsonAsync()).Strings("employee_name"));
        Assert.Empty((await outside.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var errors = await missing.ReadJsonAsync();
        Assert.True(errors.HasError("from"));
        Assert.True(errors.HasError("to"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("to"));
        Assert.True((await unknownDepartment.ReadJsonAsync()).HasError("department_id"));
    }
}
