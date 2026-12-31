// <copyright file="ListWorkflowDelegationsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Handles <see cref="ListWorkflowDelegationsQuery"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="caller">The caller.</param>
/// <param name="people">The member names.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListWorkflowDelegationsQueryHandler(
    IRepository<WorkflowDelegation> delegations,
    WorkflowCaller caller,
    IWorkflowPeopleDirectory people,
    IGridQuery grid,
    IMapper mapper)
    : IRequestHandler<ListWorkflowDelegationsQuery, GridResult<WorkflowDelegationDto>>
{
    private static readonly GridColumnMap<WorkflowDelegation> _columns = new GridColumnMap<WorkflowDelegation>()
        .Add("id", d => d.Id)
        .Add("delegator_user_id", d => d.DelegatorUserId)
        .Add("delegate_user_id", d => d.DelegateUserId)
        .Add("scope", d => d.Scope)
        .Add("starts_at", d => d.StartsAt)
        .Add("ends_at", d => d.EndsAt)
        .Add("reason", d => d.Reason)
        .Add("is_active", d => d.IsActive)
        .Add("state", d => d.IsActive ? "active" : "expired")
        .Add("created_at", d => d.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<WorkflowDelegationDto>> Handle(ListWorkflowDelegationsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<WorkflowDelegationDto>> HandleCoreAsync(ListWorkflowDelegationsQuery request, CancellationToken cancellationToken)
    {
        var me = caller.UserId;
        var ordered = delegations.Query()
            .Where(d => d.DelegatorUserId == me || d.DelegateUserId == me)
            .OrderByDescending(d => d.StartsAt)
            .ThenByDescending(d => d.Id);
        var result = await grid.ExecuteAsync(ordered, _columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WorkflowDelegationDto>(values);
        }

        var found = result.Page!;
        var names = await people.NamesAsync(
            [.. found.Items.SelectMany(d => new[] { d.DelegatorUserId, d.DelegateUserId }).Distinct()],
            cancellationToken).ConfigureAwait(false);
        List<WorkflowDelegationDto> items =
        [
            .. found.Items.Select(d => mapper.Map<WorkflowDelegationDto>(d) with
            {
                DelegatorUserName = names.GetValueOrDefault(d.DelegatorUserId),
                DelegateUserName = names.GetValueOrDefault(d.DelegateUserId),
            }),
        ];
        return GridResult.FromPage(new GridPagedResult<WorkflowDelegationDto>(items, found.Total, found.CurrentPage, found.PerPage));
    }
}
