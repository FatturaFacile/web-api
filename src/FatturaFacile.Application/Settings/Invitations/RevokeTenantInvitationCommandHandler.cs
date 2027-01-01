// <copyright file="RevokeTenantInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Handles <see cref="RevokeTenantInvitationCommand"/>.
/// </summary>
/// <param name="invitations">The invitations.</param>
/// <param name="audit">The security audit.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeTenantInvitationCommandHandler(
    IRepository<TenantInvitation> invitations,
    ISecurityAuditWriter audit,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeTenantInvitationCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(RevokeTenantInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(RevokeTenantInvitationCommand command, CancellationToken cancellationToken)
    {
        var invitation = await invitations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (invitation is null || invitation.TenantId != tenantProvider.TenantId)
        {
            throw EntityNotFoundException.For(nameof(TenantInvitation), command.Id.ToString());
        }

        if (string.Equals(invitation.Status, TenantInvitation.Accepted, StringComparison.Ordinal))
        {
            throw new ConflictException(MemberProblems.InvitationClosed, "The invitation was already accepted; remove the member instead.");
        }

        if (!string.Equals(invitation.Status, TenantInvitation.Revoked, StringComparison.Ordinal))
        {
            invitation.Revoke(clock.UtcNow);
            invitations.Update(invitation);
            await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.InvitationRevoked }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return command.Id;
    }
}
