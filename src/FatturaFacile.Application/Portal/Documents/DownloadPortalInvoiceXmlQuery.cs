// <copyright file="DownloadPortalInvoiceXmlQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Downloads the FatturaPA XML of an invoice belonging to the signed-in customer (GET /api/v1/portal/invoices/{id}/xml).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="InvoiceId">The invoice identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user-agent header.</param>
public sealed record DownloadPortalInvoiceXmlQuery(
    string? BearerToken,
    Guid InvoiceId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalXmlFileDto>;
