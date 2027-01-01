// <copyright file="CreateTenantInvitationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Invitations;

/// <summary>
/// Handles <see cref="CreateTenantInvitationCommand"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="invitations">The invitations.</param>
/// <param name="desk">The invitation desk.</param>
/// <param name="audit">The security audit.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTenantInvitationCommandHandler(
    MemberAdministration administration,
    IAccountGateway accounts,
    IRepository<TenantInvitation> invitations,
    TenantInvitationDesk desk,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateTenantInvitationCommand, TenantInvitationDto>
{
    /// <inheritdoc />
    public Task<TenantInvitationDto> Handle(CreateTenantInvitationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TenantInvitationDto> HandleCoreAsync(CreateTenantInvitationCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
#pragma warning disable CA1308 // Addresses are stored in lower case.
        var email = command.Email!.Trim().ToLowerInvariant();
#pragma warning restore CA1308
        var account = await accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false);
        if (actor.Members.Any(m => m.UserId == account?.Id))
        {
            throw new ConflictException(MemberProblems.AlreadyMember, "This user already belongs to the company.");
        }

        var rows = await invitations.ListAsync(i => i.TenantId == actor.TenantId && i.Email == email && i.Status == TenantInvitation.Pending, cancellationToken).ConfigureAwait(false);
        var existing = rows.Count > 0 ? rows[0] : null;
        if (existing is null || !existing.CanBeAccepted(clock.UtcNow))
        {
            await administration.EnsureRoomAsync(actor.TenantId, "email", cancellationToken).ConfigureAwait(false);
        }

        var permissions = await administration.ApplyLevelsAsync([], command.Modules, cancellationToken).ConfigureAwait(false);
        var role = command.Role ?? TenantRoles.Member;
        var token = OpaqueToken.Generate();
        var expiresAt = clock.UtcNow.AddDays(TenantInvitationDesk.ValidDays);
        var invitation = existing ?? new TenantInvitation(email, role, OpaqueToken.Hash(token), expiresAt);
        invitation.Renew(role, OpaqueToken.Hash(token), expiresAt);
        invitation.Describe(actor.UserId, permissions);
        invitation.MarkSent(clock.UtcNow);
        if (existing is null)
        {
            invitation.AssignTenant(actor.TenantId);
            await invitations.AddAsync(invitation, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            invitations.Update(invitation);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.InvitationSent, Reason = role }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await desk.SendAsync(invitation, token, cancellationToken).ConfigureAwait(false);
        return await desk.DescribeAsync(invitation, cancellationToken).ConfigureAwait(false);
    }
}
