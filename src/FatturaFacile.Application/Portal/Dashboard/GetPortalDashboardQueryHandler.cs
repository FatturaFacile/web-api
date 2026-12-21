// <copyright file="GetPortalDashboardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Portal.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Portal.Dashboard;

/// <summary>
/// Handles <see cref="GetPortalDashboardQuery"/>.
/// </summary>
/// <param name="tokenService">The portal token service.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="quotes">The quote repository.</param>
/// <param name="deliveryNotes">The delivery note repository.</param>
/// <param name="timeProvider">The time provider.</param>
public sealed class GetPortalDashboardQueryHandler(
    PortalTokenService tokenService,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<DeliveryNote> deliveryNotes,
    TimeProvider timeProvider)
    : IRequestHandler<GetPortalDashboardQuery, PortalDashboardDto>
{
    /// <inheritdoc/>
    public Task<PortalDashboardDto> Handle(GetPortalDashboardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PortalDashboardDto> HandleCoreAsync(GetPortalDashboardQuery request, CancellationToken cancellationToken)
    {
        var session = await tokenService.ResolveTokenAsync(request.BearerToken, PortalAccessToken.SessionTokenType, cancellationToken).ConfigureAwait(false);
        var contact = await contacts.GetByIdAsync(session.ContactId, cancellationToken).ConfigureAwait(false)
            ?? throw PortalErrors.ResourceNotFound("Customer not found.");

        var openInvoices = await invoices.ListAsync(
            i => i.ContactId == contact.Id
                && i.InvoiceType != InvoiceTypes.Proforma
                && (i.PaymentStatus == InvoiceStatuses.Unpaid || i.PaymentStatus == InvoiceStatuses.PartiallyPaid),
            cancellationToken).ConfigureAwait(false);

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var balances = new Dictionary<string, decimal>(StringComparer.Ordinal);
        var overdueCount = 0;

        foreach (var invoice in openInvoices)
        {
            var currency = string.IsNullOrWhiteSpace(invoice.Currency) ? "EUR" : invoice.Currency;
            balances[currency] = balances.GetValueOrDefault(currency) + invoice.OutstandingAmount;

            if (invoice.DueDate is { } dueDate && dueDate < today)
            {
                overdueCount++;
            }
        }

        IReadOnlyList<PortalCurrencyBalanceDto> openBalanceDtos =
        [
            .. balances.Select(kvp => new PortalCurrencyBalanceDto(kvp.Key, kvp.Value.ToString("0.00", CultureInfo.InvariantCulture))),
        ];

        var pendingQuotes = (await quotes.ListAsync(
            q => q.ContactId == contact.Id && q.Status == QuoteStatus.Sent,
            cancellationToken).ConfigureAwait(false))
            .OrderByDescending(q => q.Date)
            .ThenByDescending(q => q.CreatedAt)
            .ThenBy(q => q.Id)
            .Take(5)
            .Select(q => new PortalPendingQuoteDto(q.Id, q.QuoteNumber, q.Date, q.TotalGross, q.Currency))
            .ToList();

        var recentShipments = (await deliveryNotes.ListAsync(
            n => n.ContactId == contact.Id,
            cancellationToken).ConfigureAwait(false))
            .OrderByDescending(n => n.Date)
            .ThenByDescending(n => n.CreatedAt)
            .ThenBy(n => n.Id)
            .Take(5)
            .Select(PortalOrderMapper.ToDeliveryNoteDto)
            .ToList();

        var customerDto = new PortalDashboardCustomerDto(
            contact.Id,
            PortalCustomerFormatter.DisplayName(contact),
            contact.Email,
            contact.Country);

        return new PortalDashboardDto(
            customerDto,
            session.ExpiresAt,
            openBalanceDtos,
            openInvoices.Count,
            overdueCount,
            pendingQuotes,
            recentShipments);
    }
}
