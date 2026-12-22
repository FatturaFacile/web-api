// <copyright file="PortalDashboardCustomerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Customer profile summary returned on the portal dashboard (GET /api/v1/portal/me).
/// </summary>
/// <param name="Id">The contact identifier.</param>
/// <param name="Name">The display name.</param>
/// <param name="Email">The contact email.</param>
/// <param name="Country">The contact country code.</param>
public sealed record PortalDashboardCustomerDto(
    Guid Id,
    string Name,
    string? Email,
    string? Country);
