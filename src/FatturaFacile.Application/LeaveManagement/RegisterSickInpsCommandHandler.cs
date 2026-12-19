// <copyright file="RegisterSickInpsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="RegisterSickInpsCommand"/>.</summary>
/// <param name="requests">The leave requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="staffing">The staffing check.</param>
/// <param name="book">The request book.</param>
/// <param name="views">The request views.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="actors">The actors.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class RegisterSickInpsCommandHandler(
    IRepository<LmLeaveRequest> requests,
    IRepository<Employee> employees,
    LmStaffing staffing,
    LmRequestBook book,
    LmRequestViews views,
    LmSecrets secrets,
    LmActors actors,
    IUnitOfWork unitOfWork,
    TimeProvider clock)
    : IRequestHandler<RegisterSickInpsCommand, LmRequestDto>
{
    private const string NumberAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <inheritdoc/>
    public Task<LmRequestDto> Handle(RegisterSickInpsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LmRequestDto> HandleCoreAsync(RegisterSickInpsCommand command, CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        await EnsureMaySubmitAsync(command.EmployeeId!.Value, me, cancellationToken).ConfigureAwait(false);
        var employee = await employees.GetByIdAsync(command.EmployeeId.Value, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.EmployeeNotFound();
        var country = string.IsNullOrEmpty(command.Country) ? LmAbsenceRules.CountryOf(employee) : command.Country;
        var leaveType = command.LeaveType ?? LmLeaveTypeCodes.SickLeave;
        var start = command.StartDate!.Value;
        var end = command.EndDate!.Value;
        await book.EnsureNoOverlapAsync(employee.Id, start, end, cancellationToken).ConfigureAwait(false);

        var protocol = string.IsNullOrWhiteSpace(command.InpsMedicalCertificateProtocolNumber) ? null : command.InpsMedicalCertificateProtocolNumber.Trim().ToUpperInvariant();
        if (protocol is null && string.Equals(country, LmCountries.Italy, StringComparison.Ordinal) && string.Equals(leaveType, LmLeaveTypeCodes.SickLeave, StringComparison.Ordinal))
        {
            throw LmErrors.InpsPucRequired();
        }

        var policy = await book.ResolvePolicyAsync(command.PolicyId, country, leaveType, cancellationToken).ConfigureAwait(false);
        var hoursPerDay = policy?.HoursPerWorkday ?? LmRequestRules.DefaultHoursPerDay;
        var (days, hours) = LmRequestRules.Resolve(start, end, hoursPerDay, command.HalfDayOrHourlyDuration, command.RequestedDays, command.RequestedHours);
        var indemnity = LmIndemnityRules.Calculate(country, leaveType, start, end, policy, command.IjmKtgWaitingDays, command.IsAccidentOccupational);
        var check = await staffing.CheckAsync(employee.DepartmentId, start, end, excludeRequestId: null, cancellationToken).ConfigureAwait(false);

        var autoApprove = command.AutoApprove ?? true;
        var now = clock.GetUtcNow().UtcDateTime;
        var leave = new LmLeaveRequest
        {
            EmployeeId = employee.Id,
            DepartmentId = employee.DepartmentId,
            PolicyId = policy?.Id,
            RequestNumber = string.Create(CultureInfo.InvariantCulture, $"MED-{now:yyyyMMdd}-{RandomNumberGenerator.GetString(NumberAlphabet, 5)}"),
            Country = country,
            LeaveType = leaveType,
            StartDate = start,
            EndDate = end,
            HalfDayOrHourlyDuration = command.HalfDayOrHourlyDuration,
            DurationUnit = LmUnitModes.Days,
            RequestedDays = days,
            RequestedHours = hours,
            Status = autoApprove ? LmRequestStatuses.Approved : LmRequestStatuses.PendingApproval,
            InpsMedicalCertificateProtocolNumber = secrets.Protect(protocol),
            SuvaClaimNumber = secrets.Protect(command.SuvaClaimNumber),
            InailClaimNumber = secrets.Protect(command.InailClaimNumber),
            MedicalCertificateDocId = command.MedicalCertificateDocId,
            CertificateIssueDate = command.CertificateIssueDate,
            IsAccidentOccupational = command.IsAccidentOccupational,
            IsFaultAbsence = command.IsFaultAbsence ?? false,
            IsPregnancyRelated = command.IsPregnancyRelated ?? false,
            IjmKtgWaitingDays = command.IjmKtgWaitingDays,
            IpgEoAllowanceCode = command.IpgEoAllowanceCode,
            IndemnityBreakdownJson = LmRequestJson.Serialize(indemnity),
            StaffingCheckResultJson = LmRequestJson.Serialize(check),
            ApprovedByUserId = autoApprove ? me : null,
            ApprovedAt = autoApprove ? now : null,
            Notes = secrets.Protect(command.Notes),
        };
        leave.EnsureIdentity();
        await requests.AddAsync(leave, cancellationToken).ConfigureAwait(false);
        await book.AppendAsync("LM_SICK_OR_ACCIDENT_REGISTERED", leave, cancellationToken).ConfigureAwait(false);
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
}
