// <copyright file="UpdateTenantMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="UpdateTenantMemberCommand"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="segregation">The segregation of duties review.</param>
/// <param name="audit">The security audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTenantMemberCommandHandler(
    MemberAdministration administration,
    IRepository<TenantMembership> memberships,
    GovernanceSod segregation,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTenantMemberCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(UpdateTenantMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(UpdateTenantMemberCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
        var membership = actor.RequireChangeable(command.UserId);
        var role = command.Role ?? membership.Role;
        actor.EnsureMayGrant(role);
        if (membership.IsOwner && !string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal))
        {
            OwnerGuard.EnsureAnotherOwner(actor.Members, command.UserId);
        }

        var permissions = await administration.ApplyLevelsAsync(membership.Permissions, command.Modules, cancellationToken).ConfigureAwait(false);
        await segregation.ReviewAssignmentAsync(actor.TenantId, command.UserId, role, [.. permissions], cancellationToken).ConfigureAwait(false);
        membership.ChangeRole(role);
        membership.ReplacePermissions(permissions);
        memberships.Update(membership);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.MemberUpdated, SubjectUserId = command.UserId, Reason = role }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return command.UserId;
    }
}
