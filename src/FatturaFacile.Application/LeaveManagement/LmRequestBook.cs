// <copyright file="LmRequestBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Moves a leave request through its life and its balance along with it: the amount is reserved as pending on the ledger when the
/// request is submitted, becomes planned (or taken) on approval, and is released on rejection or cancellation. The caller saves the unit of work.
/// </summary>
/// <param name="requests">The leave requests.</param>
/// <param name="ledgers">The ledgers.</param>
/// <param name="policies">The policies.</param>
/// <param name="steps">The approval steps of the requests.</param>
/// <param name="chains">The approval chains.</param>
/// <param name="chainSteps">The steps of the chains.</param>
/// <param name="employees">The employees.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class LmRequestBook(
    IRepository<LmLeaveRequest> requests,
    IRepository<LmAccrualLedger> ledgers,
    IRepository<LmEntitlementPolicy> policies,
    IRepository<LmRequestApprovalStep> steps,
    IRepository<LmApprovalChain> chains,
    IRepository<LmApprovalChainStep> chainSteps,
    IRepository<Employee> employees,
    IAuditLedger audit,
    TimeProvider clock)
{
    private const string ModuleCode = "MODULE_76_LEAVE";

    /// <summary>Checks that a request still waits for a decision and no workflow decides it.</summary>
    /// <param name="request">The request.</param>
    /// <param name="action">The action asked for.</param>
    /// <exception cref="Domain.Exceptions.ConflictException">The request is decided, or a workflow decides it.</exception>
    public static void EnsureDecidable(LmLeaveRequest request, string action)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!LmRequestStatuses.Pending.Contains(request.Status, StringComparer.Ordinal))
        {
            throw LmErrors.InvalidStateTransition(request.Status, action);
        }

        if (request.IsLocked)
        {
            throw LmErrors.LockedByWorkflow();
        }
    }

    /// <summary>Gets the day of the clock.</summary>
    /// <returns>Today, in UTC.</returns>
    public DateOnly Today() => DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);

    /// <summary>Finds a request of the company.</summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No request has this identifier.</exception>
    public async Task<LmLeaveRequest> RequestAsync(Guid id, CancellationToken cancellationToken) =>
        await requests.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw LmErrors.RequestNotFound();

    /// <summary>Checks that the employee has no pending or approved request on some of the days.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="start">The first day.</param>
    /// <param name="end">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">Another request covers some of the days.</exception>
    public async Task EnsureNoOverlapAsync(Guid employeeId, DateOnly start, DateOnly end, CancellationToken cancellationToken)
    {
        string[] occupying = [.. LmRequestStatuses.Active];
        if (await requests.AnyAsync(x => x.EmployeeId == employeeId && occupying.Contains(x.Status) && x.StartDate <= end && x.EndDate >= start, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.Overlap(LmDates.Text(start), LmDates.Text(end));
        }
    }

    /// <summary>Finds the policy a request follows: the one named, else the active policy of the country and leave type (the first by code).</summary>
    /// <param name="policyId">The policy named by the caller, or null.</param>
    /// <param name="country">The country.</param>
    /// <param name="leaveType">The leave type code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy, or null when there is none.</returns>
    public async Task<LmEntitlementPolicy?> ResolvePolicyAsync(Guid? policyId, string country, string leaveType, CancellationToken cancellationToken)
    {
        return policyId is { } id
            ? await policies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : (await policies.ListAsync(x => x.IsActive && x.Country == country && x.LeaveType == leaveType, cancellationToken).ConfigureAwait(false))
                .OrderBy(x => x.Code, StringComparer.Ordinal)
                .FirstOrDefault();
    }

    /// <summary>
    /// Reserves an amount on the ledger of the employee for the year of a request, opening the ledger when the employee has none, after
    /// checking that the balance covers it.
    /// </summary>
    /// <param name="employee">The employee.</param>
    /// <param name="policy">The policy of the leave type.</param>
    /// <param name="year">The fiscal year.</param>
    /// <param name="amount">The amount, in days or hours as the ledger counts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The balance does not cover the amount.</exception>
    public async Task<LmAccrualLedger> ReserveAsync(Employee employee, LmEntitlementPolicy policy, int year, decimal amount, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(policy);
        var known = await ledgers.ListAsync(
            x => x.EmployeeId == employee.Id && (x.FiscalYear == year || x.FiscalYear == year - 1) && x.LeaveType == policy.LeaveType,
            cancellationToken).ConfigureAwait(false);
        var ledger = known.FirstOrDefault(x => x.FiscalYear == year);
        var opened = ledger is null;
        ledger ??= LmAccrualRules.OpenLedger(employee, policy, year, known, Today());
        ledger.EnsureIdentity();
        var available = LmAccrualRules.Available(ledger);
        if (available < amount)
        {
            throw LmErrors.InsufficientBalance(Text(available), Text(amount));
        }

        ledger.PendingApprovalAmount = LmDecimal.Round2(ledger.PendingApprovalAmount + amount);
        LmAccrualRules.Refresh(ledger, policy, Today());
        if (opened)
        {
            await ledgers.AddAsync(ledger, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            ledgers.Update(ledger);
        }

        return ledger;
    }

    /// <summary>Copies the steps of the approval chain that covers the request onto it; a request without a chain keeps the single-step flow.</summary>
    /// <param name="request">The request, already stored or added.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the request got steps.</returns>
    public async Task<bool> InitialiseChainAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var chain = (await chains.ListAsync(
            x => x.IsActive && x.LeaveType == request.LeaveType && (x.Country == null || x.Country == request.Country),
            cancellationToken).ConfigureAwait(false))
            .OrderBy(x => x.Country is null ? 1 : 0)
            .ThenBy(x => x.Id)
            .FirstOrDefault();
        if (chain is null)
        {
            return false;
        }

        var chainId = chain.Id;
        var template = (await chainSteps.ListAsync(x => x.ChainId == chainId, cancellationToken).ConfigureAwait(false)).OrderBy(x => x.StepOrder).ToList();
        if (template.Count == 0)
        {
            return false;
        }

        Guid? managerUserId = null;
        if (template.Exists(x => string.Equals(x.ApproverKind, LmApproverKinds.LineManager, StringComparison.Ordinal)))
        {
            var employee = await employees.GetByIdAsync(request.EmployeeId, cancellationToken).ConfigureAwait(false);
            if (employee?.ManagerId is { } managerId)
            {
                managerUserId = (await employees.GetByIdAsync(managerId, cancellationToken).ConfigureAwait(false))?.UserId;
            }
        }

        foreach (var step in template)
        {
            await steps.AddAsync(
                new LmRequestApprovalStep
                {
                    LeaveRequestId = request.Id,
                    StepOrder = step.StepOrder,
                    Label = step.Label,
                    ApproverKind = step.ApproverKind,
                    ApproverRole = string.Equals(step.ApproverKind, LmApproverKinds.Role, StringComparison.Ordinal) ? step.ApproverRole : null,
                    ApproverUserId = step.ApproverKind switch
                    {
                        LmApproverKinds.LineManager => managerUserId,
                        LmApproverKinds.User => step.ApproverUserId,
                        _ => null,
                    },
                },
                cancellationToken).ConfigureAwait(false);
        }

        return true;
    }

    /// <summary>Approves a request: the reserved amount becomes planned (a request that starts after today) or taken.</summary>
    /// <param name="request">The request.</param>
    /// <param name="approverId">The user who approves.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The request is not waiting for a decision, or a workflow decides it.</exception>
    public async Task ApproveAsync(LmLeaveRequest request, Guid? approverId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.Equals(request.Status, LmRequestStatuses.Approved, StringComparison.Ordinal))
        {
            return;
        }

        EnsureDecidable(request, "approve");
        if (await LedgerOfAsync(request, cancellationToken).ConfigureAwait(false) is { } held)
        {
            var amount = LmRequestRules.LedgerAmount(request);
            held.Ledger.PendingApprovalAmount = LmDecimal.Round2(Math.Max(0m, held.Ledger.PendingApprovalAmount - amount));
            if (request.StartDate > Today())
            {
                held.Ledger.PlannedApprovedFuture = LmDecimal.Round2(held.Ledger.PlannedApprovedFuture + amount);
            }
            else
            {
                held.Ledger.TakenYtd = LmDecimal.Round2(held.Ledger.TakenYtd + amount);
            }

            LmAccrualRules.Refresh(held.Ledger, held.Policy, Today());
            ledgers.Update(held.Ledger);
        }

        request.Status = LmRequestStatuses.Approved;
        request.IsLocked = false;
        request.ApprovedByUserId = approverId;
        request.ApprovedAt = clock.GetUtcNow().UtcDateTime;
        requests.Update(request);
        await AppendAsync("LM_LEAVE_REQUEST_APPROVED", request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Rejects a request and releases the reserved amount.</summary>
    /// <param name="request">The request.</param>
    /// <param name="protectedReason">The reason as stored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The request is not waiting for a decision, or a workflow decides it.</exception>
    public async Task RejectAsync(LmLeaveRequest request, string protectedReason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (string.Equals(request.Status, LmRequestStatuses.Rejected, StringComparison.Ordinal))
        {
            return;
        }

        EnsureDecidable(request, "reject");
        await ReleasePendingAsync(request, cancellationToken).ConfigureAwait(false);
        request.Status = LmRequestStatuses.Rejected;
        request.IsLocked = false;
        request.RejectionReason = protectedReason;
        requests.Update(request);
        await AppendAsync("LM_LEAVE_REQUEST_REJECTED", request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Cancels a request that waits for a decision, or an approved request that starts after today, and releases its amount.
    /// </summary>
    /// <param name="request">The request.</param>
    /// <param name="protectedReason">The reason as stored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The request cannot be cancelled any more.</exception>
    public async Task CancelAsync(LmLeaveRequest request, string protectedReason, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (LmRequestStatuses.Pending.Contains(request.Status, StringComparer.Ordinal))
        {
            await ReleasePendingAsync(request, cancellationToken).ConfigureAwait(false);
        }
        else if (string.Equals(request.Status, LmRequestStatuses.Approved, StringComparison.Ordinal) && request.StartDate > Today())
        {
            await ReleasePlannedAsync(request, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            throw LmErrors.InvalidStateTransition(request.Status, "cancel");
        }

        request.Status = LmRequestStatuses.Cancelled;
        request.IsLocked = false;
        request.RejectionReason = protectedReason;
        requests.Update(request);
        await AppendAsync("LM_LEAVE_REQUEST_CANCELLED", request, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Appends an entry about a request to the audit ledger; it holds no health identifier, note or reason.</summary>
    /// <param name="action">The action.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(string action, LmLeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["request_number"] = request.RequestNumber,
            ["employee_id"] = request.EmployeeId,
            ["country"] = request.Country,
            ["leave_type"] = request.LeaveType,
            ["start_date"] = LmDates.Text(request.StartDate),
            ["end_date"] = LmDates.Text(request.EndDate),
            ["requested_days"] = request.RequestedDays,
            ["requested_hours"] = request.RequestedHours,
            ["status"] = request.Status,
        };
        return audit.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(LmLeaveRequest), request.Id.ToString("D"), After: details), cancellationToken);
    }

    private static string Text(decimal value) => LmDecimal.Round2(value).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture);

    private async Task<(LmAccrualLedger Ledger, LmEntitlementPolicy? Policy)?> LedgerOfAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        if (request.LedgerId is not { } ledgerId || await ledgers.GetByIdAsync(ledgerId, cancellationToken).ConfigureAwait(false) is not { } ledger)
        {
            return null;
        }

        var policy = ledger.PolicyId is { } policyId ? await policies.GetByIdAsync(policyId, cancellationToken).ConfigureAwait(false) : null;
        return (ledger, policy);
    }

    private async Task ReleasePendingAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        if (await LedgerOfAsync(request, cancellationToken).ConfigureAwait(false) is not { } held)
        {
            return;
        }

        held.Ledger.PendingApprovalAmount = LmDecimal.Round2(Math.Max(0m, held.Ledger.PendingApprovalAmount - LmRequestRules.LedgerAmount(request)));
        LmAccrualRules.Refresh(held.Ledger, held.Policy, Today());
        ledgers.Update(held.Ledger);
    }

    private async Task ReleasePlannedAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        if (await LedgerOfAsync(request, cancellationToken).ConfigureAwait(false) is not { } held)
        {
            return;
        }

        var amount = LmRequestRules.LedgerAmount(request);
        var current = held.Ledger.PlannedApprovedFuture;
        held.Ledger.PlannedApprovedFuture = LmDecimal.Round2(Math.Max(0m, current - amount));
        if (current < amount)
        {
            held.Ledger.TakenYtd = LmDecimal.Round2(Math.Max(0m, held.Ledger.TakenYtd - (amount - current)));
        }

        LmAccrualRules.Refresh(held.Ledger, held.Policy, Today());
        ledgers.Update(held.Ledger);
    }
}
