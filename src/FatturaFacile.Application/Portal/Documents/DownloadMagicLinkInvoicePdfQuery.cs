// <copyright file="DownloadMagicLinkInvoicePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Downloads an invoice PDF via a portal magic-link token (GET /api/v1/portal/invoices/{token}/{id}/pdf).
/// </summary>
/// <param name="Token">The magic-link token.</param>
/// <param name="InvoiceId">The invoice identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user-agent header.</param>
public sealed record DownloadMagicLinkInvoicePdfQuery(
    string Token,
    Guid InvoiceId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalPdfFileDto>;
