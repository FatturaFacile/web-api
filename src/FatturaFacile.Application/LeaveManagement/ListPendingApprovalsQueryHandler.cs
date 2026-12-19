// <copyright file="ListPendingApprovalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Handles <see cref="ListPendingApprovalsQuery"/>. A step is listed when it is the open step of a request that still waits for a
/// decision, no workflow locks the request, the request is not the own one, and the user is its approver or a substitute.
/// </summary>
/// <param name="steps">The request steps.</param>
/// <param name="requests">The leave requests.</param>
/// <param name="employees">The employees.</param>
/// <param name="authority">The approval authority.</param>
/// <param name="actors">The actors.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPendingApprovalsQueryHandler(
    IRepository<LmRequestApprovalStep> steps,
    IRepository<LmLeaveRequest> requests,
    IRepository<Employee> employees,
    LmApprovalAuthority authority,
    LmActors actors,
    IMapper mapper)
    : IRequestHandler<ListPendingApprovalsQuery, IReadOnlyList<LmApprovalStepDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LmApprovalStepDto>> Handle(ListPendingApprovalsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<LmApprovalStepDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var me = actors.RequireUserId();
        var role = await actors.RoleOfAsync(me, cancellationToken).ConfigureAwait(false);
        var open = await steps.ListAsync(x => x.Decision == LmApprovalDecisions.Pending, cancellationToken).ConfigureAwait(false);
        var current = open.GroupBy(x => x.LeaveRequestId).Select(g => g.OrderBy(x => x.StepOrder).First()).OrderBy(x => x.StepOrder).ThenBy(x => x.Id).ToList();
        Guid[] requestIds = [.. current.Select(x => x.LeaveRequestId)];
        string[] waiting = [.. LmRequestStatuses.Pending];
        var decidable = (await requests.ListAsync(x => requestIds.Contains(x.Id) && waiting.Contains(x.Status) && !x.IsLocked, cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var own = (await employees.ListAsync(x => x.UserId == me, cancellationToken).ConfigureAwait(false)).Select(x => x.Id).ToHashSet();
        List<LmApprovalStepDto> mine = [];
        foreach (var step in current)
        {
            if (decidable.TryGetValue(step.LeaveRequestId, out var leave)
                && !own.Contains(leave.EmployeeId)
                && (await authority.AuthoriseAsync(step, me, role, cancellationToken).ConfigureAwait(false)).Allowed)
            {
                mine.Add(mapper.Map<LmApprovalStepDto>(step));
            }
        }

        return mine;
    }
}
