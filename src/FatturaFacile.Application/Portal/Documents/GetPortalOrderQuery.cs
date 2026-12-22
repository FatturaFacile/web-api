// <copyright file="GetPortalOrderQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Retrieves a single sales order belonging to the signed-in customer (GET /api/v1/portal/orders/{id}).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
/// <param name="OrderId">The sales order identifier.</param>
public sealed record GetPortalOrderQuery(string? BearerToken, Guid OrderId) : IRequest<PortalOrderDto>;
