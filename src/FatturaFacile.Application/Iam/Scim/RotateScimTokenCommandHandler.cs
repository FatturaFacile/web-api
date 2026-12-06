// <copyright file="RotateScimTokenCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="RotateScimTokenCommand"/>: the previous tokens of the tenant stop working at once.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RotateScimTokenCommandHandler(
    IRepository<ScimToken> tokens,
    ITenantProvider tenantProvider,
    ISecurityAuditWriter audit,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<RotateScimTokenCommand, ScimTokenSecretDto>
{
    /// <summary>
    /// The number of trailing token characters kept as a hint.
    /// </summary>
    public const int HintLength = 8;

    /// <inheritdoc/>
    public Task<ScimTokenSecretDto> Handle(RotateScimTokenCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimTokenSecretDto> HandleCoreAsync(RotateScimTokenCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var now = clock.UtcNow;
        foreach (var previous in await tokens.ListAsync(t => t.TenantId == tenantId && t.RevokedAt == null, cancellationToken).ConfigureAwait(false))
        {
            previous.Revoke(now);
            tokens.Update(previous);
        }

        var plain = OpaqueToken.Generate();
        var hint = plain[^HintLength..];
        DateTime? expiresAt = request.ExpiresInDays is { } days ? now.AddDays(days) : null;
        var entity = new ScimToken(OpaqueToken.Hash(plain), hint, expiresAt);
        entity.AssignTenant(tenantId);
        await tokens.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.ScimTokenRotated }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new ScimTokenSecretDto(plain, hint, expiresAt);
    }
}
