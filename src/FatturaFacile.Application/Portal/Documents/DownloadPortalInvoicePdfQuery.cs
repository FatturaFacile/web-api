// <copyright file="DownloadPortalInvoicePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Downloads the PDF of an invoice belonging to the signed-in customer (GET /api/v1/portal/invoices/{id}/pdf).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="InvoiceId">The invoice identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user-agent header.</param>
public sealed record DownloadPortalInvoicePdfQuery(
    string? BearerToken,
    Guid InvoiceId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalPdfFileDto>;
