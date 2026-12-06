// <copyright file="CreateDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Delegations;

/// <summary>
/// Handles <see cref="CreateDelegationCommand"/>: both parties must be active members of the tenant (422), the
/// modules must exist (422) and only an owner or administrator can delegate on behalf of somebody else (403).
/// </summary>
/// <param name="delegations">The delegation repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="modules">The module permission catalog.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateDelegationCommandHandler(
    IRepository<AccessDelegation> delegations,
    IRepository<TenantMembership> memberships,
    IRepository<ModulePermission> modules,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    DelegationAssembler assembler,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateDelegationCommand, DelegationDto>
{
    private static readonly string[] AdministratorRoles = [TenantRoles.Owner, TenantRoles.Admin];

    /// <inheritdoc/>
    public Task<DelegationDto> Handle(CreateDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DelegationDto> HandleCoreAsync(CreateDelegationCommand command, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var actorId = currentUser.UserId ?? throw new UnauthenticatedException();
        var delegatorId = command.DelegatorId ?? actorId;
        var members = await memberships.ListAsync(m => m.TenantId == tenantId && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false);
        if (delegatorId != actorId && !members.Any(m => m.UserId == actorId && AdministratorRoles.Contains(m.Role, StringComparer.Ordinal)))
        {
            throw new ForbiddenAccessException();
        }

        var delegator = members.FirstOrDefault(m => m.UserId == delegatorId)
            ?? throw RequestValidationException.ForField("delegator_id", "The selected delegator is not an active member of the tenant.");
        if (!members.Any(m => m.UserId == command.DelegateId))
        {
            throw RequestValidationException.ForField("delegate_id", "The selected delegate is not an active member of the tenant.");
        }

        var requested = command.Modules ?? [];
        var known = (await modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(m => m.Module).ToHashSet(StringComparer.Ordinal);
        for (var i = 0; i < requested.Count; i++)
        {
            if (!known.Contains(requested[i].Trim().ToLowerInvariant()))
            {
                throw RequestValidationException.ForField(string.Create(CultureInfo.InvariantCulture, $"modules.{i}"), "The selected module is invalid.");
            }
        }

        var delegation = new AccessDelegation(delegatorId, command.DelegateId!.Value, delegator.Role, command.StartsAt!.Value, command.EndsAt!.Value);
        delegation.LimitTo(requested);
        delegation.Justify(command.Reason);
        await delegations.AddAsync(delegation, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.DelegationCreated, SubjectUserId = command.DelegateId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.AssembleAsync([delegation], cancellationToken).ConfigureAwait(false))[0];
    }
}
