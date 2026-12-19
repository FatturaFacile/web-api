// <copyright file="LmApprovalDesk.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Decides the open step of the approval chain of a request: only the approver of the step or a substitute with an active delegation may
/// decide, nobody decides the own request, a rejection ends the request and the final approval moves the balance. The caller saves the unit of work.
/// </summary>
/// <param name="steps">The approval steps.</param>
/// <param name="employees">The employees.</param>
/// <param name="authority">The approval authority.</param>
/// <param name="actors">The actors.</param>
/// <param name="book">The request book.</param>
/// <param name="secrets">The protector of the sensitive fields.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S4457:Parameter validation in \"async\"/\"await\" methods should be done in non-async methods", Justification = "Awaited inline.")]
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class LmApprovalDesk(
    IRepository<LmRequestApprovalStep> steps,
    IRepository<Employee> employees,
    LmApprovalAuthority authority,
    LmActors actors,
    LmRequestBook book,
    LmSecrets secrets,
    IAuditLedger audit,
    TimeProvider clock)
{
    private const string ModuleCode = "MODULE_76_LEAVE";

    /// <summary>Tells whether the request has an approval chain.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>True when the request has approval steps.</returns>
    public Task<bool> HasStepsAsync(LmLeaveRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return steps.AnyAsync(x => x.LeaveRequestId == request.Id, cancellationToken);
    }

    /// <summary>Approves or rejects the open step of the request.</summary>
    /// <param name="request">The request.</param>
    /// <param name="userId">The user who decides.</param>
    /// <param name="approve">True to approve, false to reject.</param>
    /// <param name="comment">The comment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">The request is decided, a workflow decides it, or it has no open step.</exception>
    /// <exception cref="Domain.Exceptions.ForbiddenAccessException">The user is the employee of the request or not the approver of the open step.</exception>
    public async Task DecideAsync(LmLeaveRequest request, Guid userId, bool approve, string? comment, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        LmRequestBook.EnsureDecidable(request, approve ? "approve" : "reject");
        var all = (await steps.ListAsync(x => x.LeaveRequestId == request.Id, cancellationToken).ConfigureAwait(false)).OrderBy(x => x.StepOrder).ToList();
        var step = all.Find(x => string.Equals(x.Decision, LmApprovalDecisions.Pending, StringComparison.Ordinal)) ?? throw LmErrors.NoOpenApprovalStep();
        if (await employees.AnyAsync(x => x.Id == request.EmployeeId && x.UserId == userId, cancellationToken).ConfigureAwait(false))
        {
            throw LmErrors.OwnRequestApproval();
        }

        var role = await actors.RoleOfAsync(userId, cancellationToken).ConfigureAwait(false);
        var outcome = await authority.AuthoriseAsync(step, userId, role, cancellationToken).ConfigureAwait(false);
        if (!outcome.Allowed)
        {
            throw LmErrors.NotCurrentApprover();
        }

        step.Decision = approve ? LmApprovalDecisions.Approved : LmApprovalDecisions.Rejected;
        step.DecidedByUserId = userId;
        step.OnBehalfOfUserId = outcome.OnBehalfOfUserId;
        step.Comment = comment;
        step.DecidedAt = clock.GetUtcNow().UtcDateTime;
        steps.Update(step);
        await AppendAsync(step, userId, outcome.OnBehalfOfUserId, cancellationToken).ConfigureAwait(false);

        if (!approve)
        {
            foreach (var other in all.Where(x => x.Id != step.Id && string.Equals(x.Decision, LmApprovalDecisions.Pending, StringComparison.Ordinal)))
            {
                other.Decision = LmApprovalDecisions.Skipped;
                steps.Update(other);
            }

            await book.RejectAsync(request, secrets.Protect(comment ?? "Rejected")!, cancellationToken).ConfigureAwait(false);
            return;
        }

        if (all.Exists(x => x.Id != step.Id && string.Equals(x.Decision, LmApprovalDecisions.Pending, StringComparison.Ordinal)))
        {
            request.Status = LmRequestStatuses.InApproval;
            return;
        }

        await book.ApproveAsync(request, userId, cancellationToken).ConfigureAwait(false);
    }

    private Task AppendAsync(LmRequestApprovalStep step, Guid userId, Guid? onBehalfOf, CancellationToken cancellationToken)
    {
        var details = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["step_order"] = step.StepOrder,
            ["decision"] = step.Decision,
            ["decided_by_user_id"] = userId,
            ["on_behalf_of_user_id"] = onBehalfOf,
        };
        return audit.AppendAsync(new AppendAuditEntry(ModuleCode, "LM_LEAVE_APPROVAL_STEP_DECIDED", nameof(LmRequestApprovalStep), step.Id.ToString("D"), After: details), cancellationToken);
    }
}
