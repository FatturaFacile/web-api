// <copyright file="PortalDashboardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Signed-in customer portal dashboard response (GET /api/v1/portal/me).
/// </summary>
/// <param name="Customer">The customer profile.</param>
/// <param name="SessionExpiresAt">When the portal session expires.</param>
/// <param name="OpenBalance">The open balance per currency.</param>
/// <param name="OpenInvoices">The count of open invoices.</param>
/// <param name="OverdueInvoices">The count of overdue invoices.</param>
/// <param name="PendingQuotes">The latest pending quotes.</param>
/// <param name="RecentShipments">The latest delivery note shipments.</param>
public sealed record PortalDashboardDto(
    PortalDashboardCustomerDto Customer,
    DateTime SessionExpiresAt,
    IReadOnlyList<PortalCurrencyBalanceDto> OpenBalance,
    int OpenInvoices,
    int OverdueInvoices,
    IReadOnlyList<PortalPendingQuoteDto> PendingQuotes,
    IReadOnlyList<PortalDeliveryNoteDto> RecentShipments);
