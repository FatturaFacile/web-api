// <copyright file="UnlockMemberCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Settings.Members;

/// <summary>
/// Handles <see cref="UnlockMemberCommand"/>; only owners and administrators may unlock.
/// </summary>
/// <param name="administration">The shared membership rules.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="audit">The security audit.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UnlockMemberCommandHandler(
    MemberAdministration administration,
    IAccountGateway accounts,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UnlockMemberCommand, Guid>
{
    /// <inheritdoc />
    public Task<Guid> Handle(UnlockMemberCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Guid> HandleCoreAsync(UnlockMemberCommand command, CancellationToken cancellationToken)
    {
        var actor = await administration.ActorAsync(cancellationToken).ConfigureAwait(false);
        var administrator = actor.Members.Any(m => m.UserId == actor.UserId && !m.IsSuspended && (m.IsOwner || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)));
        if (!administrator)
        {
            throw new ForbiddenAccessException();
        }

        if (!actor.Members.Any(m => m.UserId == command.UserId))
        {
            throw new EntityNotFoundException(MemberProblems.MemberNotFound, "The user is not a member of this company.", parameters: null);
        }

        await accounts.UnlockAsync(command.UserId, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.MemberUnlocked, SubjectUserId = command.UserId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return command.UserId;
    }
}
