// <copyright file="SetMemberSuspensionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="SetMemberSuspensionCommand"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="audit">The security audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetMemberSuspensionCommandHandler(
    MemberAdministration administration,
    IRepository<TenantMembership> memberships,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<SetMemberSuspensionCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(SetMemberSuspensionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(SetMemberSuspensionCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
        var membership = actor.RequireChangeable(command.UserId);
        if (membership.IsSuspended == command.Suspended)
        {
            return command.UserId;
        }

        if (command.Suspended)
        {
            if (membership.IsOwner)
            {
                OwnerGuard.EnsureAnotherOwner(actor.Members, command.UserId);
            }

            membership.Suspend(clock.UtcNow);
        }
        else
        {
            await administration.EnsureRoomAsync(actor.TenantId, "users", cancellationToken).ConfigureAwait(false);
            membership.Reactivate();
        }

        memberships.Update(membership);
        var eventType = command.Suspended ? SecurityAuditEvents.MemberSuspended : SecurityAuditEvents.MemberReactivated;
        await audit.RecordAsync(new SecurityAuditRecord { EventType = eventType, SubjectUserId = command.UserId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return command.UserId;
    }
}
