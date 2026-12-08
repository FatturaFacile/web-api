// <copyright file="ListSdiQuarantineQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sdi;
using MediatR;

namespace FatturaFacile.Application.Sdi.Channels;

/// <summary>
/// Handles <see cref="ListSdiQuarantineQuery"/>.
/// </summary>
/// <param name="tenants">The tenants.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenantProvider">The tenant provider.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="logs">The inbound logs.</param>
/// <param name="executor">Runs the query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSdiQuarantineQueryHandler(
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IRepository<SdiInboundLog> logs,
    IQueryExecutor executor,
    IMapper mapper)
    : IRequestHandler<ListSdiQuarantineQuery, IReadOnlyList<SdiInboundLogDto>>
{
    /// <summary>The most recent messages returned.</summary>
    public const int Limit = 200;

    /// <inheritdoc />
    public Task<IReadOnlyList<SdiInboundLogDto>> Handle(ListSdiQuarantineQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<SdiInboundLogDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var tenant = await SdiChannelManagers.RequireTenantAsync(tenants, memberships, tenantProvider, currentUser, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.Id;
        var rows = await executor
            .ToListAsync(
                logs.Query()
                    .Where(l => l.TenantId == tenantId && l.Status == SdiInboundStatuses.Quarantined)
                    .OrderByDescending(l => l.CreatedAt)
                    .ThenByDescending(l => l.Id)
                    .Take(Limit),
                cancellationToken)
            .ConfigureAwait(false);
        return mapper.Map<List<SdiInboundLogDto>>(rows);
    }
}
