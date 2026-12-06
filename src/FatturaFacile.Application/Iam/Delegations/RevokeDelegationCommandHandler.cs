// <copyright file="RevokeDelegationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
/// Handles <see cref="RevokeDelegationCommand"/>: a delegation of another tenant is a 404; only the delegator, an owner
/// or an administrator can revoke it (403).
/// </summary>
/// <param name="delegations">The delegation repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeDelegationCommandHandler(
    IRepository<AccessDelegation> delegations,
    IRepository<TenantMembership> memberships,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeDelegationCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RevokeDelegationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var actorId = currentUser.UserId ?? throw new UnauthenticatedException();
        var delegation = await delegations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(AccessDelegation), id);
        if (delegation.DelegatorId != actorId)
        {
            var own = await memberships.ListAsync(m => m.TenantId == tenantId && m.UserId == actorId, cancellationToken).ConfigureAwait(false);
            if (!own.Any(m => string.Equals(m.Role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(m.Role, TenantRoles.Admin, StringComparison.Ordinal)))
            {
                throw new ForbiddenAccessException();
            }
        }

        delegation.Revoke(clock.UtcNow);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.DelegationRevoked, SubjectUserId = delegation.DelegateId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
