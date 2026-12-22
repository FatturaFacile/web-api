// <copyright file="DownloadPortalDeliveryNotePdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Downloads the PDF of a delivery note belonging to the signed-in portal customer.
/// </summary>
/// <param name="BearerToken">The portal bearer session token.</param>
/// <param name="DeliveryNoteId">The delivery note identifier.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user agent.</param>
public sealed record DownloadPortalDeliveryNotePdfQuery(
    string? BearerToken,
    Guid DeliveryNoteId,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalPdfFileDto>;
