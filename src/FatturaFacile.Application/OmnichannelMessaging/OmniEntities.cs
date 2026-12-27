// <copyright file="OmniEntities.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.OmnichannelMessaging;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Loads the record of a conversation inside the active company.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="appointments">The appointments.</param>
/// <param name="tickets">The support tickets.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenant">The active tenant.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107", Justification = "One collaborator per concern.")]
public sealed class OmniEntities(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<SalesOrder> orders,
    IRepository<PortalAppointment> appointments,
    IRepository<PortalTicket> tickets,
    IRepository<Contact> contacts,
    IRepository<Tenant> companies,
    ITenantProvider tenant)
{
    private static readonly NumberFormatInfo Amounts = new() { NumberDecimalSeparator = ".", NumberGroupSeparator = "'" };

    /// <summary>Gets a record.</summary>
    /// <param name="type">The record type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or null when the company has no such one.</returns>
    public async Task<OmniEntity?> FindAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        Dictionary<string, string> values = [with(StringComparer.Ordinal)];
        var found = type switch
        {
            OmniLinkedEntityTypes.Invoice => Invoice(await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false), values),
            OmniLinkedEntityTypes.Quote => Quote(await quotes.GetByIdAsync(id, cancellationToken).ConfigureAwait(false), values),
            OmniLinkedEntityTypes.SalesOrder => Order(await orders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false), values),
            OmniLinkedEntityTypes.Appointment => Appointment(await appointments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false), values),
            OmniLinkedEntityTypes.SupportTicket => Ticket(await tickets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false), values),
            OmniLinkedEntityTypes.Contact => (await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)) is { IsDeleted: false } row
                ? (row.Id, row.DisplayName)
                : null,
            _ => null,
        };
        if (found is not var (contactId, label))
        {
            return null;
        }

        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        var company = tenant.TenantId is { } companyId ? await companies.GetByIdAsync(companyId, cancellationToken).ConfigureAwait(false) : null;
        values["tenant.name"] = company?.Name ?? string.Empty;
        values["contact.name"] = contact?.DisplayName ?? string.Empty;
        values["contact.first_name"] = (string.IsNullOrWhiteSpace(contact?.FirstName) ? contact?.DisplayName : contact.FirstName) ?? string.Empty;
        values["entity.number"] = label;
        return new OmniEntity(type, id, label)
        {
            ContactId = contact?.Id,
            ContactName = contact?.DisplayName,
            Phone = contact?.Phone,
            Values = values,
        };
    }

    private static string Date(DateOnly? value) => value?.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) ?? string.Empty;

    private static void Money(Dictionary<string, string> values, string currency, decimal total, DateOnly date, DateOnly? due)
    {
        values["entity.total"] = currency + " " + total.ToString("#,##0.00", Amounts);
        values["entity.date"] = Date(date);
        values["entity.due_date"] = Date(due);
    }

    private static (Guid ContactId, string Label)? Invoice(Invoice? row, Dictionary<string, string> values)
    {
        if (row is not { IsDeleted: false })
        {
            return null;
        }

        Money(values, row.Currency, row.TotalGross, row.Date, row.DueDate);
        return (row.ContactId, row.InvoiceNumber);
    }

    private static (Guid ContactId, string Label)? Quote(Quote? row, Dictionary<string, string> values)
    {
        if (row is not { IsDeleted: false })
        {
            return null;
        }

        Money(values, row.Currency, row.TotalGross, row.Date, row.ValidUntil);
        return (row.ContactId, row.QuoteNumber);
    }

    private static (Guid ContactId, string Label)? Order(SalesOrder? row, Dictionary<string, string> values)
    {
        if (row is not { IsDeleted: false })
        {
            return null;
        }

        Money(values, row.Currency, row.TotalGross, row.Date, row.DueDate);
        return (row.ContactId, row.OrderNumber);
    }

    private static (Guid ContactId, string Label)? Appointment(PortalAppointment? row, Dictionary<string, string> values)
    {
        if (row is not { IsDeleted: false })
        {
            return null;
        }

        values["entity.title"] = row.Title;
        values["entity.date"] = Date(DateOnly.FromDateTime(row.StartsAt));
        values["entity.time"] = row.StartsAt.ToString("HH:mm", CultureInfo.InvariantCulture);
        values["entity.address"] = row.Address ?? string.Empty;
        return (row.ContactId, row.AppointmentNumber);
    }

    private static (Guid ContactId, string Label)? Ticket(PortalTicket? row, Dictionary<string, string> values)
    {
        if (row is not { IsDeleted: false })
        {
            return null;
        }

        values["entity.title"] = row.Subject;
        return (row.ContactId, row.Subject);
    }
}
