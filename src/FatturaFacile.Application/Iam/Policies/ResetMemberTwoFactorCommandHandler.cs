// <copyright file="ResetMemberTwoFactorCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="ResetMemberTwoFactorCommand"/>: a user who is not a member of the tenant is a 404; the
/// administrator themselves, platform administrators and users who belong to other tenants cannot be reset here (403).
/// </summary>
/// <param name="memberships">The membership repository.</param>
/// <param name="directory">The second factor directory.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="devices">The trusted device repository.</param>
/// <param name="sessions">The session repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ResetMemberTwoFactorCommandHandler(
    IRepository<TenantMembership> memberships,
    IMfaDirectory directory,
    ITwoFactorGateway twoFactor,
    IRepository<TrustedDevice> devices,
    IRepository<UserSession> sessions,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ResetMemberTwoFactorCommand, bool>
{
    /// <summary>
    /// The error code of a member that cannot be reset by the administrator.
    /// </summary>
    public const string NotResettableCode = "two_factor_reset_not_allowed";

    /// <inheritdoc/>
    public Task<bool> Handle(ResetMemberTwoFactorCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.UserId, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid memberId, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var adminId = currentUser.UserId ?? throw new UnauthenticatedException();
        var all = await memberships.ListAsync(m => m.UserId == memberId, cancellationToken).ConfigureAwait(false);
        if (!all.Any(m => m.TenantId == tenantId))
        {
            throw EntityNotFoundException.For(nameof(TenantMembership), memberId);
        }

        var account = (await directory.ListAsync([memberId], cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw EntityNotFoundException.For(nameof(TenantMembership), memberId);
        if (memberId == adminId || account.IsPlatformAdmin || all.Count > 1)
        {
            throw new ForbiddenAccessException(NotResettableCode, "The second factor of this user cannot be reset by a tenant administrator.");
        }

        await twoFactor.DisableAsync(memberId, cancellationToken).ConfigureAwait(false);
        foreach (var device in await devices.ListAsync(d => d.UserId == memberId, cancellationToken).ConfigureAwait(false))
        {
            devices.Remove(device);
        }

        var now = clock.UtcNow;
        foreach (var session in await sessions.ListAsync(s => s.UserId == memberId && s.RevokedAt == null, cancellationToken).ConfigureAwait(false))
        {
            session.Revoke(now);
            sessions.Update(session);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorMemberReset, SubjectUserId = memberId }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
