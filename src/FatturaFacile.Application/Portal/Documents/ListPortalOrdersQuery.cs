// <copyright file="ListPortalOrdersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Lists sales orders belonging to the signed-in customer (GET /api/v1/portal/orders).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="Grid">The grid query parameters.</param>
public sealed record ListPortalOrdersQuery(string? BearerToken, GridRequest Grid) : IRequest<GridResult<PortalOrderDto>>;
