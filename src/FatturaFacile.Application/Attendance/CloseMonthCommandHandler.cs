// <copyright file="CloseMonthCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="CloseMonthCommand"/>. For every employee it builds the timesheet of each day of the month (a working day without
/// punches counts as a missing day), refuses to close while a day waits for the personnel office or a correction is pending, splits the
/// approved overtime between the time bank (it stays as time off) and the payroll (it leaves the bank and is paid), locks the daily
/// timesheets for payroll and stores the payroll-ready payload. An employee that cannot be closed is reported with the reason and never
/// stops the others; the rebuilt days are kept, so the findings show in the queue of the personnel office.
/// </summary>
/// <param name="evaluation">The evaluation of the days against the labour law.</param>
/// <param name="profiles">The labour rules.</param>
/// <param name="bank">The time bank.</param>
/// <param name="actors">The caller.</param>
/// <param name="sheets">The timesheets.</param>
/// <param name="corrections">The correction requests.</param>
/// <param name="closures">The monthly closures.</param>
/// <param name="extras">The attendance rules of the employees.</param>
/// <param name="employees">The employees.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class CloseMonthCommandHandler(
    AttendanceEvaluation evaluation,
    AttendanceProfiles profiles,
    AttendanceTimeBank bank,
    TimeActors actors,
    IRepository<AttTimesheet> sheets,
    IRepository<AttCorrection> corrections,
    IRepository<AttMonthClosure> closures,
    IRepository<AttEmployeeProfile> extras,
    IRepository<Employee> employees,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<CloseMonthCommand, AttMonthlyCloseDto>
{
    /// <inheritdoc/>
    public Task<AttMonthlyCloseDto> Handle(CloseMonthCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static AttBlockedEmployeeDto Block(Guid userId, string code, params (string Key, object? Value)[] context) =>
        new() { EmployeeId = userId, Code = code, Context = context.ToDictionary(c => c.Key, c => c.Value, StringComparer.Ordinal) };

    private static Dictionary<string, object?> Totals(IReadOnlyList<AttTimesheet> rows, int statutory, int approved) => new(StringComparer.Ordinal)
    {
        ["working_days"] = rows.Count(s => s.ActualWorkedMinutes > 0),
        ["remote_days"] = rows.Count(s => s.ActualWorkedMinutes > 0 && string.Equals(s.WorkMode, AttWorkModes.RemoteSmartWorking, StringComparison.Ordinal)),
        ["scheduled_minutes"] = rows.Sum(s => s.ScheduledMinutes),
        ["worked_minutes"] = rows.Sum(s => s.ActualWorkedMinutes),
        ["break_minutes"] = rows.Sum(s => s.BreakMinutes),
        ["deducted_break_minutes"] = rows.Sum(s => s.MandatoryUnpaidBreakDeductedMinutes),
        ["delta_flextime_minutes"] = rows.Sum(s => s.DeltaFlextimeMinutes),
        ["ueberstunden_minutes"] = rows.Sum(s => s.SwissUeberstundenMinutes),
        ["ueberzeit_minutes"] = statutory,
        ["italian_overtime_minutes"] = rows.Sum(s => s.ItalianOvertimeMinutes),
        ["approved_overtime_minutes"] = approved,
        ["night_minutes"] = rows.Sum(s => s.NightShiftMinutes),
        ["sunday_holiday_minutes"] = rows.Sum(s => s.SundayHolidayMinutes),
        ["meal_vouchers"] = rows.Count(s => s.MealVoucherEligible),
    };

    private async Task<AttMonthlyCloseDto> HandleCoreAsync(CloseMonthCommand request, CancellationToken cancellationToken)
    {
        var year = request.Year.Value!.Value;
        var month = request.Month.Value!.Value;
        var defaultMode = request.DefaultMode.Or(fallback: null) ?? AttCompensationModes.TimeBankGleitzeit;
        var allocations = request.Allocations
            .Where(a => a.EmployeeId.Value is not null)
            .ToDictionary(a => a.EmployeeId.Value!.Value, a => (Mode: a.Mode.Value!, Approved: a.ApprovedMinutes.Or(fallback: null)));
        var closed = new List<AttClosedEmployeeDto>();
        var blocked = new List<AttBlockedEmployeeDto>();
        foreach (var userId in await PeopleAsync(request, year, month, cancellationToken).ConfigureAwait(false))
        {
            var (plan, block) = await PrepareAsync(userId, year, month, allocations.TryGetValue(userId, out var chosen) ? chosen : (defaultMode, null), cancellationToken).ConfigureAwait(false);
            if (block is not null)
            {
                blocked.Add(block);
                continue;
            }

            closed.Add(await CommitAsync(plan!, year, month, cancellationToken).ConfigureAwait(false));
        }

        return new AttMonthlyCloseDto { Closed = closed, Blocked = blocked };
    }

    private async Task<IReadOnlyList<Guid>> PeopleAsync(CloseMonthCommand request, int year, int month, CancellationToken cancellationToken)
    {
        if (request.EmployeeIds.Or(fallback: null) is { } sent)
        {
            return [.. sent.Distinct()];
        }

        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var open = await sheets.ListAsync(s => s.WorkDate >= from && s.WorkDate <= to && s.Status != AttTimesheetStatuses.ClosedForPayroll, cancellationToken).ConfigureAwait(false);
        var configured = await extras.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. open.Select(s => s.UserId).Concat(configured.Select(p => p.UserId)).Distinct()];
    }

    private async Task<(Plan? Plan, AttBlockedEmployeeDto? Block)> PrepareAsync(Guid userId, int year, int month, (string Mode, int? Approved) allocation, CancellationToken cancellationToken)
    {
        var employee = (await employees.ListAsync(e => e.UserId == userId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (employee is null)
        {
            return (null, Block(userId, "employee_not_found"));
        }

        var from = new DateOnly(year, month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        if (await closures.AnyAsync(c => c.UserId == userId && c.Year == year && c.Month == month, cancellationToken).ConfigureAwait(false))
        {
            return (null, Block(userId, "month_already_closed", ("year", year), ("month", month)));
        }

        if (to >= TimeClock.LocalDay(clock.GetUtcNow().UtcDateTime))
        {
            return (null, Block(userId, "month_not_finished", ("year", year), ("month", month)));
        }

        var days = Enumerable.Range(0, to.Day).Select(from.AddDays).ToList();
        _ = await evaluation.EvaluateRangeAsync(userId, days, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        bank.Release();
        var waiting = await corrections.CountAsync(c => c.UserId == userId && c.Status == AttCorrectionStatuses.Pending && c.WorkDate >= from && c.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        if (waiting > 0)
        {
            return (null, Block(userId, "month_has_pending_corrections", ("count", waiting)));
        }

        var rows = (await sheets.ListAsync(s => s.UserId == userId && s.WorkDate >= from && s.WorkDate <= to, cancellationToken).ConfigureAwait(false)).OrderBy(s => s.WorkDate).ToList();
        if (rows.Count == 0)
        {
            return (null, Block(userId, "nothing_to_close", ("year", year), ("month", month)));
        }

        var awaiting = rows.Where(s => string.Equals(s.Status, AttTimesheetStatuses.AnomalyPending, StringComparison.Ordinal)).ToList();
        if (awaiting.Count > 0)
        {
            return (null, Block(userId, "month_has_anomalies", ("count", awaiting.Count), ("dates", awaiting.ConvertAll(s => AttendanceMappingHelpers.Day(s.WorkDate)))));
        }

        var overtime = rows.Sum(s => s.OvertimeMinutes);
        var approved = allocation.Approved ?? overtime;
        if (approved < 0 || approved > overtime)
        {
            return (null, Block(userId, "approved_exceeds_overtime", ("approved", approved), ("overtime", overtime)));
        }

        var rules = await profiles.RulesAsync(userId, cancellationToken).ConfigureAwait(false);
        return (new Plan(userId, employee, rules, from, to, rows, allocation.Mode, approved), null);
    }

    private async Task<AttClosedEmployeeDto> CommitAsync(Plan plan, int year, int month, CancellationToken cancellationToken)
    {
        var now = clock.GetUtcNow().UtcDateTime;
        var me = actors.RequireUserId();
        var remaining = plan.Approved;
        foreach (var sheet in plan.Sheets)
        {
            var share = Math.Min(remaining, sheet.OvertimeMinutes);
            remaining -= share;
            sheet.ApprovedOvertimeMinutes = share;
            sheet.OvertimeCompensationMode = share > 0 ? plan.Mode : null;
            sheet.Status = AttTimesheetStatuses.ClosedForPayroll;
            sheet.ClosedAt = now;
            sheet.ClosedByUserId = me;
            sheets.Update(sheet);
        }

        var payroll = string.Equals(plan.Mode, AttCompensationModes.PayrollPayout, StringComparison.Ordinal);
        var statutory = plan.Sheets.Sum(s => s.SwissUeberzeitMinutes);
        var payoutStatutory = payroll ? Math.Min(plan.Approved, statutory) : 0;
        var payoutTotal = payroll ? plan.Approved : 0;
        var closure = new AttMonthClosure { UserId = plan.UserId, Year = year, Month = month, Jurisdiction = plan.Rules.Jurisdiction, ClosedByUserId = me, ClosedAt = now };
        await bank.PayoutAsync(plan.UserId, AttBuckets.Gleitzeit, payoutTotal, closure.Id, plan.To, cancellationToken).ConfigureAwait(false);
        await bank.PayoutAsync(plan.UserId, AttBuckets.UeberzeitArg, payoutStatutory, closure.Id, plan.To, cancellationToken).ConfigureAwait(false);
        var ledger = await bank.LedgerAsync(plan.UserId, cancellationToken).ConfigureAwait(false);
        var italy = plan.Rules.IsItalian;
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["employee"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["id"] = plan.UserId, ["employee_number"] = plan.Employee.EmployeeNumber, ["full_name"] = plan.Employee.FullName },
            ["period"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["year"] = year, ["month"] = month, ["from"] = AttendanceMappingHelpers.Day(plan.From), ["to"] = AttendanceMappingHelpers.Day(plan.To) },
            ["jurisdiction"] = plan.Rules.Jurisdiction,
            ["seco_regime"] = plan.Rules.Regime,
            ["totals"] = Totals(plan.Sheets, statutory, plan.Approved),
            ["overtime"] = new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["compensation_mode"] = plan.Mode,
                ["approved_minutes"] = plan.Approved,
                ["payout"] = new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["ueberzeit_minutes"] = payoutStatutory,
                    ["ueberstunden_minutes"] = italy ? 0 : payoutTotal - payoutStatutory,
                    ["italian_overtime_minutes"] = italy ? payoutTotal : 0,
                },
                ["time_bank_credit_minutes"] = payroll ? 0 : plan.Approved,
            },
            ["time_bank"] = new Dictionary<string, object?>(StringComparer.Ordinal) { ["gleitzeit_balance_minutes"] = ledger.GleitzeitBalanceMinutes, ["ueberzeit_arg_balance_minutes"] = ledger.UeberzeitArgBalanceMinutes },
            ["generated_at"] = TimeClock.FormatUtc(now),
        };
        closure.Totals = JsonSerializer.Serialize(payload["totals"]);
        closure.PayrollPayload = JsonSerializer.Serialize(payload);
        await closures.AddAsync(closure, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        bank.Release();
        return new AttClosedEmployeeDto
        {
            EmployeeId = plan.UserId,
            ClosureId = closure.Id,
            ApprovedOvertimeMinutes = plan.Approved,
            CompensationMode = plan.Mode,
            PayoutMinutes = payoutTotal,
            Days = plan.Sheets.Count,
        };
    }

    private sealed record Plan(Guid UserId, Employee Employee, AttEmployeeRules Rules, DateOnly From, DateOnly To, IReadOnlyList<AttTimesheet> Sheets, string Mode, int Approved);
}
