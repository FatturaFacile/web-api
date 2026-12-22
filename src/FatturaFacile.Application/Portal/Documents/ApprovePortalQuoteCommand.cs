// <copyright file="ApprovePortalQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Approves a quote belonging to the signed-in customer (POST /api/v1/portal/quotes/{id}/approve).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="QuoteId">The quote identifier.</param>
/// <param name="SignerName">The signer name.</param>
/// <param name="SignatureData">Optional base64 signature image data.</param>
/// <param name="Notes">Optional customer acceptance notes.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user-agent header.</param>
public sealed record ApprovePortalQuoteCommand(
    string? BearerToken,
    Guid QuoteId,
    string SignerName,
    string? SignatureData = null,
    string? Notes = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalQuoteDto>;
