// <copyright file="ListAccessLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Siem;
using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Handles <see cref="ListAccessLogsQuery"/>.</summary>
/// <param name="logs">The logs.</param>
/// <param name="executor">The query executor.</param>
/// <param name="directory">The names of the users.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAccessLogsQueryHandler(
    IRepository<UserAccessLog> logs,
    IQueryExecutor executor,
    SiemDirectory directory,
    IMapper mapper)
    : IRequestHandler<ListAccessLogsQuery, GridPagedResult<AccessLogDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<AccessLogDto>> Handle(ListAccessLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<UserAccessLog> Filter(IQueryable<UserAccessLog> rows, ListAccessLogsQuery request)
    {
        if (SiemDates.Parse(request.From, endOfDay: false) is { } from)
        {
            rows = rows.Where(l => l.OccurredAt >= from);
        }

        if (SiemDates.Parse(request.To, endOfDay: true) is { } to)
        {
            rows = rows.Where(l => l.OccurredAt <= to);
        }

        if (request.EventType is { Length: > 0 } type)
        {
            rows = rows.Where(l => l.EventType == type);
        }

        if (Guid.TryParse(request.UserId, CultureInfo.InvariantCulture, out var user))
        {
            rows = rows.Where(l => l.UserId == user);
        }

        if (request.IpAddress is { Length: > 0 } ip)
        {
            rows = rows.Where(l => l.IpAddress == ip);
        }

        if (request.CountryCode is { Length: > 0 } code)
        {
            var country = code.ToUpperInvariant();
            rows = rows.Where(l => l.GeoCountryCode == country);
        }

        if (request.ClientPlatform is { Length: > 0 } platform)
        {
            rows = rows.Where(l => l.ClientPlatform == platform);
        }

        if (IsOn(request.SysadminOnly))
        {
            rows = rows.Where(l => l.IsSysadminAction);
        }

        return request.Anomaly is { Length: > 0 } anomaly ? rows.Where(l => l.Anomaly == anomaly) : Anomalous(rows, request.AnomaliesOnly);
    }

    private static IQueryable<UserAccessLog> Anomalous(IQueryable<UserAccessLog> rows, string? only) =>
        IsOn(only) ? rows.Where(l => l.Anomaly != null) : rows;

    private static bool IsOn(string? flag) => string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.Ordinal);

    private async Task<GridPagedResult<AccessLogDto>> HandleCoreAsync(ListAccessLogsQuery request, CancellationToken cancellationToken)
    {
        var rows = Filter(logs.Query(), request);
        var total = await executor.CountAsync(rows, cancellationToken).ConfigureAwait(false);
        var page = await executor.ToListAsync(
            rows.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.ChainSequence).Skip((request.Paging.Number - 1) * request.Paging.Size).Take(request.Paging.Size),
            cancellationToken).ConfigureAwait(false);
        var users = await directory.LookupAsync(page.Select(l => l.UserId), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<AccessLogDto>(
            [.. page.Select(l => mapper.Map<AccessLogDto>(l) with { User = l.UserId is { } id ? users.GetValueOrDefault(id) : null })],
            total,
            request.Paging.Number,
            request.Paging.Size);
    }
}
