// <copyright file="DownloadPortalServiceReportPdfQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Portal.ServiceReports;

/// <summary>
/// Handles <see cref="DownloadPortalServiceReportPdfQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="reports">The service report repository.</param>
/// <param name="reportLines">The service report line repository.</param>
public sealed class DownloadPortalServiceReportPdfQueryHandler(
    PortalTokenService tokenService,
    IRepository<PortalServiceReport> reports,
    IRepository<PortalServiceReportLine> reportLines)
    : IRequestHandler<DownloadPortalServiceReportPdfQuery, PortalPdfFileDto>
{
    /// <inheritdoc/>
    public Task<PortalPdfFileDto> Handle(DownloadPortalServiceReportPdfQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool IsOwnedVisible(PortalServiceReport report, Guid contactId) =>
        report.ContactId == contactId && report.IsPortalVisible;

    private static bool MatchesScope(Guid reportId, Guid? scopedId) =>
        scopedId is not { } id || reportId == id;

    private async Task<PortalPdfFileDto> HandleCoreAsync(DownloadPortalServiceReportPdfQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var scopedId = PortalScopeGuard.GetScopedRecordId(
            accessToken,
            "App\\Models\\ServiceReport",
            nameof(PortalServiceReport),
            "ServiceReport",
            "service_report");

        var report = await reports.GetByIdAsync(request.ServiceReportId, cancellationToken).ConfigureAwait(false);
        if (report is null || !IsOwnedVisible(report, accessToken.ContactId) || !MatchesScope(report.Id, scopedId))
        {
            throw PortalErrors.ResourceNotFound("Service report not found.");
        }

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "service_report_downloaded",
            subjectType: "service_report",
            subjectId: report.Id,
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var lines = await reportLines.ListAsync(l => l.ServiceReportId == report.Id, cancellationToken).ConfigureAwait(false);
        return PortalServiceReportPdfRenderer.Render(report, lines);
    }
}
