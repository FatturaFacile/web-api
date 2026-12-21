// <copyright file="PortalPendingQuoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Pending quote summary item on the portal dashboard (GET /api/v1/portal/me).
/// </summary>
/// <param name="Id">The quote identifier.</param>
/// <param name="QuoteNumber">The quote number.</param>
/// <param name="Date">The quote date.</param>
/// <param name="TotalGross">The gross total.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
public sealed record PortalPendingQuoteDto(
    Guid Id,
    string QuoteNumber,
    DateOnly Date,
    decimal TotalGross,
    string Currency);
