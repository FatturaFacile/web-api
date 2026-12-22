// <copyright file="GetPortalDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Portal.Dashboard;

/// <summary>
/// Retrieves the signed-in customer's portal dashboard (GET /api/v1/portal/me).
/// </summary>
/// <param name="BearerToken">The portal session bearer token.</param>
public sealed record GetPortalDashboardQuery(string? BearerToken) : IRequest<PortalDashboardDto>;
