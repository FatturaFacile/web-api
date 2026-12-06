// <copyright file="GetScimStatusQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="GetScimStatusQuery"/>.
/// </summary>
/// <param name="tokens">The token repository.</param>
/// <param name="logs">The provisioning log repository.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class GetScimStatusQueryHandler(
    IRepository<ScimToken> tokens,
    IRepository<ScimProvisioningLog> logs,
    ITenantProvider tenantProvider,
    IDateTimeProvider clock) : IRequestHandler<GetScimStatusQuery, ScimStatusDto>
{
    /// <inheritdoc/>
    public Task<ScimStatusDto> Handle(GetScimStatusQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<ScimStatusDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var now = clock.UtcNow;
        var rows = await tokens.ListAsync(t => t.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var active = rows.Where(t => t.IsActive(now)).OrderByDescending(t => t.CreatedAt).FirstOrDefault();
        var entries = await logs.ListAsync(l => l.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var success = entries.Count(l => string.Equals(l.Status, ScimLogStatuses.Success, StringComparison.Ordinal));
        var summary = new ScimSyncSummaryDto(entries.Count, success, entries.Count - success, entries.Max(l => l.CreatedAt));
        return new ScimStatusDto(active is not null, active?.TokenHint, active?.ExpiresAt, active?.LastUsedAt, active?.CreatedAt, summary);
    }
}
