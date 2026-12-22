// <copyright file="PortalAccessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Response payload for GET /api/v1/portal/access/{token}.
/// </summary>
/// <param name="Customer">The customer summary.</param>
/// <param name="TokenType">The token type.</param>
/// <param name="ScopeType">The scoped record type, if limited.</param>
/// <param name="ScopeId">The scoped record identifier, if limited.</param>
/// <param name="ExpiresAt">When the link expires.</param>
/// <param name="Summary">The dashboard summary counts.</param>
public sealed record PortalAccessDto(
    PortalCustomerDto Customer,
    string TokenType,
    string? ScopeType,
    Guid? ScopeId,
    DateTime ExpiresAt,
    PortalAccessSummaryDto Summary);
