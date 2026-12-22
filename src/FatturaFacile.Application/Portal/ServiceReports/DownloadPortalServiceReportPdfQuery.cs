// <copyright file="DownloadPortalServiceReportPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.ServiceReports;

/// <summary>
/// Downloads a service report PDF via a customer portal magic-link token.
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="ServiceReportId">The service report identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record DownloadPortalServiceReportPdfQuery(
    string Token,
    Guid ServiceReportId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalPdfFileDto>;
