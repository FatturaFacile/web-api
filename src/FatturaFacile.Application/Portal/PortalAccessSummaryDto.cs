// <copyright file="PortalAccessSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Dashboard counts returned when opening a customer portal magic link.
/// </summary>
/// <param name="PendingQuotes">The count of draft or sent quotes.</param>
/// <param name="UnpaidInvoices">The count of unpaid or partially paid invoices.</param>
/// <param name="OpenTickets">The count of open support tickets.</param>
/// <param name="UpcomingAppointments">The count of upcoming portal-visible appointments.</param>
public sealed record PortalAccessSummaryDto(
    int PendingQuotes,
    int UnpaidInvoices,
    int OpenTickets,
    int UpcomingAppointments);
