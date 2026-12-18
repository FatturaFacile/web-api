// <copyright file="ListPendingApprovalsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.LeaveManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Handles <see cref="ListPendingApprovalsQuery"/>.</summary>
/// <param name="steps">The request steps.</param>
/// <param name="authority">The approval authority.</param>
/// <param name="actors">The actors.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPendingApprovalsQueryHandler(IRepository<LmRequestApprovalStep> steps, LmApprovalAuthority authority, LmActors actors, IMapper mapper)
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
        var current = open.GroupBy(x => x.LeaveRequestId).Select(g => g.OrderBy(x => x.StepOrder).First()).OrderBy(x => x.StepOrder).ThenBy(x => x.Id);
        List<LmApprovalStepDto> mine = [];
        foreach (var step in current)
        {
            if ((await authority.AuthoriseAsync(step, me, role, cancellationToken).ConfigureAwait(false)).Allowed)
            {
                mine.Add(mapper.Map<LmApprovalStepDto>(step));
            }
        }

        return mine;
    }
}
