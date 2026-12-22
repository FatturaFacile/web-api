// <copyright file="ListPortalServiceReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.ServiceReports;

/// <summary>
/// Handles <see cref="ListPortalServiceReportsQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="reports">The service report repository.</param>
/// <param name="reportLines">The service report line repository.</param>
/// <param name="attachments">The attachment repository.</param>
/// <param name="gridQuery">The grid query engine.</param>
public sealed class ListPortalServiceReportsQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalServiceReport> reports,
    IRepository<PortalServiceReportLine> reportLines,
    IRepository<PortalAttachment> attachments,
    IGridQuery gridQuery)
    : IRequestHandler<ListPortalServiceReportsQuery, GridResult<PortalServiceReportDto>>
{
    private static readonly string[] ServiceReportAttachableTypes =
    [
        "App\\Models\\ServiceReport",
        nameof(PortalServiceReport),
        "ServiceReport",
        "service_report",
    ];

    /// <inheritdoc/>
    public Task<GridResult<PortalServiceReportDto>> Handle(ListPortalServiceReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<PortalServiceReportDto>> HandleCoreAsync(ListPortalServiceReportsQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(
            accessToken,
            "App\\Models\\ServiceReport",
            nameof(PortalServiceReport),
            "ServiceReport",
            "service_report");

        var query = reports.Query()
            .Where(r => r.ContactId == accessToken.ContactId && r.IsPortalVisible);

        if (scopedId is { } id)
        {
            query = query.Where(r => r.Id == id);
        }

        query = query
            .OrderByDescending(r => r.ReportDate)
            .ThenByDescending(r => r.CreatedAt)
            .ThenBy(r => r.Id);

        var gridResult = await gridQuery.ExecuteAsync(
            query,
            PortalServiceReportListing.Columns,
            request.Grid,
            rows => rows.Select(r => new PortalServiceReportDto(
                r.Id,
                r.ReportNumber,
                r.ReportDate,
                r.SiteAddress,
                r.CustomerNotes,
                r.TotalHours,
                r.SignedAt != null,
                r.SignedAt,
                Array.Empty<PortalServiceReportLineDto>(),
                Array.Empty<PortalAttachmentSummaryDto>())),
            cancellationToken).ConfigureAwait(false);

        if (gridResult.IsValues || gridResult.Page is null || gridResult.Page.Items.Count == 0)
        {
            return gridResult;
        }

        var reportIds = gridResult.Page.Items.Select(r => r.Id).ToList();
        var lines = await reportLines.ListAsync(l => reportIds.Contains(l.ServiceReportId), cancellationToken).ConfigureAwait(false);
        var linesByReport = lines
            .GroupBy(l => l.ServiceReportId)
            .ToDictionary(g => g.Key, g => g.OrderBy(l => l.Position).ToList());

        var reportAttachments = await attachments.ListAsync(
            a => reportIds.Contains(a.AttachableId) && ServiceReportAttachableTypes.Contains(a.AttachableType),
            cancellationToken).ConfigureAwait(false);
        var attachmentsByReport = reportAttachments
            .GroupBy(a => a.AttachableId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var items = gridResult.Page.Items
            .Select(report => report with
            {
                Lines =
                [
                    .. linesByReport.GetValueOrDefault(report.Id, [])
                        .Select(l => new PortalServiceReportLineDto(
                            l.Id,
                            l.Description,
                            l.Quantity,
                            l.UnitOfMeasure,
                            l.UnitPrice,
                            l.LineTotal)),
                ],
                Attachments =
                [
                    .. attachmentsByReport.GetValueOrDefault(report.Id, [])
                        .Select(a => new PortalAttachmentSummaryDto(
                            a.Id,
                            a.OriginalName,
                            a.MimeType,
                            a.SizeBytes)),
                ],
            })
            .ToList();

        return GridResult.FromPage(new GridPagedResult<PortalServiceReportDto>(
            items,
            gridResult.Page.Total,
            gridResult.Page.CurrentPage,
            gridResult.Page.PerPage));
    }
}
