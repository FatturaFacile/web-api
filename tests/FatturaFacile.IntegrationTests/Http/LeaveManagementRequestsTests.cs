// <copyright file="LeaveManagementRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The leave, sick and accident requests, their approval steps and decisions, and the department staffing thresholds of leave management over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class LeaveManagementRequestsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Base = "/api/v1/leave-management";
    private const string Requests = Base + "/requests";
    private const string Chains = Base + "/approval-chains";
    private const string Policies = Base + "/policies";
    private const string Ledgers = Base + "/ledgers";
    private const string Employees = "/api/v1/hr/employees";
    private const string Vacation = "AnnualVacation_Ferie_Ferien";
    private const string Rol = "IT_PermessiROL";
    private const string Unpaid = "UnpaidLeave";

    /// <summary>A request is submitted by the employee or a manager, with the days resolved, and listed, narrowed and shown to those who may see it; the rules are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_AreSubmitted_Listed_AndShown()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmRequests");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", memberId);
        var bo = await HireAsync(owner, "Bo", "Neri");

        var own = await member.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-03-10", end_date = "2027-03-12", notes = "Family" });
        Assert.Equal("pending_approval", own.GetProperty("status").GetString());
        Assert.StartsWith("LM-", own.GetProperty("request_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(3m, own.GetProperty("requested_days").AsDecimal());
        Assert.Equal(24m, own.GetProperty("requested_hours").AsDecimal());
        Assert.Equal("days", own.GetProperty("duration_unit").GetString());
        Assert.Equal("IT", own.GetProperty("country").GetString());
        Assert.Equal("Ada Rossi", own.GetProperty("employee_name").GetString());
        Assert.Equal("Family", own.GetProperty("notes").GetString());
        Assert.False(own.GetProperty("is_locked").GetBoolean());
        Assert.Equal("unpaid", own.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        Assert.False(own.GetProperty("staffing_check_result").GetProperty("breached").GetBoolean());
        Assert.Empty(own.GetProperty("approval_steps").EnumerateArray());

        using var forAnother = await member.PostAsJsonAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-03-10", end_date = "2027-03-10" });
        using var overlapping = await member.PostAsJsonAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-03-12", end_date = "2027-03-15" });
        using var unknown = await owner.PostAsJsonAsync(Requests, new { employee_id = Guid.NewGuid(), leave_type = Unpaid, start_date = "2027-03-10", end_date = "2027-03-10" });
        using var byReader = await reader.PostAsJsonAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-05-10", end_date = "2027-05-10" });
        Assert.Equal(HttpStatusCode.Forbidden, forAnother.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, overlapping.StatusCode);
        Assert.Equal("lm_overlapping_request", (await overlapping.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);

        using var empty = await owner.PostAsJsonAsync(Requests, new { });
        using var reversed = await owner.PostAsJsonAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-03-12", end_date = "2027-03-10" });
        using var broken = await owner.PostAsJsonAsync(Requests, new
        {
            employee_id = bo,
            leave_type = "Nope",
            country = "FR",
            start_date = "2027-03-10",
            end_date = "2027-03-10",
            duration_unit = "weeks",
            half_day_or_hourly_duration = new string('h', 41),
            requested_days = 0,
            requested_hours = 5000,
            legge_104_beneficiary_ref = new string('r', 81),
            notes = new string('n', 1001),
        });
        using var wrongTypes = await owner.PostAsJsonAsync(Requests, new { employee_id = "x", leave_type = Unpaid, start_date = "01/02/2027", end_date = 5, policy_id = "y", metadata = "z" });
        var missing = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "leave_type", "start_date", "end_date" })
        {
            Assert.True(missing.HasError(key), key);
        }

        Assert.True((await reversed.ReadJsonAsync()).HasError("end_date"));
        var invalid = await broken.ReadJsonAsync();
        foreach (var key in new[] { "leave_type", "country", "duration_unit", "half_day_or_hourly_duration", "requested_days", "requested_hours", "legge_104_beneficiary_ref", "notes" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        var wrong = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "start_date", "end_date", "policy_id", "metadata" })
        {
            Assert.True(wrong.HasError(key), key);
        }

        var hourly = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-04-05", end_date = "2027-04-05", half_day_or_hourly_duration = "hourly:2", metadata = new { source = "test" } });
        var morning = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-04-06", end_date = "2027-04-06", half_day_or_hourly_duration = "morning" });
        var hours = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-04-07", end_date = "2027-04-07", requested_hours = 12 });
        var days = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-04-08", end_date = "2027-04-09", requested_days = 2.5, duration_unit = "hours" });
        var weekend = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-03-13", end_date = "2027-03-14", country = "CH" });
        var wrongHourly = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-04-12", end_date = "2027-04-12", half_day_or_hourly_duration = "hourly:abc" });
        Assert.Equal((0.25m, 2m), (hourly.GetProperty("requested_days").AsDecimal(), hourly.GetProperty("requested_hours").AsDecimal()));
        Assert.Equal((0.5m, 4m), (morning.GetProperty("requested_days").AsDecimal(), morning.GetProperty("requested_hours").AsDecimal()));
        Assert.Equal((1.5m, 12m), (hours.GetProperty("requested_days").AsDecimal(), hours.GetProperty("requested_hours").AsDecimal()));
        Assert.Equal((2.5m, 20m), (days.GetProperty("requested_days").AsDecimal(), days.GetProperty("requested_hours").AsDecimal()));
        Assert.Equal("hours", days.GetProperty("duration_unit").GetString());
        Assert.Equal((2m, 16m), (weekend.GetProperty("requested_days").AsDecimal(), weekend.GetProperty("requested_hours").AsDecimal()));
        Assert.Equal("CH", weekend.GetProperty("country").GetString());
        Assert.Equal((0.03m, 0.25m), (wrongHourly.GetProperty("requested_days").AsDecimal(), wrongHourly.GetProperty("requested_hours").AsDecimal()));

        Assert.Single(await ListAsync(member, string.Empty));
        Assert.Equal(7, (await ListAsync(owner, string.Empty)).Length);
        Assert.Equal(6, (await ListAsync(owner, $"employee_id={bo}")).Length);
        Assert.Equal(7, (await ListAsync(owner, "status=pending_approval&country=it")).Length);
        Assert.Empty(await ListAsync(owner, $"leave_type={Vacation}"));
        Assert.Equal(5, (await ListAsync(owner, "from=2027-04-01&to=2027-04-30")).Length);
        Assert.Empty(await ListAsync(owner, "department_id=nope"));
        Assert.Empty(await ListAsync(owner, "employee_id=nope"));
        Assert.Single(await ListAsync(member, $"employee_id={bo}"));
        Assert.Empty(await ListAsync(reader, string.Empty));
        using var sorted = await owner.GetAtAsync($"{Requests}?sort_by=start_date");
        using var values = await owner.GetAtAsync($"{Requests}?grid_values=status");
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
        var newest = (await ListAsync(owner, string.Empty))[0];
        Assert.Equal("2027-04-12", newest.GetProperty("start_date").GetString());

        var id = own.Id();
        using var shownToOwner = await owner.GetAtAsync($"{Requests}/{id}");
        using var shownToEmployee = await member.GetAtAsync($"{Requests}/{id}");
        using var shownToOther = await member.GetAtAsync($"{Requests}/{hourly.Id()}");
        using var shownToReader = await reader.GetAtAsync($"{Requests}/{id}");
        using var shownMissing = await owner.GetAtAsync($"{Requests}/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.OK, shownToOwner.StatusCode);
        Assert.Equal("Family", (await shownToEmployee.ReadJsonAsync()).GetProperty("data").GetProperty("notes").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, shownToOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, shownToReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shownMissing.StatusCode);

        using var stepsToOwner = await owner.GetAtAsync($"{Requests}/{id}/approval-steps");
        using var stepsToEmployee = await member.GetAtAsync($"{Requests}/{id}/approval-steps");
        using var stepsToReader = await reader.GetAtAsync($"{Requests}/{id}/approval-steps");
        using var stepsMissing = await owner.GetAtAsync($"{Requests}/{Guid.NewGuid()}/approval-steps");
        Assert.Empty((await stepsToOwner.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, stepsToEmployee.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, stepsToReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stepsMissing.StatusCode);
    }

    /// <summary>The amount of a request is reserved on the ledger, becomes planned on approval and is released by a cancellation or a rejection; the balance and the decision rights are enforced.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_MoveTheBalance_AlongTheirLife()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmBalance");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.DeniedLedgerEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", memberId);
        var monday = NextMonday(14);
        var year = monday.Year;
        var vacation = await owner.CreateAsync(Policies, new { code = "IT-FER", name = "Ferie", country = "IT", leave_type = Vacation, unit_mode = "days", annual_entitlement = 24, accrual_frequency = "monthly" });
        var rol = await owner.CreateAsync(Policies, new { code = "IT-ROL", name = "ROL", country = "IT", leave_type = Rol, unit_mode = "hours", annual_entitlement = 32, accrual_frequency = "monthly" });
        var vacationLedger = new LmAccrualLedger { EmployeeId = Guid.Parse(ada), PolicyId = Guid.Parse(vacation.Id()), FiscalYear = year, Country = "IT", LeaveType = Vacation, UnitMode = "days", AccruedYtd = 6m };
        var rolLedger = new LmAccrualLedger { EmployeeId = Guid.Parse(ada), PolicyId = Guid.Parse(rol.Id()), FiscalYear = year, Country = "IT", LeaveType = Rol, UnitMode = "hours", AccruedYtd = 16m };
        await SeedAsync(world.Tenant, vacationLedger, rolLedger);

        var first = await member.CreateAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = Day(monday), end_date = Day(monday.AddDays(4)) });
        Assert.Equal(5m, first.GetProperty("requested_days").AsDecimal());
        Assert.Equal(vacationLedger.Id.ToString(), first.GetProperty("ledger_id").GetString());
        Assert.Equal(vacation.Id(), first.GetProperty("policy_id").GetString());
        var pending = await LedgerAsync(owner, ada, Vacation, year);
        Assert.Equal(5m, pending.GetProperty("pending_approval_amount").AsDecimal());
        Assert.Equal(1m, pending.GetProperty("projected_year_end_balance").AsDecimal());

        using var tooMuch = await member.PostAsJsonAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = Day(monday.AddDays(7)), end_date = Day(monday.AddDays(8)) });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        var refused = await tooMuch.ReadJsonAsync();
        Assert.True(refused.HasError("requested_days"));
        Assert.Equal("lm_insufficient_balance", refused.GetProperty("code").GetString());

        var firstId = first.Id();
        using var notByMember = await member.PostAtAsync($"{Requests}/{firstId}/approve");
        using var notByReader = await reader.PostAtAsync($"{Requests}/{firstId}/approve");
        using var rejectByMember = await member.PostAtAsync($"{Requests}/{firstId}/reject");
        using var cancelByStranger = await stranger.PostAtAsync($"{Requests}/{firstId}/cancel");
        using var approveMissing = await owner.PostAtAsync($"{Requests}/{Guid.NewGuid()}/approve");
        Assert.Equal(HttpStatusCode.Forbidden, notByMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, notByReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rejectByMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, cancelByStranger.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, approveMissing.StatusCode);

        using var approved = await owner.PostAtAsync($"{Requests}/{firstId}/approve");
        var approvedData = (await approved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("approved", approvedData.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, approvedData.GetProperty("approved_at").ValueKind);
        var planned = await LedgerAsync(owner, ada, Vacation, year);
        Assert.Equal(0m, planned.GetProperty("pending_approval_amount").AsDecimal());
        Assert.Equal(5m, planned.GetProperty("planned_approved_future").AsDecimal());
        using var approvedAgain = await owner.PostAtAsync($"{Requests}/{firstId}/approve");
        using var rejectApproved = await owner.PostAtAsync($"{Requests}/{firstId}/reject");
        Assert.Equal(HttpStatusCode.OK, approvedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, rejectApproved.StatusCode);
        Assert.Equal("lm_invalid_state_transition", (await rejectApproved.ReadJsonAsync()).GetProperty("code").GetString());

        using var cancelled = await member.PostAsJsonAsync($"{Requests}/{firstId}/cancel", new { });
        var cancelledData = (await cancelled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("cancelled", cancelledData.GetProperty("status").GetString());
        Assert.Equal("Cancelled", cancelledData.GetProperty("rejection_reason").GetString());
        var released = await LedgerAsync(owner, ada, Vacation, year);
        Assert.Equal(0m, released.GetProperty("planned_approved_future").AsDecimal());
        Assert.Equal(6m, released.GetProperty("projected_year_end_balance").AsDecimal());
        using var cancelledAgain = await member.PostAtAsync($"{Requests}/{firstId}/cancel");
        using var approveCancelled = await owner.PostAtAsync($"{Requests}/{firstId}/approve");
        Assert.Equal(HttpStatusCode.Conflict, cancelledAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, approveCancelled.StatusCode);

        var second = await member.CreateAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = Day(monday), end_date = Day(monday.AddDays(1)) });
        using var longReason = await owner.PostAsJsonAsync($"{Requests}/{second.Id()}/reject", new { reason = new string('r', 501) });
        using var rejected = await owner.PostAsJsonAsync($"{Requests}/{second.Id()}/reject", new { reason = "Out of office" });
        var rejectedData = (await rejected.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, longReason.StatusCode);
        Assert.Equal("rejected", rejectedData.GetProperty("status").GetString());
        Assert.Equal("Out of office", rejectedData.GetProperty("rejection_reason").GetString());
        Assert.Equal(0m, (await LedgerAsync(owner, ada, Vacation, year)).GetProperty("pending_approval_amount").AsDecimal());
        using var rejectedAgain = await owner.PostAtAsync($"{Requests}/{second.Id()}/reject");
        using var approveRejected = await owner.PostAtAsync($"{Requests}/{second.Id()}/approve");
        Assert.Equal("Out of office", (await rejectedAgain.ReadJsonAsync()).GetProperty("data").GetProperty("rejection_reason").GetString());
        Assert.Equal(HttpStatusCode.Conflict, approveRejected.StatusCode);

        var hourly = await member.CreateAsync(Requests, new { employee_id = ada, leave_type = Rol, start_date = Day(monday.AddDays(14)), end_date = Day(monday.AddDays(14)) });
        Assert.Equal("hours", hourly.GetProperty("duration_unit").GetString());
        Assert.Equal(8m, hourly.GetProperty("requested_hours").AsDecimal());
        Assert.Equal(8m, (await LedgerAsync(owner, ada, Rol, year)).GetProperty("pending_approval_amount").AsDecimal());
        using var hourlyApproved = await owner.PostAtAsync($"{Requests}/{hourly.Id()}/approve");
        Assert.Equal(HttpStatusCode.OK, hourlyApproved.StatusCode);
        Assert.Equal(8m, (await LedgerAsync(owner, ada, Rol, year)).GetProperty("planned_approved_future").AsDecimal());

        var unpaidPolicy = await owner.CreateAsync(Policies, new { code = "IT-UNPAID", name = "Unpaid", country = "IT", leave_type = Unpaid, unit_mode = "days", annual_entitlement = 0, accrual_frequency = "none", requires_approval = false });
        Assert.False(unpaidPolicy.GetProperty("requires_approval").GetBoolean());
        var auto = await member.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = Day(monday.AddDays(21)), end_date = Day(monday.AddDays(21)) });
        Assert.Equal("approved", auto.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, auto.GetProperty("approved_at").ValueKind);
    }

    /// <summary>A request follows the approval chain of its leave type: the approver of the open step or a substitute decides, nobody decides the own request, a rejection ends the chain.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Requests_FollowTheApprovalChain()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmChain");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi");
        var bo = await HireAsync(owner, "Bo", "Neri", memberId);
        _ = await owner.CreateAsync(Chains, new
        {
            name = "Unpaid",
            leave_type = Unpaid,
            steps = new object[] { new { approver_kind = "role", approver_role = "owner", label = "Owner" }, new { approver_kind = "user", approver_user_id = memberId, label = "Member" } },
        });

        var request = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-06-07", end_date = "2027-06-07" });
        var id = request.Id();
        var steps = request.GetProperty("approval_steps").EnumerateArray().ToArray();
        Assert.Equal(["role", "user"], steps.Select(x => x.GetProperty("approver_kind").GetString()));
        Assert.Equal([1, 2], steps.Select(x => x.GetProperty("step_order").GetInt32()));
        Assert.All(steps, step => Assert.Equal("pending", step.GetProperty("decision").GetString()));

        using var stepsToMember = await member.GetAtAsync($"{Requests}/{id}/approval-steps");
        using var stepsToReader = await reader.GetAtAsync($"{Requests}/{id}/approval-steps");
        Assert.Equal(2, (await stepsToMember.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, stepsToReader.StatusCode);
        Assert.Equal([id], await PendingOfAsync(owner));
        Assert.Empty(await PendingOfAsync(member));

        using var early = await member.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "approve" });
        using var none = await owner.PostAsJsonAsync($"{Requests}/{id}/decisions", new { });
        using var unknown = await owner.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "maybe", comment = new string('c', 1001) });
        using var noComment = await owner.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "reject" });
        using var missing = await owner.PostAsJsonAsync($"{Requests}/{Guid.NewGuid()}/decisions", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Forbidden, early.StatusCode);
        Assert.Equal("lm_not_current_approver", (await early.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await none.ReadJsonAsync()).HasError("decision"));
        var wrong = await unknown.ReadJsonAsync();
        Assert.True(wrong.HasError("decision"));
        Assert.True(wrong.HasError("comment"));
        Assert.True((await noComment.ReadJsonAsync()).HasError("comment"));
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        using var firstStep = await owner.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "approve", comment = "Fine" });
        var afterFirst = (await firstStep.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("in_approval", afterFirst.GetProperty("status").GetString());
        var decided = afterFirst.GetProperty("approval_steps")[0];
        Assert.Equal("approved", decided.GetProperty("decision").GetString());
        Assert.Equal("Fine", decided.GetProperty("comment").GetString());
        Assert.Equal(world.Owner.ToString(), decided.GetProperty("decided_by_user_id").GetString());
        using var again = await owner.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "approve" });
        using var viaApprove = await owner.PostAtAsync($"{Requests}/{id}/approve");
        Assert.Equal(HttpStatusCode.Forbidden, again.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, viaApprove.StatusCode);
        Assert.Empty(await PendingOfAsync(owner));
        Assert.Equal([id], await PendingOfAsync(member));
        using var cancelDuring = await owner.PostAtAsync($"{Requests}/{Guid.NewGuid()}/cancel");
        Assert.Equal(HttpStatusCode.NotFound, cancelDuring.StatusCode);

        using var lastStep = await member.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "approve" });
        Assert.Equal("approved", (await lastStep.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        using var tooLate = await member.PostAsJsonAsync($"{Requests}/{id}/decisions", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Conflict, tooLate.StatusCode);

        var second = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-06-08", end_date = "2027-06-08" });
        using var refused = await owner.PostAsJsonAsync($"{Requests}/{second.Id()}/decisions", new { decision = "reject", comment = "Not now" });
        var refusedData = (await refused.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("rejected", refusedData.GetProperty("status").GetString());
        Assert.Equal("Not now", refusedData.GetProperty("rejection_reason").GetString());
        Assert.Equal(["rejected", "skipped"], refusedData.GetProperty("approval_steps").EnumerateArray().Select(x => x.GetProperty("decision").GetString()));

        var third = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-06-09", end_date = "2027-06-09" });
        using var viaReject = await owner.PostAsJsonAsync($"{Requests}/{third.Id()}/reject", new { reason = "No" });
        Assert.Equal("rejected", (await viaReject.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        var fourth = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-06-10", end_date = "2027-06-10" });
        using var viaApproveFirst = await owner.PostAtAsync($"{Requests}/{fourth.Id()}/approve");
        Assert.Equal("in_approval", (await viaApproveFirst.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        var own = await member.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-06-14", end_date = "2027-06-14" });
        using var ownFirst = await owner.PostAsJsonAsync($"{Requests}/{own.Id()}/decisions", new { decision = "approve" });
        Assert.Equal("in_approval", (await ownFirst.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.DoesNotContain(own.Id(), await PendingOfAsync(member));
        using var ownDecision = await member.PostAsJsonAsync($"{Requests}/{own.Id()}/decisions", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Forbidden, ownDecision.StatusCode);
        Assert.Equal("lm_own_request_approval", (await ownDecision.ReadJsonAsync()).GetProperty("code").GetString());
        using var ownCancel = await member.PostAtAsync($"{Requests}/{own.Id()}/cancel");
        Assert.Equal("cancelled", (await ownCancel.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());

        var plain = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = "2027-06-21", end_date = "2027-06-21" });
        using var noSteps = await owner.PostAsJsonAsync($"{Requests}/{plain.Id()}/decisions", new { decision = "approve" });
        Assert.Equal(HttpStatusCode.Conflict, noSteps.StatusCode);
        Assert.Equal("lm_no_open_approval_step", (await noSteps.ReadJsonAsync()).GetProperty("code").GetString());
        using var single = await owner.PostAtAsync($"{Requests}/{plain.Id()}/approve");
        Assert.Equal("approved", (await single.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    /// <summary>A sick leave or accident is registered with the INPS protocol or the SUVA or INAIL claim, the statutory indemnity is computed and the references reach the payroll summary.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SickAndAccidentAbsences_AreRegistered_WithTheirIndemnity()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmSick");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var memberId = await UserIdAsync(world.MemberEmail);
        var ada = await HireAsync(owner, "Ada", "Rossi", memberId);
        var bo = await HireAsync(owner, "Bo", "Neri");
        var cy = await HireAsync(owner, "Cy", "Blu");
        const string sick = Base + "/requests/sick-inps";

        using var noProtocol = await owner.PostAsJsonAsync(sick, new { employee_id = bo, start_date = "2027-03-01", end_date = "2027-03-05" });
        using var badProtocol = await owner.PostAsJsonAsync(sick, new { employee_id = bo, start_date = "2027-03-01", end_date = "2027-03-05", inps_medical_certificate_protocol_number = "abc" });
        using var empty = await owner.PostAsJsonAsync(sick, new { });
        using var broken = await owner.PostAsJsonAsync(sick, new
        {
            employee_id = bo,
            leave_type = "Nope",
            country = "FR",
            start_date = "2027-03-05",
            end_date = "2027-03-01",
            suva_claim_number = new string('s', 61),
            inail_claim_number = new string('i', 61),
            ijm_ktg_waiting_days = 400,
            ipg_eo_allowance_code = new string('a', 41),
            notes = new string('n', 1001),
            requested_days = 400,
            requested_hours = 0,
            half_day_or_hourly_duration = new string('h', 41),
        });
        using var wrongTypes = await owner.PostAsJsonAsync(sick, new { employee_id = bo, start_date = "2027-03-01", end_date = "2027-03-05", is_accident_occupational = "maybe", certificate_issue_date = "soon", medical_certificate_doc_id = "x", auto_approve = 3 });
        Assert.True((await noProtocol.ReadJsonAsync()).HasError("inps_medical_certificate_protocol_number"));
        Assert.True((await badProtocol.ReadJsonAsync()).HasError("inps_medical_certificate_protocol_number"));
        var missing = await empty.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "start_date", "end_date" })
        {
            Assert.True(missing.HasError(key), key);
        }

        var invalid = await broken.ReadJsonAsync();
        foreach (var key in new[] { "leave_type", "country", "end_date", "suva_claim_number", "inail_claim_number", "ijm_ktg_waiting_days", "ipg_eo_allowance_code", "notes", "requested_days", "requested_hours", "half_day_or_hourly_duration" })
        {
            Assert.True(invalid.HasError(key), key);
        }

        var wrong = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "is_accident_occupational", "certificate_issue_date", "medical_certificate_doc_id", "auto_approve" })
        {
            Assert.True(wrong.HasError(key), key);
        }

        var italian = await owner.CreateAsync(sick, new { employee_id = bo, start_date = "2027-03-01", end_date = "2027-03-05", inps_medical_certificate_protocol_number = " abc123xyz ", certificate_issue_date = "2027-03-01", is_fault_absence = true, is_pregnancy_related = false, notes = "Flu" });
        Assert.Equal("approved", italian.GetProperty("status").GetString());
        Assert.StartsWith("MED-", italian.GetProperty("request_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("SickLeave_Malattia", italian.GetProperty("leave_type").GetString());
        Assert.Equal("ABC123XYZ", italian.GetProperty("inps_medical_certificate_protocol_number").GetString());
        Assert.Equal("2027-03-01", italian.GetProperty("certificate_issue_date").GetString());
        Assert.True(italian.GetProperty("is_fault_absence").GetBoolean());
        Assert.Equal("Flu", italian.GetProperty("notes").GetString());
        var brackets = italian.GetProperty("indemnity_breakdown");
        Assert.Equal("it_inps_sick", brackets.GetProperty("regime").GetString());
        Assert.Equal(5, brackets.GetProperty("total_calendar_days").GetInt32());
        Assert.Equal(3, brackets.GetProperty("employer_waiting_days").GetInt32());
        Assert.Equal(2, brackets.GetProperty("tier1_insurer_days").GetInt32());
        Assert.Equal(0, brackets.GetProperty("tier2_insurer_days").GetInt32());

        var swissSick = await owner.CreateAsync(sick, new { employee_id = ada, country = "CH", start_date = "2027-04-01", end_date = "2027-04-20", ijm_ktg_waiting_days = 10, auto_approve = false });
        Assert.Equal("pending_approval", swissSick.GetProperty("status").GetString());
        var wartefrist = swissSick.GetProperty("indemnity_breakdown");
        Assert.Equal("ch_ijm_ktg", wartefrist.GetProperty("regime").GetString());
        Assert.Equal((10, 10), (wartefrist.GetProperty("employer_waiting_days").GetInt32(), wartefrist.GetProperty("tier1_insurer_days").GetInt32()));
        Assert.Equal(10, swissSick.GetProperty("ijm_ktg_waiting_days").GetInt32());

        var swissAccident = await owner.CreateAsync(sick, new { employee_id = cy, country = "CH", leave_type = "Accident_Infortunio_SUVA_INAIL", start_date = "2027-03-02", end_date = "2027-03-11", suva_claim_number = "SUVA-77", is_accident_occupational = false });
        Assert.Equal("ch_lainf_suva", swissAccident.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        Assert.Contains("NBU", swissAccident.GetProperty("indemnity_breakdown").GetProperty("notes").GetString(), StringComparison.Ordinal);
        Assert.Equal("SUVA-77", swissAccident.GetProperty("suva_claim_number").GetString());
        Assert.False(swissAccident.GetProperty("is_accident_occupational").GetBoolean());

        var italianAccident = await owner.CreateAsync(sick, new { employee_id = ada, leave_type = "Accident_Infortunio_SUVA_INAIL", start_date = "2027-05-03", end_date = "2027-05-12", inail_claim_number = "INAIL-5", requested_days = 6, requested_hours = 40 });
        Assert.Equal("it_inail_accident", italianAccident.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        Assert.Equal((6m, 40m), (italianAccident.GetProperty("requested_days").AsDecimal(), italianAccident.GetProperty("requested_hours").AsDecimal()));

        var service = await owner.CreateAsync(sick, new { employee_id = bo, country = "CH", leave_type = "CH_MilitaryCivilService_EO_APG", start_date = "2027-06-01", end_date = "2027-06-10", ipg_eo_allowance_code = "EO-1", half_day_or_hourly_duration = "morning" });
        Assert.Equal("ch_ipg_eo", service.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        Assert.Equal("EO-1", service.GetProperty("ipg_eo_allowance_code").GetString());
        var maternity = await owner.CreateAsync(sick, new { employee_id = cy, leave_type = "MaternityPaternity_Congedo", start_date = "2027-07-01", end_date = "2027-07-10" });
        Assert.Equal("it_inps_maternity", maternity.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        var paidLeave = await owner.CreateAsync(sick, new { employee_id = cy, leave_type = "PaidSpecialLeave_MarriageBereavement", start_date = "2027-08-02", end_date = "2027-08-03" });
        Assert.Equal("standard_paid", paidLeave.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        var swissUnpaid = await owner.CreateAsync(sick, new { employee_id = cy, country = "CH", leave_type = Unpaid, start_date = "2027-09-01", end_date = "2027-09-02" });
        Assert.Equal("unpaid", swissUnpaid.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        var swissMaternity = await owner.CreateAsync(sick, new { employee_id = cy, country = "CH", leave_type = "MaternityPaternity_Congedo", start_date = "2027-10-01", end_date = "2027-10-02" });
        Assert.Equal("ch_ipg_eo", swissMaternity.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        var legge = await owner.CreateAsync(Requests, new { employee_id = cy, leave_type = "IT_Legge104_Permessi", start_date = "2027-11-02", end_date = "2027-11-02", legge_104_beneficiary_ref = "BEN-9" });
        Assert.Equal("it_legge_104", legge.GetProperty("indemnity_breakdown").GetProperty("regime").GetString());
        Assert.Equal("BEN-9", legge.GetProperty("legge_104_beneficiary_ref").GetString());
        Assert.Equal("hours", legge.GetProperty("duration_unit").GetString());

        using var overlap = await owner.PostAsJsonAsync(sick, new { employee_id = bo, start_date = "2027-03-05", end_date = "2027-03-06", inps_medical_certificate_protocol_number = "abc123xyz" });
        using var byMember = await member.PostAsJsonAsync(sick, new { employee_id = ada, leave_type = "SickLeave_Malattia", country = "CH", start_date = "2027-12-01", end_date = "2027-12-02" });
        using var forOther = await member.PostAsJsonAsync(sick, new { employee_id = bo, country = "CH", start_date = "2027-12-01", end_date = "2027-12-02" });
        using var byReader = await reader.PostAsJsonAsync(sick, new { employee_id = bo, country = "CH", start_date = "2027-12-01", end_date = "2027-12-02" });
        using var unknown = await owner.PostAsJsonAsync(sick, new { employee_id = Guid.NewGuid(), country = "CH", start_date = "2027-12-01", end_date = "2027-12-02" });
        Assert.Equal(HttpStatusCode.Conflict, overlap.StatusCode);
        Assert.Equal(HttpStatusCode.Created, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forOther.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);

        using var march = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=3");
        var rows = (await march.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToArray();
        var boRow = Assert.Single(rows, x => string.Equals(x.GetProperty("employee_name").GetString(), "Bo Neri", StringComparison.Ordinal));
        Assert.Equal(["ABC123XYZ"], boRow.GetProperty("inps_puc_protocols").EnumerateArray().Select(x => x.GetString()));
        Assert.Equal(40m, boRow.GetProperty("by_leave_type").GetProperty("SickLeave_Malattia").AsDecimal());
        var cyRow = Assert.Single(rows, x => string.Equals(x.GetProperty("employee_name").GetString(), "Cy Blu", StringComparison.Ordinal));
        Assert.Equal(["SUVA-77"], cyRow.GetProperty("suva_claims").EnumerateArray().Select(x => x.GetString()));
        Assert.Empty(cyRow.GetProperty("inail_claims").EnumerateArray());
        using var may = await owner.GetAtAsync($"{Base}/integrations/payroll-summary?year=2027&month=5");
        var adaRow = Assert.Single((await may.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(["INAIL-5"], adaRow.GetProperty("inail_claims").EnumerateArray().Select(x => x.GetString()));
    }

    /// <summary>The Legge 104 monthly limit, the department minimum staffing and its thresholds.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Staffing_AndTheLegge104Limit_AreEnforced()
    {
        var world = await factory.SeedPurchasesWorldAsync("LmStaffing");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var department = (await owner.CreateAsync("/api/v1/hr/departments", new { code = "OPS", name = "Operations" })).Id();
        var ada = await HireAsync(owner, "Ada", "Rossi", department: department);
        var bo = await HireAsync(owner, "Bo", "Neri", department: department);
        var cy = await HireAsync(owner, "Cy", "Blu");

        _ = await owner.CreateAsync(Requests, new { employee_id = cy, leave_type = "IT_Legge104_Permessi", start_date = "2027-06-01", end_date = "2027-06-02" });
        using var overLimit = await owner.PostAsJsonAsync(Requests, new { employee_id = cy, leave_type = "IT_Legge104_Permessi", start_date = "2027-06-08", end_date = "2027-06-09" });
        using var nextMonth = await owner.PostAsJsonAsync(Requests, new { employee_id = cy, leave_type = "IT_Legge104_Permessi", start_date = "2027-07-06", end_date = "2027-07-07" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overLimit.StatusCode);
        var limit = await overLimit.ReadJsonAsync();
        Assert.True(limit.HasError("requested_hours"));
        Assert.Equal("lm_legge_104_limit_exceeded", limit.GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Created, nextMonth.StatusCode);

        using var none = await owner.GetAtAsync($"{Base}/staffing-thresholds");
        Assert.Empty((await none.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var saved = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 2, min_present_percent = 0, enforce_hard_block = true, notes = "Reception", effective_from = "2027-01-01", effective_to = "2027-12-31" });
        var threshold = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Operations", threshold.GetProperty("department_name").GetString());
        Assert.Equal(2, threshold.GetProperty("min_present_count").GetInt32());
        Assert.True(threshold.GetProperty("enforce_hard_block").GetBoolean());
        Assert.True(threshold.GetProperty("is_active").GetBoolean());
        Assert.Equal("2027-12-31", threshold.GetProperty("effective_to").GetString());

        using var blocked = await owner.PostAsJsonAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = "2027-08-02", end_date = "2027-08-03" });
        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        var breach = await blocked.ReadJsonAsync();
        Assert.Equal("lm_staffing_threshold_breached", breach.GetProperty("code").GetString());
        var soft = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Unpaid, start_date = "2027-08-02", end_date = "2027-08-03" });
        var check = soft.GetProperty("staffing_check_result");
        Assert.True(check.GetProperty("breached").GetBoolean());
        Assert.Equal(2, check.GetProperty("effective_min_required").GetInt32());
        Assert.Equal(2, check.GetProperty("total_active_employees").GetInt32());
        Assert.Equal(["2027-08-02", "2027-08-03"], check.GetProperty("critical_days").EnumerateArray().Select(x => x.GetProperty("date").GetString()));
        Assert.Equal(1, check.GetProperty("critical_days")[0].GetProperty("present_count").GetInt32());
        var other = await owner.CreateAsync(Requests, new { employee_id = bo, leave_type = Unpaid, start_date = "2027-08-03", end_date = "2027-08-03" });
        Assert.Equal(0, other.GetProperty("staffing_check_result").GetProperty("critical_days")[0].GetProperty("present_count").GetInt32());

        using var relaxed = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 0, min_present_percent = 50.5 });
        var replaced = (await relaxed.ReadJsonAsync()).GetProperty("data");
        Assert.True(replaced.GetProperty("enforce_hard_block").GetBoolean());
        Assert.Equal(50.5m, replaced.GetProperty("min_present_percent").AsDecimal());
        Assert.Equal(JsonValueKind.Null, replaced.GetProperty("effective_to").ValueKind);
        using var inactive = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 5, min_present_percent = 0, is_active = false, enforce_hard_block = false });
        Assert.False((await inactive.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        var fine = await owner.CreateAsync(Requests, new { employee_id = ada, leave_type = Vacation, start_date = "2027-09-06", end_date = "2027-09-07" });
        Assert.False(fine.GetProperty("staffing_check_result").GetProperty("breached").GetBoolean());

        using var listed = await member.GetAtAsync($"{Base}/staffing-thresholds");
        using var sorted = await owner.GetAtAsync($"{Base}/staffing-thresholds?sort_by=department_id");
        using var values = await owner.GetAtAsync($"{Base}/staffing-thresholds?grid_values=is_active");
        Assert.Single((await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, sorted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);

        using var byMember = await member.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 1, min_present_percent = 1 });
        using var byReader = await reader.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 1, min_present_percent = 1 });
        using var unknownDepartment = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{Guid.NewGuid()}", new { min_present_count = 1, min_present_percent = 1 });
        using var invalid = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { });
        using var broken = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = 20000, min_present_percent = 101, effective_from = "2027-02-01", effective_to = "2027-01-01", notes = new string('n', 501) });
        using var wrongTypes = await owner.PutAsJsonAsync($"{Base}/staffing-thresholds/{department}", new { min_present_count = "many", min_present_percent = "half", enforce_hard_block = "perhaps", effective_from = "soon" });
        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownDepartment.StatusCode);
        var missing = await invalid.ReadJsonAsync();
        Assert.True(missing.HasError("min_present_count"));
        Assert.True(missing.HasError("min_present_percent"));
        var wrong = await broken.ReadJsonAsync();
        foreach (var key in new[] { "min_present_count", "min_present_percent", "effective_to", "notes" })
        {
            Assert.True(wrong.HasError(key), key);
        }

        var types = await wrongTypes.ReadJsonAsync();
        foreach (var key in new[] { "min_present_count", "min_present_percent", "enforce_hard_block", "effective_from" })
        {
            Assert.True(types.HasError(key), key);
        }
    }

    private static string Day(DateTime date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static DateTime NextMonday(int minimumDaysAhead)
    {
        var day = DateTime.UtcNow.Date.AddDays(minimumDaysAhead);
        while (day.DayOfWeek != DayOfWeek.Monday)
        {
            day = day.AddDays(1);
        }

        return day;
    }

    private static async Task<JsonElement[]> ListAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Requests}?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(x => x.Clone())];
    }

    private static async Task<string[]> PendingOfAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync($"{Base}/approvals/pending");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return [.. (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(x => x.GetProperty("leave_request_id").GetString()!).Order(StringComparer.Ordinal)];
    }

    private static async Task<JsonElement> LedgerAsync(HttpClient client, string employee, string leaveType, int year)
    {
        using var response = await client.GetAtAsync($"{Ledgers}?employee_id={employee}&fiscal_year={year.ToString(CultureInfo.InvariantCulture)}&leave_type={leaveType}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return Assert.Single((await response.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Clone();
    }

    private static async Task<string> HireAsync(HttpClient owner, string first, string last, Guid? userId = null, string? department = null)
    {
        var body = new Dictionary<string, object?>
        {
            ["first_name"] = first,
            ["last_name"] = last,
            ["work_email"] = $"{first}.{last}.{Guid.NewGuid():N}@example.test".ToLowerInvariant(),
            ["base_annual_salary"] = 30000,
        };
        if (userId is { } user)
        {
            body["user_id"] = user;
        }

        if (department is not null)
        {
            body["department_id"] = department;
        }

        return (await owner.CreateAsync(Employees, body)).Id();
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
