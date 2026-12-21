// <copyright file="PortalServiceReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer portal service report representation (Laravel "PortalServiceReportResource").
/// </summary>
/// <param name="Id">The service report identifier.</param>
/// <param name="ReportNumber">The report number.</param>
/// <param name="ReportDate">The report date, if any.</param>
/// <param name="SiteAddress">The site address, if any.</param>
/// <param name="CustomerNotes">The customer-visible notes, if any.</param>
/// <param name="TotalHours">The total hours.</param>
/// <param name="IsSigned">Whether the report is signed.</param>
/// <param name="SignedAt">The signing timestamp, if signed.</param>
/// <param name="Lines">The report lines.</param>
/// <param name="Attachments">The report attachments.</param>
public sealed record PortalServiceReportDto(
    Guid Id,
    string ReportNumber,
    DateOnly? ReportDate,
    string? SiteAddress,
    string? CustomerNotes,
    decimal TotalHours,
    bool IsSigned,
    DateTime? SignedAt,
    IReadOnlyList<PortalServiceReportLineDto> Lines,
    IReadOnlyList<PortalAttachmentSummaryDto> Attachments);
