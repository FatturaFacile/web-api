// <copyright file="CreateWorkflowDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Handles <see cref="CreateWorkflowDelegationCommand"/>.</summary>
/// <param name="delegations">The delegations.</param>
/// <param name="caller">The caller.</param>
/// <param name="people">The members.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateWorkflowDelegationCommandHandler(
    IRepository<WorkflowDelegation> delegations,
    WorkflowCaller caller,
    IWorkflowPeopleDirectory people,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateWorkflowDelegationCommand, WorkflowDelegationDto>
{
    /// <inheritdoc/>
    public Task<WorkflowDelegationDto> Handle(CreateWorkflowDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowDelegationDto> HandleCoreAsync(CreateWorkflowDelegationCommand request, CancellationToken cancellationToken)
    {
        var me = caller.UserId;
        var delegateUser = request.DelegateUserId.Value!.Value;
        var starts = request.StartsAt.Value!.Value;
        var ends = request.EndsAt.Value!.Value;
        var scope = request.Scope.Value!;
        var now = clock.UtcNow;
        if (ends <= now)
        {
            throw RequestValidationException.ForField("ends_at", "The ends at field must be a date after now.");
        }

        if (delegateUser == me)
        {
            throw WorkflowErrors.DelegationToSelf();
        }

        if (await people.RoleOfAsync(delegateUser, cancellationToken).ConfigureAwait(false) is null)
        {
            throw RequestValidationException.ForField("delegate_user_id", "The selected delegate user id is invalid.");
        }

        var open = await delegations.ListAsync(d => d.IsActive && d.EndsAt >= now, cancellationToken).ConfigureAwait(false);
        if (open.Any(d => d.DelegatorUserId == delegateUser && d.DelegateUserId == me))
        {
            throw WorkflowErrors.CircularDelegation();
        }

        if (WorkflowDelegationGraph.ClosesLoop(open, me, delegateUser))
        {
            throw WorkflowErrors.DelegationCycle();
        }

        // One out-of-office window at a time per scope; a delegation of everything overlaps any other.
        var everything = string.Equals(scope, WorkflowDelegationScopes.Everything, StringComparison.Ordinal);
        bool SameScope(string other) =>
            everything
            || string.Equals(other, scope, StringComparison.Ordinal)
            || string.Equals(other, WorkflowDelegationScopes.Everything, StringComparison.Ordinal);
        if (open.Any(d => d.DelegatorUserId == me && d.StartsAt < ends && d.EndsAt > starts && SameScope(d.Scope)))
        {
            throw WorkflowErrors.DelegationOverlap();
        }

        var delegation = new WorkflowDelegation
        {
            DelegatorUserId = me,
            DelegateUserId = delegateUser,
            Scope = scope,
            StartsAt = starts,
            EndsAt = ends,
            Reason = request.Reason.Value,
            DocumentTypesJson = JsonSerializer.Serialize(request.DocumentTypes.Value ?? []),
            AmountCap = request.AmountCap.Value,
        };
        delegation.AssignTenant(caller.TenantId);
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var names = await people.NamesAsync([me, delegateUser], cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkflowDelegationDto>(delegation) with
        {
            DelegatorUserName = names.GetValueOrDefault(me),
            DelegateUserName = names.GetValueOrDefault(delegateUser),
        };
    }
}
