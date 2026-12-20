// <copyright file="GetPortalAccessQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Access;

/// <summary>
/// Handles <see cref="GetPortalAccessQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="tickets">The portal ticket repository.</param>
/// <param name="appointments">The portal appointment repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetPortalAccessQueryHandler(
    PortalTokenService tokenService,
    IRepository<Contact> contacts,
    IRepository<Quote> quotes,
    IRepository<Invoice> invoices,
    IRepository<PortalTicket> tickets,
    IRepository<PortalAppointment> appointments,
    TimeProvider timeProvider)
    : IRequestHandler<GetPortalAccessQuery, PortalAccessDto>
{
    private static readonly string[] ClosedTicketStatuses = ["resolved", "closed", "cancelled", "merged"];

    /// <inheritdoc/>
    public Task<PortalAccessDto> Handle(GetPortalAccessQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalAccessDto> HandleCoreAsync(GetPortalAccessQuery request, CancellationToken cancellationToken)
    {
        var accessToken = await tokenService.ResolveTokenAsync(request.Token, requiredType: null, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(accessToken.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.LinkNotFound();

        _ = await tokenService.LogActivityAsync(
            accessToken,
            "portal_login",
            client: new PortalClientInfo(request.IpAddress, request.UserAgent),
            cancellationToken: cancellationToken).ConfigureAwait(false);

        var now = timeProvider.GetUtcNow().UtcDateTime;

        var pendingQuotesCount = await quotes.CountAsync(
            q => q.ContactId == contact.Id && (q.Status == QuoteStatus.Draft || q.Status == QuoteStatus.Sent),
            cancellationToken).ConfigureAwait(false);

        var unpaidInvoicesCount = await invoices.CountAsync(
            i => i.ContactId == contact.Id && (i.PaymentStatus == InvoiceStatuses.Unpaid || i.PaymentStatus == InvoiceStatuses.PartiallyPaid),
            cancellationToken).ConfigureAwait(false);

        var openTicketsCount = await tickets.CountAsync(
            t => t.ContactId == contact.Id && !ClosedTicketStatuses.Contains(t.Status),
            cancellationToken).ConfigureAwait(false);

        var upcomingAppointmentsCount = await appointments.CountAsync(
            a => a.ContactId == contact.Id && a.StartsAt >= now && a.CancelledAt == null && a.IsPortalVisible,
            cancellationToken).ConfigureAwait(false);

        return new PortalAccessDto(
            PortalCustomerFormatter.ToDto(contact),
            accessToken.TokenType,
            accessToken.ScopeType,
            accessToken.ScopeId,
            accessToken.ExpiresAt,
            new PortalAccessSummaryDto(
                pendingQuotesCount,
                unpaidInvoicesCount,
                openTicketsCount,
                upcomingAppointmentsCount));
    }
}
