// <copyright file="HumanResourcesShiftsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Shift planning over HTTP: shift types, sequences, exceptions, needs, generation, board, publication, shifts and the absence plan.</summary>
/// <param name="factory">The API factory.</param>
public sealed class HumanResourcesShiftsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Hr = "/api/v1/hr";
    private const string Types = Hr + "/shift-types";
    private const string Sequences = Hr + "/shift-sequences";
    private const string Shifts = Hr + "/shifts";

    /// <summary>Shift types are created and validated, changed, listed with the shared ones, and a shared type is read-only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ShiftTypes_AreCreated_Changed_AndSharedOnesAreReadOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrShiftTypes");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var early = await owner.CreateAsync(Types, new { code = "EARLY", name = "Early", category = "working", start_time = "06:00", end_time = "14:00", break_minutes = 30, color = "#ffcc00" });
        var night = await owner.CreateAsync(Types, new { code = "NIGHT", name = "Night", category = "working", start_time = "22:00", end_time = "06:00", break_minutes = 30 });
        var vacation = await owner.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "absence", is_paid_absence = true });
        var onCall = await owner.CreateAsync(Types, new { code = "ONCALL", name = "On call", category = "on_call", start_time = "18:00", end_time = "22:00", is_active = false });
        Assert.Equal("06:00", early.GetProperty("start_time").GetString());
        Assert.Equal("14:00", early.GetProperty("end_time").GetString());
        Assert.Equal(30, early.GetProperty("break_minutes").GetInt32());
        Assert.False(early.GetProperty("is_shared").GetBoolean());
        Assert.True(early.GetProperty("is_active").GetBoolean());
        Assert.Equal("#ffcc00", early.GetProperty("color").GetString());
        Assert.Equal("22:00", night.GetProperty("start_time").GetString());
        Assert.Equal(JsonValueKind.Null, vacation.GetProperty("start_time").ValueKind);
        Assert.True(vacation.GetProperty("is_paid_absence").GetBoolean());
        Assert.False(onCall.GetProperty("is_active").GetBoolean());

        using var duplicate = await owner.PostAsJsonAsync(Types, new { code = "EARLY", name = "Again", category = "working", start_time = "07:00", end_time = "15:00" });
        using var empty = await owner.PostAsJsonAsync(Types, new { });
        using var noTimes = await owner.PostAsJsonAsync(Types, new { code = "X1", name = "No times", category = "working" });
        using var badTimes = await owner.PostAsJsonAsync(Types, new { code = "X2", name = "Bad times", category = "on_call", start_time = "6:00", end_time = "25:00" });
        using var badCategory = await owner.PostAsJsonAsync(Types, new { code = "X3", name = "Bad", category = "weird" });
        using var tooLong = await owner.PostAsJsonAsync(Types, new { code = new string('c', 21), name = new string('n', 121), category = "absence", break_minutes = 481, color = "#12345678901", is_paid_absence = (bool?)null, is_active = (bool?)null });
        using var wrongType = await owner.PostAsJsonAsync(Types, new { code = "X4", name = "Wrong", category = "absence", break_minutes = "many", is_paid_absence = "perhaps", color = 12 });
        using var denied = await reader.PostAsJsonAsync(Types, new { code = "X5", name = "Denied", category = "absence" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("code"));
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "category" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        var noTimesErrors = await noTimes.ReadJsonAsync();
        Assert.True(noTimesErrors.HasError("start_time"));
        Assert.True(noTimesErrors.HasError("end_time"));
        var badTimeErrors = await badTimes.ReadJsonAsync();
        Assert.True(badTimeErrors.HasError("start_time"));
        Assert.True(badTimeErrors.HasError("end_time"));
        Assert.True((await badCategory.ReadJsonAsync()).HasError("category"));
        var longErrors = await tooLong.ReadJsonAsync();
        foreach (var key in new[] { "code", "name", "break_minutes", "color", "is_paid_absence", "is_active" })
        {
            Assert.True(longErrors.HasError(key), key);
        }

        var wrongErrors = await wrongType.ReadJsonAsync();
        foreach (var key in new[] { "break_minutes", "is_paid_absence", "color" })
        {
            Assert.True(wrongErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);

        using var changed = await owner.PutAsJsonAsync($"{Types}/{early.Id()}", new { code = "EARLY", name = "Early shift", category = "working", start_time = "05:30", end_time = "13:30", break_minutes = 45 });
        using var clash = await owner.PutAsJsonAsync($"{Types}/{early.Id()}", new { code = "NIGHT", name = "Early shift", category = "working", start_time = "05:30", end_time = "13:30" });
        using var unknown = await owner.PutAsJsonAsync($"{Types}/{Guid.NewGuid()}", new { code = "ZZ", name = "Nobody", category = "absence" });
        using var invalid = await owner.PutAsJsonAsync($"{Types}/{early.Id()}", new { name = "No code" });
        using var deniedChange = await reader.PutAsJsonAsync($"{Types}/{early.Id()}", new { code = "EARLY", name = "Denied", category = "absence" });
        var saved = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("Early shift", saved.GetProperty("name").GetString());
        Assert.Equal("05:30", saved.GetProperty("start_time").GetString());
        Assert.Equal(45, saved.GetProperty("break_minutes").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.True((await clash.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.True((await invalid.ReadJsonAsync()).HasError("code"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedChange.StatusCode);

        var shared = await SeedSharedTypeAsync();
        using var sharedChange = await owner.PutAsJsonAsync($"{Types}/{shared}", new { code = "SHARED", name = "Changed", category = "absence" });
        using var listed = await owner.GetAtAsync(Types);
        using var deniedList = await reader.GetAtAsync(Types);
        Assert.Equal(HttpStatusCode.Forbidden, sharedChange.StatusCode);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["EARLY", "NIGHT", "ONCALL", "SHARED", "VAC"], [.. rows.Select(x => x.GetProperty("code").GetString()!)]);
        Assert.True(rows[3].GetProperty("is_shared").GetBoolean());
        Assert.False(rows[0].GetProperty("is_shared").GetBoolean());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);
    }

    /// <summary>Sequences, assignments, exceptions and staffing needs are created and validated.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Sequences_Assignments_Exceptions_AndNeeds_AreValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrShiftSequences");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var early = await owner.CreateAsync(Types, new { code = "EARLY", name = "Early", category = "working", start_time = "06:00", end_time = "14:00" });
        var late = await owner.CreateAsync(Types, new { code = "LATE", name = "Late", category = "working", start_time = "17:00", end_time = "01:00" });
        var staff = await SeedStaffAsync(world.Tenant, userId: null);

        var sequence = await owner.CreateAsync(Sequences, new { name = "Rotation", pattern = "rotation", steps = new string?[] { early.Id(), late.Id(), null }, skip_holidays = true });
        Assert.Equal("rotation", sequence.GetProperty("pattern").GetString());
        Assert.Equal(3, sequence.GetProperty("steps").GetArrayLength());
        Assert.Equal(JsonValueKind.Null, sequence.GetProperty("steps")[2].ValueKind);
        Assert.True(sequence.GetProperty("skip_holidays").GetBoolean());
        Assert.True(sequence.GetProperty("is_active").GetBoolean());
        Assert.Equal(0, sequence.GetProperty("assignments").GetArrayLength());

        using var duplicate = await owner.PostAsJsonAsync(Sequences, new { name = "Rotation", pattern = "manual", steps = Array.Empty<string>() });
        using var empty = await owner.PostAsJsonAsync(Sequences, new { });
        using var nullSteps = await owner.PostAsJsonAsync(Sequences, new { name = "Null steps", pattern = "manual", steps = (string[]?)null });
        using var notAnArray = await owner.PostAsJsonAsync(Sequences, new { name = "Text steps", pattern = "manual", steps = "early" });
        using var unknownStep = await owner.PostAsJsonAsync(Sequences, new { name = "Unknown", pattern = "weekly_without_sunday", steps = new string?[] { early.Id(), Guid.NewGuid().ToString() } });
        using var badStep = await owner.PostAsJsonAsync(Sequences, new { name = "Bad step", pattern = "manual", steps = new object[] { 12 } });
        using var tooMany = await owner.PostAsJsonAsync(Sequences, new { name = "Too many", pattern = "manual", steps = new string?[367] });
        using var badPattern = await owner.PostAsJsonAsync(Sequences, new { name = new string('n', 121), pattern = "sometimes", steps = Array.Empty<string>(), skip_holidays = (bool?)null, is_active = (bool?)null });
        using var deniedSequence = await reader.PostAsJsonAsync(Sequences, new { name = "Denied", pattern = "manual", steps = Array.Empty<string>() });
        Assert.True((await duplicate.ReadJsonAsync()).HasError("name"));
        var emptyErrors = await empty.ReadJsonAsync();
        foreach (var key in new[] { "name", "pattern", "steps" })
        {
            Assert.True(emptyErrors.HasError(key), key);
        }

        Assert.True((await nullSteps.ReadJsonAsync()).HasError("steps"));
        Assert.True((await notAnArray.ReadJsonAsync()).HasError("steps"));
        Assert.True((await unknownStep.ReadJsonAsync()).HasError("steps.1"));
        Assert.True((await badStep.ReadJsonAsync()).HasError("steps.0"));
        Assert.True((await tooMany.ReadJsonAsync()).HasError("steps"));
        var badPatternErrors = await badPattern.ReadJsonAsync();
        foreach (var key in new[] { "name", "pattern", "skip_holidays", "is_active" })
        {
            Assert.True(badPatternErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedSequence.StatusCode);

        var assignment = await owner.CreateAsync($"{Sequences}/assignments", new { employee_id = staff.First, shift_sequence_id = sequence.Id(), start_date = "2027-03-01", end_date = "2027-03-31", offset_days = 2 });
        Assert.Equal(2, assignment.GetProperty("offset_days").GetInt32());
        Assert.Equal("2027-03-31", assignment.GetProperty("end_date").GetString());
        var open = await owner.CreateAsync($"{Sequences}/assignments", new { employee_id = staff.Second, shift_sequence_id = sequence.Id(), start_date = "2027-03-01" });
        Assert.Equal(0, open.GetProperty("offset_days").GetInt32());
        Assert.Equal(JsonValueKind.Null, open.GetProperty("end_date").ValueKind);

        using var emptyAssignment = await owner.PostAsJsonAsync($"{Sequences}/assignments", new { });
        using var reversedAssignment = await owner.PostAsJsonAsync($"{Sequences}/assignments", new { employee_id = staff.First, shift_sequence_id = sequence.Id(), start_date = "2027-03-10", end_date = "2027-03-01", offset_days = 366 });
        using var unknownAssignment = await owner.PostAsJsonAsync($"{Sequences}/assignments", new { employee_id = Guid.NewGuid(), shift_sequence_id = Guid.NewGuid(), start_date = "2027-03-01", offset_days = -1 });
        using var deniedAssignment = await reader.PostAsJsonAsync($"{Sequences}/assignments", new { employee_id = staff.First, shift_sequence_id = sequence.Id(), start_date = "2027-03-01" });
        var emptyAssignmentErrors = await emptyAssignment.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "shift_sequence_id", "start_date" })
        {
            Assert.True(emptyAssignmentErrors.HasError(key), key);
        }

        var reversedErrors = await reversedAssignment.ReadJsonAsync();
        Assert.True(reversedErrors.HasError("end_date"));
        Assert.True(reversedErrors.HasError("offset_days"));
        var unknownErrors = await unknownAssignment.ReadJsonAsync();
        Assert.True(unknownErrors.HasError("employee_id"));
        Assert.True(unknownErrors.HasError("shift_sequence_id"));
        Assert.True(unknownErrors.HasError("offset_days"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedAssignment.StatusCode);

        using var listed = await owner.GetAtAsync(Sequences);
        using var deniedList = await reader.GetAtAsync(Sequences);
        var rows = (await listed.ReadJsonAsync()).GetProperty("data");
        var row = Assert.Single(rows.EnumerateArray());
        Assert.Equal(2, row.GetProperty("assignments").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, deniedList.StatusCode);

        var swap = await owner.CreateAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-04", employee_id = staff.First, shift_type_id = late.Id(), reason = "Swap" });
        var closed = await owner.CreateAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-05", department_id = staff.Department });
        Assert.Equal("Swap", swap.GetProperty("reason").GetString());
        Assert.Equal(late.Id(), swap.GetProperty("shift_type_id").GetString());
        Assert.Equal(JsonValueKind.Null, closed.GetProperty("shift_type_id").ValueKind);
        using var emptyException = await owner.PostAsJsonAsync(Hr + "/shift-exceptions", new { });
        using var badException = await owner.PostAsJsonAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-04", employee_id = Guid.NewGuid(), department_id = Guid.NewGuid(), shift_type_id = Guid.NewGuid(), reason = new string('r', 256) });
        using var deniedException = await reader.PostAsJsonAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-04" });
        Assert.True((await emptyException.ReadJsonAsync()).HasError("exception_date"));
        var badExceptionErrors = await badException.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "department_id", "shift_type_id", "reason" })
        {
            Assert.True(badExceptionErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedException.StatusCode);

        var need = await owner.CreateAsync(Hr + "/staffing-needs", new { department_id = staff.Department, shift_type_id = early.Id(), day_kind = "weekday", required_count = 2, valid_from = "2027-01-01" });
        Assert.Equal(2, need.GetProperty("required_count").GetInt32());
        Assert.Equal(JsonValueKind.Null, need.GetProperty("valid_to").ValueKind);
        using var emptyNeed = await owner.PostAsJsonAsync(Hr + "/staffing-needs", new { });
        using var badNeed = await owner.PostAsJsonAsync(Hr + "/staffing-needs", new { department_id = Guid.NewGuid(), shift_type_id = Guid.NewGuid(), day_kind = "never", required_count = 1001, valid_from = "2027-02-01", valid_to = "2027-01-01" });
        using var wrongNeed = await owner.PostAsJsonAsync(Hr + "/staffing-needs", new { department_id = staff.Department, shift_type_id = early.Id(), day_kind = "holiday", required_count = "two", valid_from = "01/02/2027" });
        using var deniedNeed = await reader.PostAsJsonAsync(Hr + "/staffing-needs", new { department_id = staff.Department, shift_type_id = early.Id(), day_kind = "weekend", required_count = 1, valid_from = "2027-01-01" });
        var emptyNeedErrors = await emptyNeed.ReadJsonAsync();
        foreach (var key in new[] { "department_id", "shift_type_id", "day_kind", "required_count", "valid_from" })
        {
            Assert.True(emptyNeedErrors.HasError(key), key);
        }

        var badNeedErrors = await badNeed.ReadJsonAsync();
        foreach (var key in new[] { "department_id", "shift_type_id", "day_kind", "required_count", "valid_to" })
        {
            Assert.True(badNeedErrors.HasError(key), key);
        }

        var wrongNeedErrors = await wrongNeed.ReadJsonAsync();
        Assert.True(wrongNeedErrors.HasError("required_count"));
        Assert.True(wrongNeedErrors.HasError("valid_from"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedNeed.StatusCode);
    }

    /// <summary>The plan is generated from the sequences, the exceptions and the leave, shown on the board, published and moved.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Plan_IsGenerated_Shown_Published_AndMoved()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrShiftPlan");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var ownerId = await UserIdAsync(world.OwnerEmail);
        var early = await owner.CreateAsync(Types, new { code = "EARLY", name = "Early", category = "working", start_time = "06:00", end_time = "14:00", break_minutes = 30 });
        var late = await owner.CreateAsync(Types, new { code = "LATE", name = "Late", category = "working", start_time = "17:00", end_time = "01:00", break_minutes = 30 });
        var vacation = await owner.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "absence", is_paid_absence = true });
        var staff = await SeedStaffAsync(world.Tenant, await UserIdAsync(world.MemberEmail));
        var rotation = await owner.CreateAsync(Sequences, new { name = "Rotation", pattern = "rotation", steps = new string?[] { early.Id(), late.Id(), null } });
        _ = await owner.CreateAsync($"{Sequences}/assignments", new { employee_id = staff.First, shift_sequence_id = rotation.Id(), start_date = "2027-03-01" });
        _ = await owner.CreateAsync($"{Sequences}/assignments", new { employee_id = staff.Second, shift_sequence_id = rotation.Id(), start_date = "2027-03-01", offset_days = 1 });

        using var first = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07" });
        using var again = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07" });
        using var one = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07", employee_ids = new[] { staff.First } });
        using var nobody = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07", employee_ids = new[] { Guid.NewGuid() } });
        Assert.Equal(9, (await first.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
        Assert.Equal(9, (await again.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
        Assert.Equal(4, (await one.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());
        Assert.True((await nobody.ReadJsonAsync()).HasError("employee_ids.0"));

        using var noPeriod = await owner.PostAsJsonAsync($"{Shifts}/generate", new { });
        using var reversed = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-07", to = "2027-03-01", employee_ids = "all" });
        using var tooLong = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-01-01", to = "2028-06-01", employee_ids = (string[]?)null });
        using var badIds = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07", employee_ids = new object[] { "x", 3 } });
        using var tooManyIds = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07", employee_ids = new string?[1001] });
        using var deniedGenerate = await reader.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07" });
        var noPeriodErrors = await noPeriod.ReadJsonAsync();
        Assert.True(noPeriodErrors.HasError("from"));
        Assert.True(noPeriodErrors.HasError("to"));
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.True((await tooLong.ReadJsonAsync()).HasError("to"));
        Assert.True((await badIds.ReadJsonAsync()).HasError("employee_ids.0"));
        Assert.True((await tooManyIds.ReadJsonAsync()).HasError("employee_ids"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedGenerate.StatusCode);

        _ = await owner.CreateAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-01", employee_id = staff.First, shift_type_id = late.Id(), reason = "Swap" });
        _ = await owner.CreateAsync(Hr + "/shift-exceptions", new { exception_date = "2027-03-04" });
        _ = await owner.CreateAsync(Hr + "/staffing-needs", new { department_id = staff.Department, shift_type_id = early.Id(), day_kind = "weekday", required_count = 2, valid_from = "2027-01-01" });
        using var regenerated = await owner.PostAsJsonAsync($"{Shifts}/generate", new { from = "2027-03-01", to = "2027-03-07" });
        Assert.Equal(7, (await regenerated.ReadJsonAsync()).GetProperty("data").GetProperty("created").GetInt32());

        using var board = await owner.GetAtAsync($"{Shifts}/board?from=2027-03-01&to=2027-03-07&department_id={staff.Department}");
        var plan = (await board.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(7, plan.GetProperty("days").GetArrayLength());
        Assert.Equal("weekday", plan.GetProperty("days")[0].GetProperty("day_kind").GetString());
        Assert.Equal("weekend", plan.GetProperty("days")[5].GetProperty("day_kind").GetString());
        var rows = plan.GetProperty("rows").EnumerateArray().ToList();
        Assert.Equal(["Ada Rossi", "Bob Verdi"], [.. rows.Select(x => x.GetProperty("employee_name").GetString()!)]);
        Assert.Equal(3, rows[0].GetProperty("shifts").GetArrayLength());
        Assert.Equal(4, rows[1].GetProperty("shifts").GetArrayLength());
        var swapped = rows[0].GetProperty("shifts")[0];
        Assert.Equal("LATE", swapped.GetProperty("code").GetString());
        Assert.Equal("exception", swapped.GetProperty("source").GetString());
        Assert.Equal("draft", swapped.GetProperty("status").GetString());
        Assert.StartsWith("2027-03-01T17:00:00", swapped.GetProperty("starts_at").GetString(), StringComparison.Ordinal);
        Assert.Equal(450, swapped.GetProperty("planned_minutes").GetInt32());
        var coverage = plan.GetProperty("coverage").EnumerateArray().ToList();
        Assert.Equal(5, coverage.Count);
        var wednesday = coverage.Single(x => string.Equals(x.GetProperty("date").GetString(), "2027-03-03", StringComparison.Ordinal));
        Assert.Equal(2, wednesday.GetProperty("required").GetInt32());
        Assert.Equal(1, wednesday.GetProperty("assigned").GetInt32());
        Assert.Equal(1, wednesday.GetProperty("gap").GetInt32());
        Assert.NotEmpty(plan.GetProperty("violations").EnumerateArray());
        Assert.DoesNotContain(plan.GetProperty("violations").EnumerateArray(), x => x.GetProperty("is_blocking").GetBoolean());

        using var holidays = await owner.GetAtAsync($"{Shifts}/board?from=2027-03-26&to=2027-03-30&canton=ZH");
        var easter = (await holidays.ReadJsonAsync()).GetProperty("data").GetProperty("days");
        Assert.Equal("holiday", easter[0].GetProperty("day_kind").GetString());
        Assert.NotEqual(JsonValueKind.Null, easter[0].GetProperty("holiday").ValueKind);
        using var otherDepartment = await owner.GetAtAsync($"{Shifts}/board?from=2027-03-01&to=2027-03-07&department_id={staff.Other}");
        Assert.Empty((await otherDepartment.ReadJsonAsync()).GetProperty("data").GetProperty("rows").EnumerateArray());
        using var noBoardPeriod = await owner.GetAtAsync($"{Shifts}/board?department_id=nobody&canton=XX");
        using var unknownBoard = await owner.GetAtAsync($"{Shifts}/board?from=2027-03-01&to=2027-03-07&department_id={Guid.NewGuid()}&canton=xx");
        using var deniedBoard = await reader.GetAtAsync($"{Shifts}/board?from=2027-03-01&to=2027-03-07");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBoardPeriod.StatusCode);
        var unknownBoardErrors = await unknownBoard.ReadJsonAsync();
        Assert.True(unknownBoardErrors.HasError("department_id"));
        Assert.True(unknownBoardErrors.HasError("canton"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedBoard.StatusCode);

        var cover = await owner.CreateAsync(Shifts, new { employee_id = staff.First, shift_type_id = early.Id(), work_date = "2027-03-03", note = "Cover" });
        var absent = await owner.CreateAsync(Shifts, new { employee_id = staff.Second, shift_type_id = vacation.Id(), work_date = "2027-03-02" });
        Assert.Equal("manual", cover.GetProperty("source").GetString());
        Assert.Equal("draft", cover.GetProperty("status").GetString());
        Assert.Equal(450, cover.GetProperty("planned_minutes").GetInt32());
        Assert.Equal(staff.Department.ToString(), cover.GetProperty("department_id").GetString());
        Assert.Equal("Cover", cover.GetProperty("note").GetString());
        Assert.Equal(0, absent.GetProperty("planned_minutes").GetInt32());
        Assert.Equal(JsonValueKind.Null, absent.GetProperty("starts_at").ValueKind);

        using var duplicate = await owner.PostAsJsonAsync(Shifts, new { employee_id = staff.First, shift_type_id = early.Id(), work_date = "2027-03-03" });
        using var emptyShift = await owner.PostAsJsonAsync(Shifts, new { });
        using var unknownShift = await owner.PostAsJsonAsync(Shifts, new { employee_id = Guid.NewGuid(), shift_type_id = Guid.NewGuid(), work_date = "2027-03-03", note = new string('n', 1001) });
        using var deniedShift = await reader.PostAsJsonAsync(Shifts, new { employee_id = staff.First, shift_type_id = early.Id(), work_date = "2027-03-09" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await duplicate.ReadJsonAsync()).HasError("shift_type_id"));
        var emptyShiftErrors = await emptyShift.ReadJsonAsync();
        foreach (var key in new[] { "employee_id", "shift_type_id", "work_date" })
        {
            Assert.True(emptyShiftErrors.HasError(key), key);
        }

        var unknownShiftErrors = await unknownShift.ReadJsonAsync();
        Assert.True(unknownShiftErrors.HasError("employee_id"));
        Assert.True(unknownShiftErrors.HasError("shift_type_id"));
        Assert.True(unknownShiftErrors.HasError("note"));
        Assert.Equal(HttpStatusCode.Forbidden, deniedShift.StatusCode);

        using var blockedBoard = await owner.GetAtAsync($"{Shifts}/board?from=2027-03-01&to=2027-03-07");
        var blocking = (await blockedBoard.ReadJsonAsync()).GetProperty("data").GetProperty("violations").EnumerateArray().Where(x => x.GetProperty("is_blocking").GetBoolean()).ToList();
        Assert.NotEmpty(blocking);
        Assert.Equal("2027-03-03", blocking[0].GetProperty("date").GetString());
        Assert.Equal("Ada Rossi", blocking[0].GetProperty("employee_name").GetString());

        using var refused = await owner.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07" });
        using var shortReason = await owner.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07", acknowledgement_reason = "ab" });
        using var invalidPublish = await owner.PostAsJsonAsync($"{Shifts}/publish", new { department_id = Guid.NewGuid(), acknowledgement_reason = new string('r', 1001) });
        using var deniedPublish = await reader.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07", acknowledgement_reason = "Permit" });
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("acknowledgement_reason"));
        Assert.True((await shortReason.ReadJsonAsync()).HasError("acknowledgement_reason"));
        var invalidPublishErrors = await invalidPublish.ReadJsonAsync();
        foreach (var key in new[] { "from", "to", "department_id", "acknowledgement_reason" })
        {
            Assert.True(invalidPublishErrors.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.Forbidden, deniedPublish.StatusCode);

        using var published = await owner.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07", acknowledgement_reason = "Permit of the authority" });
        var publication = (await published.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, published.StatusCode);
        Assert.Equal(9, publication.GetProperty("shift_count").GetInt32());
        Assert.Equal(2, publication.GetProperty("employee_count").GetInt32());
        Assert.Equal("Permit of the authority", publication.GetProperty("acknowledgement_reason").GetString());
        Assert.Equal(ownerId.ToString(), publication.GetProperty("published_by").GetString());
        Assert.NotEmpty(publication.GetProperty("violations").EnumerateArray());
        Assert.Equal("2027-03-01", publication.GetProperty("period_from").GetString());
        using var nothingLeft = await owner.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07", acknowledgement_reason = "Again", department_id = staff.Department });
        Assert.Equal(0, (await nothingLeft.ReadJsonAsync()).GetProperty("data").GetProperty("shift_count").GetInt32());

        using var mine = await member.GetAtAsync($"{Hr}/time/my-shifts?from=2027-03-01&to=2027-03-07");
        var own = (await mine.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(4, own.Count);
        Assert.All(own, x => Assert.Equal("published", x.GetProperty("status").GetString()));

        var movedBody = new { employee_id = staff.First, shift_type_id = late.Id(), work_date = "2027-03-06", note = "Moved" };
        using var moved = await owner.PutAsJsonAsync($"{Shifts}/{cover.Id()}", movedBody);
        using var clash = await owner.PutAsJsonAsync($"{Shifts}/{cover.Id()}", new { employee_id = staff.First, shift_type_id = late.Id(), work_date = "2027-03-02" });
        using var unknownMove = await owner.PutAsJsonAsync($"{Shifts}/{Guid.NewGuid()}", movedBody);
        using var invalidMove = await owner.PutAsJsonAsync($"{Shifts}/{cover.Id()}", new { });
        using var deniedMove = await reader.PutAsJsonAsync($"{Shifts}/{cover.Id()}", movedBody);
        var shift = (await moved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, moved.StatusCode);
        Assert.Equal("draft", shift.GetProperty("status").GetString());
        Assert.Equal(JsonValueKind.Null, shift.GetProperty("shift_publication_id").ValueKind);
        Assert.Equal("2027-03-06", shift.GetProperty("work_date").GetString());
        Assert.Equal(late.Id(), shift.GetProperty("shift_type_id").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, clash.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownMove.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalidMove.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedMove.StatusCode);
        using var afterMove = await member.GetAtAsync($"{Hr}/time/my-shifts?from=2027-03-01&to=2027-03-07");
        Assert.Equal(3, (await afterMove.ReadJsonAsync()).GetProperty("data").GetArrayLength());

        using var removed = await owner.DeleteAtAsync($"{Shifts}/{cover.Id()}");
        using var removedAgain = await owner.DeleteAtAsync($"{Shifts}/{cover.Id()}");
        using var deniedRemove = await reader.DeleteAtAsync($"{Shifts}/{absent.Id()}");
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedRemove.StatusCode);
    }

    /// <summary>The absence plan lists approved leave and published absence shifts, day by day.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AbsencePlan_ListsLeave_AndPublishedAbsenceShifts()
    {
        var world = await factory.SeedPurchasesWorldAsync("HrAbsencePlan");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var vacation = await owner.CreateAsync(Types, new { code = "VAC", name = "Vacation", category = "absence", is_paid_absence = true });
        var staff = await SeedStaffAsync(world.Tenant, userId: null);
        var shift = await owner.CreateAsync(Shifts, new { employee_id = staff.Second, shift_type_id = vacation.Id(), work_date = "2027-03-02" });

        using var draftPlan = await owner.GetAtAsync($"{Hr}/absence-plan?from=2027-03-01&to=2027-03-07");
        var leaveOnly = (await draftPlan.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["2027-03-07"], [.. leaveOnly.Select(x => x.GetProperty("date").GetString()!)]);
        Assert.Equal("leave", leaveOnly[0].GetProperty("source").GetString());
        Assert.Equal("vacation", leaveOnly[0].GetProperty("type").GetString());
        Assert.True(leaveOnly[0].GetProperty("is_paid").GetBoolean());
        Assert.Equal("Ada Rossi", leaveOnly[0].GetProperty("employee_name").GetString());

        using var published = await owner.PostAsJsonAsync($"{Shifts}/publish", new { from = "2027-03-01", to = "2027-03-07" });
        Assert.Equal(HttpStatusCode.Created, published.StatusCode);
        using var plan = await owner.GetAtAsync($"{Hr}/absence-plan?from=2027-03-01&to=2027-03-31&department_id={staff.Department}");
        var entries = (await plan.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["2027-03-02", "2027-03-07", "2027-03-08", "2027-03-09"], [.. entries.Select(x => x.GetProperty("date").GetString()!)]);
        Assert.Equal("shift", entries[0].GetProperty("source").GetString());
        Assert.Equal("VAC", entries[0].GetProperty("type").GetString());
        Assert.Equal("Bob Verdi", entries[0].GetProperty("employee_name").GetString());
        Assert.Equal(shift.GetProperty("employee_id").GetString(), entries[0].GetProperty("employee_id").GetString());

        using var otherDepartment = await owner.GetAtAsync($"{Hr}/absence-plan?from=2027-03-01&to=2027-03-31&department_id={staff.Other}");
        using var invalid = await owner.GetAtAsync($"{Hr}/absence-plan?department_id={Guid.NewGuid()}");
        using var badDepartment = await owner.GetAtAsync($"{Hr}/absence-plan?from=2027-03-01&to=2027-03-31&department_id=nobody");
        using var deniedPlan = await reader.GetAtAsync($"{Hr}/absence-plan?from=2027-03-01&to=2027-03-31");
        Assert.Empty((await otherDepartment.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var invalidErrors = await invalid.ReadJsonAsync();
        Assert.True(invalidErrors.HasError("from"));
        Assert.True(invalidErrors.HasError("department_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDepartment.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPlan.StatusCode);
    }

    private Task<Guid> UserIdAsync(string email) =>
        factory.InGlobalScopeAsync(async db => (await db.Users.FirstAsync(x => x.Email == email)).Id);

    private Task<Guid> SeedSharedTypeAsync() =>
        factory.InGlobalScopeAsync(async db =>
        {
            var shared = new ShiftType { Code = "SHARED", Name = "Shared", Category = ShiftCategories.Absence };
            db.Add(shared);
            await db.SaveChangesAsync();
            return shared.Id;
        });

    /// <summary>Seeds two departments, two employees of the first one and approved leave of the first employee on 7 to 9 March 2027.</summary>
    /// <param name="tenant">The tenant.</param>
    /// <param name="userId">The user the first employee is linked to.</param>
    /// <returns>The employees and the departments.</returns>
    private Task<Staff> SeedStaffAsync(Guid tenant, Guid? userId) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var department = new Department { Code = "OPS", Name = "Operations" };
            department.AssignTenant(tenant);
            var other = new Department { Code = "ADM", Name = "Administration" };
            other.AssignTenant(tenant);
            db.AddRange(department, other);
            await db.SaveChangesAsync();
            var first = new Employee { EmployeeNumber = "SH-1", FirstName = "Ada", LastName = "Rossi", FullName = "Ada Rossi", WorkEmail = "ada.rossi@example.test", UserId = userId, DepartmentId = department.Id, HireDate = new DateOnly(2019, 1, 1) };
            first.AssignTenant(tenant);
            var second = new Employee { EmployeeNumber = "SH-2", FirstName = "Bob", LastName = "Verdi", FullName = "Bob Verdi", WorkEmail = "bob.verdi@example.test", DepartmentId = department.Id, HireDate = new DateOnly(2019, 1, 1) };
            second.AssignTenant(tenant);
            var kind = new LeaveType { Code = "VAC", Name = "Vacation", Category = "vacation", IsPaid = true };
            kind.AssignTenant(tenant);
            db.AddRange(first, second, kind);
            await db.SaveChangesAsync();
            var approved = new LeaveRequest { EmployeeId = first.Id, LeaveTypeId = kind.Id, RequestNumber = "SH-LR-1", StartDate = new DateOnly(2027, 3, 7), EndDate = new DateOnly(2027, 3, 9), Status = LeaveRequestStatuses.Approved };
            approved.AssignTenant(tenant);
            var pending = new LeaveRequest { EmployeeId = second.Id, LeaveTypeId = kind.Id, RequestNumber = "SH-LR-2", StartDate = new DateOnly(2027, 3, 3), EndDate = new DateOnly(2027, 3, 3), Status = LeaveRequestStatuses.Pending };
            pending.AssignTenant(tenant);
            db.AddRange(approved, pending);
            await db.SaveChangesAsync();
            return new Staff(first.Id, second.Id, department.Id, other.Id);
        });

    private sealed record Staff(Guid First, Guid Second, Guid Department, Guid Other);
}
