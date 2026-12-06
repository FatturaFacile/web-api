// <copyright file="RevokeScimTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="RevokeScimTokenCommand"/>; the audit event is recorded only when a token was revoked.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevokeScimTokenCommandHandler(
    IRepository<ScimToken> tokens,
    ITenantProvider tenantProvider,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RevokeScimTokenCommand, int>
{
    /// <inheritdoc/>
    public Task<int> Handle(RevokeScimTokenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<int> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var now = clock.UtcNow;
        var active = await tokens.ListAsync(t => t.TenantId == tenantId && t.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        foreach (var token in active)
        {
            token.Revoke(now);
            tokens.Update(token);
        }

        if (active.Count > 0)
        {
            await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.ScimTokenRevoked }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return active.Count;
    }
}
