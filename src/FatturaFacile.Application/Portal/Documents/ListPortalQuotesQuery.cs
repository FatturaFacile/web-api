// <copyright file="ListPortalQuotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Lists quotes belonging to the signed-in customer (GET /api/v1/portal/quotes).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="Grid">The grid query parameters.</param>
public sealed record ListPortalQuotesQuery(string? BearerToken, GridRequest Grid) : IRequest<GridResult<PortalQuoteDto>>;
