// <copyright file="ListExportRunsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Reads the latest hundred runs.</summary>
/// <param name="runs">The runs.</param>
/// <param name="access">The access rules.</param>
/// <param name="links">The links.</param>
/// <param name="tenants">The tenant.</param>
public sealed class ListExportRunsQueryHandler(
    IRepository<ExportRun> runs,
    ExportScheduleAccess access,
    ExportDownloadLinks links,
    ITenantProvider tenants)
    : IRequestHandler<ListExportRunsQuery, IReadOnlyList<ExportRunDto>>
{
    private const int MaxRuns = 100;

    /// <inheritdoc/>
    public Task<IReadOnlyList<ExportRunDto>> Handle(ListExportRunsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<ExportRunDto>> HandleCoreAsync(ListExportRunsQuery request, CancellationToken cancellationToken)
    {
        var all = await access.IsAdministratorAsync(cancellationToken).ConfigureAwait(false);
        var userId = access.UserId;
        var report = request.DesignedReportId is null ? (Guid?)null : Guid.Parse(request.DesignedReportId);
        var schedule = request.ScheduleId is null ? (Guid?)null : Guid.Parse(request.ScheduleId);

        // Identifiers are UUIDv7, so ordering by them is ordering by creation on every provider.
        var query = runs.Query();
        query = all ? query : query.Where(r => r.UserId == userId);
        query = report is null ? query : query.Where(r => r.DesignedReportId == report);
        query = schedule is null ? query : query.Where(r => r.ScheduleId == schedule);
        var found = query
            .OrderByDescending(r => r.Id)
            .Take(MaxRuns)
            .ToList();
        var tenantId = tenants.TenantId ?? Guid.Empty;
        return
        [
            .. found.Select(r => new ExportRunDto
            {
                Id = r.Id,
                DesignedReportId = r.DesignedReportId,
                ScheduleId = r.ScheduleId,
                Dataset = r.Dataset,
                Format = r.Format,
                Locale = r.Locale,
                Status = r.Status,
                RowCount = r.RowCount,
                Truncated = r.Truncated,
                DurationMs = r.DurationMs,
                SizeBytes = r.SizeBytes,
                ErrorMessage = r.ErrorMessage,
                ExecutedAt = r.CreatedAt is { } at ? new DateTimeOffset(DateTime.SpecifyKind(at, DateTimeKind.Utc)) : null,
                DownloadUrl = r.StoragePath is null ? null : links.Create(tenantId, r.Id),
            }),
        ];
    }
}
