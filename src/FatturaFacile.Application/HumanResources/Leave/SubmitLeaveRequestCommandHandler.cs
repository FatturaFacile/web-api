// <copyright file="SubmitLeaveRequestCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Handles <see cref="SubmitLeaveRequestCommand"/>.</summary>
/// <param name="requests">The requests.</param>
/// <param name="balances">The balances.</param>
/// <param name="types">The leave types.</param>
/// <param name="employees">The employees.</param>
/// <param name="contracts">The employment contracts.</param>
/// <param name="book">The leave book.</param>
/// <param name="views">The request views.</param>
/// <param name="protector">The protector of the reason and certificate.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SubmitLeaveRequestCommandHandler(
    IRepository<LeaveRequest> requests,
    IRepository<LeaveBalance> balances,
    IRepository<LeaveType> types,
    IRepository<Employee> employees,
    IRepository<EmploymentContract> contracts,
    LeaveBook book,
    LeaveViews views,
    ISecretProtector protector,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SubmitLeaveRequestCommand, LeaveRequestDto>
{
    private const string NumberAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    private const decimal DefaultDailyHours = 8m;

    /// <inheritdoc/>
    public Task<LeaveRequestDto> Handle(SubmitLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LeaveRequestDto> HandleCoreAsync(SubmitLeaveRequestCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Value!.Value;
        var typeId = request.LeaveTypeId.Value!.Value;
        var start = request.StartDate.Value!.Value;
        var end = request.EndDate.Value!.Value;
        var hours = request.TotalHours.Value!.Value;

        var employee = await employees.GetByIdAsync(employeeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.EmployeeNotFound();
        var type = await types.GetByIdAsync(typeId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeaveTypeUnknown();
        if (!type.IsActive)
        {
            throw HrErrors.LeaveTypeInactive();
        }

        string[] holding = [LeaveRequestStatuses.Pending, LeaveRequestStatuses.Approved];
        if (await requests.AnyAsync(x => x.EmployeeId == employeeId && holding.Contains(x.Status) && x.StartDate <= end && x.EndDate >= start, cancellationToken).ConfigureAwait(false))
        {
            throw HrErrors.LeaveOverlap();
        }

        var balance = await book.BalanceAsync(employeeId, typeId, start.Year, cancellationToken).ConfigureAwait(false);
        var opened = balance is null;
        balance ??= new LeaveBalance
        {
            EmployeeId = employeeId,
            LeaveTypeId = typeId,
            FiscalYear = start.Year,
            EntitlementHours = type.AnnualEntitlementHours,
            AccruedHours = type.AnnualEntitlementHours,
            AvailableHours = type.AnnualEntitlementHours,
            LastAccruedAt = clock.GetUtcNow().UtcDateTime,
        };
        if (LeaveCategories.Entitlement.Contains(type.Category, StringComparer.Ordinal) && balance.AvailableHours < hours)
        {
            throw HrErrors.LeaveBalanceInsufficient(balance.AvailableHours, hours);
        }

        balance.PendingHours += hours;
        balance.AvailableHours -= hours;

        var leave = new LeaveRequest
        {
            EmployeeId = employee.Id,
            LeaveTypeId = type.Id,
            RequestNumber = string.Create(CultureInfo.InvariantCulture, $"LVR-{clock.GetUtcNow().UtcDateTime:yyyyMMdd}-{RandomNumberGenerator.GetString(NumberAlphabet, 5)}"),
            StartDate = start,
            EndDate = end,
            TotalHours = hours,
            TotalDays = HrPay.Round(hours / await DailyHoursAsync(employeeId, cancellationToken).ConfigureAwait(false)),
            Reason = Protect(request.Reason.Or(fallback: null)),
            MedicalCertificateRef = Protect(request.MedicalCertificateRef.Or(fallback: null)),
        };
        await book.AppendAsync("HR_LEAVE_REQUESTED", leave, cancellationToken).ConfigureAwait(false);
        if (!type.RequiresApproval)
        {
            book.Approve(leave, balance, currentUser.UserId);
            await book.AppendAsync("HR_LEAVE_APPROVED", leave, cancellationToken).ConfigureAwait(false);
        }

        if (opened)
        {
            await balances.AddAsync(balance, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            book.Touch(balance);
        }

        await requests.AddAsync(leave, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await views.ViewAsync(leave, cancellationToken).ConfigureAwait(false);
    }

    private async Task<decimal> DailyHoursAsync(Guid employeeId, CancellationToken cancellationToken)
    {
        var active = (await contracts.ListAsync(x => x.EmployeeId == employeeId && x.IsActive, cancellationToken).ConfigureAwait(false))
            .OrderByDescending(x => x.StartDate)
            .FirstOrDefault();
        return active is { WeeklyHours: > 0 } ? active.WeeklyHours / 5m : DefaultDailyHours;
    }

    private string? Protect(string? value) => string.IsNullOrWhiteSpace(value) ? null : protector.Protect(value);
}
