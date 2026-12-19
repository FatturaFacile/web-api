// <copyright file="SubmitRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="SubmitRequestCommand"/>.</summary>
/// <param name="requests">The leave requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="staffing">The staffing check.</param>
/// <param name="book">The request book.</param>
/// <param name="views">The request views.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class SubmitRequestCommandHandler(
    IRepository<LmLeaveRequest> requests,
    IRepository<Employee> employees,
    LmStaffing staffing,
    LmRequestBook book,
    LmRequestViews views,
    LmSecrets secrets,
    LmActors actors,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<SubmitRequestCommand, LmRequestDto>
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    private const decimal Legge104Tolerance = 0.01m;

    private const decimal DefaultLegge104Days = 3m;

    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(SubmitRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Text(decimal value) => LmDecimal.Round2(value).ToString("0.00", CultureInfo.InvariantCulture);

    private static void EnsureStaffed(LmStaffingCheckDto check, string leaveType)
    {
        if (check is { Breached: true, EnforceHardBlock: true } && LmLeaveTypeCodes.ConsumesBalance(leaveType))
        {
            var first = check.CriticalDays[0];
            throw LmErrors.StaffingBreached(first.Date, first.PresentCount, first.RequiredMin);
        }
    }

    private async Task<LmRequestDto> HandleCoreAsync(SubmitRequestCommand command, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        await EnsureMaySubmitAsync(command.EmployeeId!.Value, me, cancellationToken).ConfigureAwait(false);
        var employee = await employees.GetByIdAsync(command.EmployeeId.Value, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.EmployeeNotFound();
        var country = string.IsNullOrEmpty(command.Country) ? LmAbsenceRules.CountryOf(employee) : command.Country;
        var leaveType = command.LeaveType!;
        var start = command.StartDate!.Value;
        var end = command.EndDate!.Value;
        await book.EnsureNoOverlapAsync(employee.Id, start, end, cancellationToken).ConfigureAwait(false);

        var policy = await book.ResolvePolicyAsync(command.PolicyId, country, leaveType, cancellationToken).ConfigureAwait(false);
        var hoursPerDay = policy?.HoursPerWorkday ?? LmRequestRules.DefaultHoursPerDay;
        var unit = command.DurationUnit ?? policy?.UnitMode ?? LmLeaveTypeCodes.DefaultUnitMode(leaveType);
        var (days, hours) = LmRequestRules.Resolve(start, end, hoursPerDay, command.HalfDayOrHourlyDuration, command.RequestedDays, command.RequestedHours);
        if (string.Equals(leaveType, LmLeaveTypeCodes.ItLegge104, StringComparison.Ordinal))
        {
            await EnsureLegge104LimitAsync(employee.Id, start, hours, policy, cancellationToken).ConfigureAwait(false);
        }

        var check = await staffing.CheckAsync(employee.DepartmentId, start, end, excludeRequestId: null, cancellationToken).ConfigureAwait(false);
        EnsureStaffed(check, leaveType);
        var amount = string.Equals(unit, LmUnitModes.Hours, StringComparison.Ordinal) ? hours : days;
        var ledger = policy is not null && LmLeaveTypeCodes.ConsumesBalance(leaveType)
            ? await book.ReserveAsync(employee, policy, start.Year, amount, cancellationToken).ConfigureAwait(false)
            : null;

        var leave = new LmLeaveRequest
        {
            EmployeeId = employee.Id,
            DepartmentId = employee.DepartmentId,
            PolicyId = policy?.Id,
            LedgerId = ledger?.Id,
            RequestNumber = string.Create(CultureInfo.InvariantCulture, $"LM-{clock.GetUtcNow().UtcDateTime:yyyyMMdd}-{RandomNumberGenerator.GetString(NumberAlphabet, 5)}"),
            Country = country,
            LeaveType = leaveType,
            StartDate = start,
            EndDate = end,
            HalfDayOrHourlyDuration = command.HalfDayOrHourlyDuration,
            DurationUnit = unit,
            RequestedDays = days,
            RequestedHours = hours,
            Status = LmRequestStatuses.PendingApproval,
            Legge104BeneficiaryRef = secrets.Protect(command.Legge104BeneficiaryRef),
            IndemnityBreakdownJson = LmRequestJson.Serialize(LmIndemnityRules.Calculate(country, leaveType, start, end, policy)),
            StaffingCheckResultJson = LmRequestJson.Serialize(check),
            Notes = secrets.Protect(command.Notes),
            MetadataJson = command.MetadataJson,
        };
        leave.EnsureIdentity();
        await requests.AddAsync(leave, cancellationToken).ConfigureAwait(false);
        await book.AppendAsync("LM_LEAVE_REQUEST_SUBMITTED", leave, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        await StartApprovalAsync(leave, policy, me, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureMaySubmitAsync(Guid employeeId, Guid me, CancellationToken cancellationToken)
    {
        if (!await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false)
            && !await employees.AnyAsync(x => x.Id == employeeId && x.UserId == me, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Forbidden();
        }
    }

    private async Task StartApprovalAsync(LmLeaveRequest leave, LmEntitlementPolicy? policy, Guid me, CancellationToken cancellationToken)
    {
        if (policy is { RequiresApproval: false })
        {
            await book.ApproveAsync(leave, me, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            _ = await book.InitialiseChainAsync(leave, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task EnsureLegge104LimitAsync(Guid employeeId, DateOnly start, decimal requestedHours, LmEntitlementPolicy? policy, CancellationToken cancellationToken)
    {
        var maxDays = policy?.Legge104MonthlyDaysLimit ?? DefaultLegge104Days;
        var hoursPerDay = policy?.HoursPerWorkday ?? LmRequestRules.DefaultHoursPerDay;
        var maxHours = maxDays * (hoursPerDay > 0m ? hoursPerDay : LmRequestRules.DefaultHoursPerDay);
        var monthStart = new DateOnly(start.Year, start.Month, 1);
        var monthEnd = new DateOnly(start.Year, start.Month, DateTime.DaysInMonth(start.Year, start.Month));
        string[] occupying = [.. LmRequestStatuses.Active];
        var used = (await requests.ListAsync(
            x => x.EmployeeId == employeeId && x.LeaveType == LmLeaveTypeCodes.ItLegge104 && occupying.Contains(x.Status),
            cancellationToken).ConfigureAwait(false)).Where(x => x.StartDate >= monthStart && x.StartDate <= monthEnd).Sum(x => x.RequestedHours);
        if (used + requestedHours > maxHours + Legge104Tolerance)
        {
            throw LmErrors.Legge104LimitExceeded(Text(used), Text(requestedHours), Text(maxHours));
        }
    }
}
