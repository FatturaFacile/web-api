// <copyright file="ResendTenantInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Handles <see cref="ResendTenantInvitationCommand"/>.
/// </summary>
/// <param name="invitations">The invitations.</param>
/// <param name="desk">The invitation desk.</param>
/// <param name="audit">The security audit.</param>
/// <param name="tenantProvider">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResendTenantInvitationCommandHandler(
    IRepository<TenantInvitation> invitations,
    TenantInvitationDesk desk,
    ISecurityAuditWriter audit,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ResendTenantInvitationCommand, TenantInvitationDto>
{
    /// <inheritdoc />
    public Task<TenantInvitationDto> Handle(ResendTenantInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TenantInvitationDto> HandleCoreAsync(ResendTenantInvitationCommand command, CancellationToken cancellationToken)
    {
        var invitation = await invitations.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (invitation is null || invitation.TenantId != tenantProvider.TenantId)
        {
            throw EntityNotFoundException.For(nameof(TenantInvitation), command.Id.ToString());
        }

        if (!string.Equals(invitation.Status, TenantInvitation.Pending, StringComparison.Ordinal))
        {
            throw new ConflictException(MemberProblems.InvitationClosed, "The invitation was already accepted or revoked.");
        }

        var token = OpaqueToken.Generate();
        invitation.Renew(invitation.Role, OpaqueToken.Hash(token), clock.UtcNow.AddDays(TenantInvitationDesk.ValidDays));
        invitation.MarkSent(clock.UtcNow);
        invitations.Update(invitation);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.InvitationResent, Reason = invitation.Role }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await desk.SendAsync(invitation, token, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(invitation, cancellationToken).ConfigureAwait(false);
    }
}
