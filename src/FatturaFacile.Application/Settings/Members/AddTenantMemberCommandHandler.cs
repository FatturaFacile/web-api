// <copyright file="AddTenantMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="AddTenantMemberCommand"/>.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="adoption">Gives a tenantless account its first company.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="segregation">The segregation of duties review.</param>
/// <param name="audit">The security audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddTenantMemberCommandHandler(
    MemberAdministration administration,
    IAccountGateway accounts,
    IInvitationAccountGateway adoption,
    IRepository<TenantMembership> memberships,
    GovernanceSod segregation,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<AddTenantMemberCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(AddTenantMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(AddTenantMemberCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
        var role = command.Role ?? TenantRoles.Member;
        actor.EnsureMayGrant(role);
        var account = await accounts.FindByEmailAsync(command.Email!.Trim(), cancellationToken).ConfigureAwait(false)
            ?? throw RequestValidationException.ForField("email", "No registered user has this email address.");
        if (actor.Members.Any(m => m.UserId == account.Id))
        {
            throw new ConflictException(MemberProblems.AlreadyMember, "This user already belongs to the company.");
        }

        await administration.EnsureRoomAsync(actor.TenantId, "email", cancellationToken).ConfigureAwait(false);
        var permissions = await administration.ApplyLevelsAsync([], command.Modules, cancellationToken).ConfigureAwait(false);
        await segregation.ReviewAssignmentAsync(actor.TenantId, account.Id, role, [.. permissions], cancellationToken).ConfigureAwait(false);
        await adoption.AdoptTenantIfNoneAsync(account.Id, actor.TenantId, cancellationToken).ConfigureAwait(false);
        var membership = new TenantMembership(actor.TenantId, account.Id, role);
        membership.ReplacePermissions(permissions);
        await memberships.AddAsync(membership, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.MemberAdded, SubjectUserId = account.Id, Reason = role }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return account.Id;
    }
}
