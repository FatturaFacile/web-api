// <copyright file="GetPortalQuoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Retrieves a single quote belonging to the signed-in customer (GET /api/v1/portal/quotes/{id}).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="QuoteId">The quote identifier.</param>
public sealed record GetPortalQuoteQuery(string? BearerToken, Guid QuoteId) : IRequest<PortalQuoteDto>;
