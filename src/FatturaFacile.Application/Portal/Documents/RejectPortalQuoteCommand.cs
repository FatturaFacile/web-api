// <copyright file="RejectPortalQuoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Rejects a quote belonging to the signed-in customer (POST /api/v1/portal/quotes/{id}/reject).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="QuoteId">The quote identifier.</param>
/// <param name="Reason">Optional rejection reason.</param>
/// <param name="IpAddress">The client IP address.</param>
/// <param name="UserAgent">The client user-agent header.</param>
public sealed record RejectPortalQuoteCommand(
    string? BearerToken,
    Guid QuoteId,
    string? Reason = null,
    string? IpAddress = null,
    string? UserAgent = null) : IRequest<PortalQuoteDto>;
