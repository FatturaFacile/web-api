// <copyright file="ListSiemSessionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="ListSiemSessionsQuery"/>.</summary>
/// <param name="sessions">The sessions.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListSiemSessionsQueryHandler(
    IRepository<UserSession> sessions,
    IQueryExecutor executor,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    SiemSessionPresenter presenter)
    : IRequestHandler<ListSiemSessionsQuery, GridPagedResult<SiemSessionDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SiemSessionDto>> Handle(ListSiemSessionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridPagedResult<SiemSessionDto>> HandleCoreAsync(ListSiemSessionsQuery request, CancellationToken cancellationToken)
    {
        var tenant = SiemScope.Tenant(tenants);
        var rows = sessions.Query();
        if (request.MineOnly)
        {
            var me = SiemScope.Actor(currentUser);
            rows = rows.Where(s => s.UserId == me && (s.TenantId == tenant || s.TenantId == null));
        }
        else
        {
            rows = rows.Where(s => s.TenantId == tenant);
            if (Guid.TryParse(request.UserId, CultureInfo.InvariantCulture, out var user))
            {
                rows = rows.Where(s => s.UserId == user);
            }
        }

        if (request.ClientPlatform is { Length: > 0 } platform)
        {
            rows = rows.Where(s => s.ClientPlatform == platform);
        }

        if (request.IpAddress is { Length: > 0 } ip)
        {
            rows = rows.Where(s => s.IpAddress == ip);
        }

        var status = string.IsNullOrEmpty(request.Status) ? "active" : request.Status;
        if (string.Equals(status, "revoked", StringComparison.Ordinal))
        {
            rows = rows.Where(s => s.RevokedAt != null);
        }
        else if (string.Equals(status, "active", StringComparison.Ordinal))
        {
            var oldest = await presenter.OldestLiveStartAsync(tenant, cancellationToken).ConfigureAwait(false);
            rows = rows.Where(s => s.RevokedAt == null && s.StartedAt >= oldest);
        }

        var total = await executor.CountAsync(rows, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            rows.OrderByDescending(s => s.LastActivityAt).Skip((request.Paging.Number - 1) * request.Paging.Size).Take(request.Paging.Size),
            cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(page, tenant, cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<SiemSessionDto>(items, total, request.Paging.Number, request.Paging.Size);
    }
}
