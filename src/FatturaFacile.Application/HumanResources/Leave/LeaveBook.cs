// <copyright file="LeaveBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>Moves the hours of the balances along the life of a request; the caller saves the unit of work.</summary>
/// <param name="balances">The balances.</param>
/// <param name="requests">The requests.</param>
/// <param name="audit">The audit.</param>
/// <param name="clock">The clock.</param>
public sealed class LeaveBook(IRepository<LeaveBalance> balances, IRepository<LeaveRequest> requests, HrAudit audit, TimeProvider clock)
{
    /// <summary>Checks that a request can still be approved or rejected.</summary>
    /// <param name="request">The request.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The request is decided or a workflow decides it.</exception>
    public static void EnsureDecidable(LeaveRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!string.Equals(request.Status, LeaveRequestStatuses.Pending, StringComparison.Ordinal))
        {
            throw HrErrors.LeaveNotDecidable(request.Status);
        }

        if (request.IsLocked)
        {
            throw HrErrors.LeaveDecidedByWorkflow();
        }
    }

    /// <summary>Finds a request.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored request.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No request has this identifier.</exception>
    public async Task<LeaveRequest> RequestAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.LeaveRequestNotFound();

    /// <summary>Turns the reserved hours into used hours and marks the request approved.</summary>
    /// <param name="request">The pending request.</param>
    /// <param name="balance">Its balance.</param>
    /// <param name="approverId">The user who approves.</param>
    public void Approve(LeaveRequest request, LeaveBalance balance, Guid? approverId)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(balance);
        balance.PendingHours = Math.Max(0m, balance.PendingHours - request.TotalHours);
        balance.UsedHours += request.TotalHours;
        request.Status = LeaveRequestStatuses.Approved;
        request.IsLocked = false;
        request.ApprovedByUserId = approverId;
        request.ApprovedAt = clock.GetUtcNow().UtcDateTime;
    }

    /// <summary>The balance the request draws from.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance, or null.</returns>
    public Task<LeaveBalance?> BalanceAsync(LeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return BalanceAsync(request.EmployeeId, request.LeaveTypeId, request.StartDate.Year, cancellationToken);
    }

    /// <summary>The balance of an employee, leave type and year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="leaveTypeId">The leave type.</param>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The balance, or null.</returns>
    public async Task<LeaveBalance?> BalanceAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken) =>
        (await balances.ListAsync(x => x.EmployeeId == employeeId && x.LeaveTypeId == leaveTypeId && x.FiscalYear == year, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault();

    /// <summary>Returns the hours of a request to the available balance.</summary>
    /// <param name="request">The request.</param>
    /// <param name="used">Whether the hours were used rather than reserved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task ReleaseAsync(LeaveRequest request, bool used, CancellationToken cancellationToken)
    {
        var balance = await BalanceAsync(request, cancellationToken).ConfigureAwait(false);
        if (balance is null)
        {
            return;
        }

        if (used)
        {
            balance.UsedHours = Math.Max(0m, balance.UsedHours - request.TotalHours);
        }
        else
        {
            balance.PendingHours = Math.Max(0m, balance.PendingHours - request.TotalHours);
        }

        balance.AvailableHours += request.TotalHours;
        Touch(balance);
    }

    /// <summary>Marks a stored balance as changed; its version is raised when it is saved.</summary>
    /// <param name="balance">The balance.</param>
    public void Touch(LeaveBalance balance)
    {
        ArgumentNullException.ThrowIfNull(balance);
        balances.Update(balance);
    }

    /// <summary>Records a step of a request in the audit ledger, without reason or certificate.</summary>
    /// <param name="action">The action.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, LeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["request_number"] = request.RequestNumber,
            ["employee_id"] = request.EmployeeId,
            ["leave_type_id"] = request.LeaveTypeId,
            ["total_hours"] = request.TotalHours,
            ["status"] = request.Status,
        };
        return audit.AppendAsync(action, nameof(LeaveRequest), request.Id, details, cancellationToken);
    }
}
