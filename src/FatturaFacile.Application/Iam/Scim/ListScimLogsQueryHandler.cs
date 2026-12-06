// <copyright file="ListScimLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Scim;

/// <summary>
/// Handles <see cref="ListScimLogsQuery"/>.
/// </summary>
/// <param name="logs">The log repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class ListScimLogsQueryHandler(IRepository<ScimProvisioningLog> logs, IQueryExecutor executor, ITenantProvider tenantProvider)
    : IRequestHandler<ListScimLogsQuery, ScimLogPage>
{
    /// <inheritdoc/>
    public Task<ScimLogPage> Handle(ListScimLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ScimLogPage> HandleCoreAsync(ListScimLogsQuery query, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var source = logs.Query().Where(l => l.TenantId == tenantId);
        if (!string.IsNullOrEmpty(query.Resource))
        {
            source = source.Where(l => l.Resource == query.Resource);
        }

        if (!string.IsNullOrEmpty(query.Status))
        {
            source = source.Where(l => l.Status == query.Status);
        }

        if (!string.IsNullOrEmpty(query.Operation))
        {
            source = source.Where(l => l.Operation == query.Operation);
        }

        var total = await executor.CountAsync(source, cancellationToken).ConfigureAwait(false);
        var rows = await executor
            .ToListAsync(source.OrderByDescending(l => l.CreatedAt).Skip((query.Page - 1) * query.PerPage).Take(query.PerPage), cancellationToken)
            .ConfigureAwait(false);
        return new ScimLogPage(
            [.. rows.Select(l => new ScimProvisioningLogDto(l.Id, l.Resource, l.Operation, l.Status, l.ResourceId, l.ResourceName, l.Error, l.CreatedAt))],
            total,
            query.Page,
            query.PerPage);
    }
}
