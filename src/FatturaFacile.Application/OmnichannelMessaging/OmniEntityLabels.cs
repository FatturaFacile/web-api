// <copyright file="OmniEntityLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The short names (document number, title, subject) of the records conversations are linked to.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="appointments">The appointments.</param>
/// <param name="tickets">The support tickets.</param>
/// <param name="contacts">The contacts.</param>
public sealed class OmniEntityLabels(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<SalesOrder> orders,
    IRepository<PortalAppointment> appointments,
    IRepository<PortalTicket> tickets,
    IRepository<Contact> contacts)
{
    /// <summary>Reads the names, one query per record type.</summary>
    /// <param name="threads">The conversations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The names by record.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> ReadAsync(IReadOnlyList<OmniConversationThread> threads, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(threads);
        return ReadCoreAsync(threads, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> ReadCoreAsync(IReadOnlyList<OmniConversationThread> threads, CancellationToken cancellationToken)
    {
        Dictionary<Guid, string> names = [];
        foreach (var group in threads.Where(t => t.LinkedEntityId is not null).GroupBy(t => t.LinkedEntityType, StringComparer.Ordinal))
        {
            var ids = group.Select(t => t.LinkedEntityId!.Value).Distinct().ToArray();
            foreach (var (id, name) in await FetchAsync(group.Key, ids, cancellationToken).ConfigureAwait(false))
            {
                names[id] = name;
            }
        }

        return names;
    }

    private async Task<IEnumerable<(Guid Id, string Name)>> FetchAsync(string? type, Guid[] ids, CancellationToken cancellationToken) => type switch
    {
        OmniLinkedEntityTypes.Invoice => (await invoices.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).Select(e => (e.Id, e.InvoiceNumber)),
        OmniLinkedEntityTypes.Quote => (await quotes.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).Select(e => (e.Id, e.QuoteNumber)),
        OmniLinkedEntityTypes.SalesOrder => (await orders.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).Select(e => (e.Id, e.OrderNumber)),
        OmniLinkedEntityTypes.Appointment => (await appointments.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).Select(e => (e.Id, e.AppointmentNumber)),
        OmniLinkedEntityTypes.SupportTicket => (await tickets.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false)).Select(e => (e.Id, e.Subject)),
        OmniLinkedEntityTypes.Contact => (await contacts.ListAsync(e => ids.Contains(e.Id), cancellationToken).ConfigureAwait(false))
            .Select(e => (e.Id, e.CompanyName ?? $"{e.FirstName} {e.LastName}".Trim())),
        _ => [],
    };
}
