// <copyright file="RemoveTenantMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="RemoveTenantMemberCommand"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="audit">The security audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveTenantMemberCommandHandler(
    MemberAdministration administration,
    IRepository<TenantMembership> memberships,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RemoveTenantMemberCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(RemoveTenantMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(RemoveTenantMemberCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
        var membership = actor.RequireChangeable(command.UserId);
        if (membership.IsOwner)
        {
            OwnerGuard.EnsureAnotherOwner(actor.Members, command.UserId);
        }

        memberships.Remove(membership);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.MemberRemoved, SubjectUserId = command.UserId, Reason = membership.Role }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return command.UserId;
    }
}
