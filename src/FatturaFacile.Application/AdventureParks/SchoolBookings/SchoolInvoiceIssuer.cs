// <copyright file="SchoolInvoiceIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Creates the invoice of a school trip with the invoicing engine: an Italian sale in euro with the split payment of the booking,
/// the IPA office code as the destination code of the school and the CIG and CUP of the booking in the order reference
/// (DatiOrdineAcquisto).
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="issuer">The service that numbers and issues a sales document.</param>
public sealed class SchoolInvoiceIssuer(IRepository<Contact> contacts, InvoiceIssuer issuer) : ISchoolInvoiceIssuer
{
    private const string OrderBlock = "order";

    private const int ReferenceMaxLength = 20;

    private const string Currency = "EUR";

    private const string Jurisdiction = "IT";

    /// <inheritdoc/>
    public Task<SchoolInvoiceReference> IssueAsync(SchoolBooking booking, IReadOnlyList<SchoolInvoiceLine> lines, string wording, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(wording);
        return IssueCoreAsync(booking, lines, wording, cancellationToken);
    }

    private static string? Filled(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private static string Reference(SchoolBooking booking)
    {
        var identifier = Filled(booking.MechanographicCode) ?? booking.Id.ToString("D", System.Globalization.CultureInfo.InvariantCulture)[..8];
        return identifier.Length > ReferenceMaxLength ? identifier[..ReferenceMaxLength] : identifier;
    }

    private async Task<SchoolInvoiceReference> IssueCoreAsync(SchoolBooking booking, IReadOnlyList<SchoolInvoiceLine> lines, string wording, CancellationToken cancellationToken)
    {
        var contact = await ContactAsync(booking, cancellationToken).ConfigureAwait(false);
        var (today, due) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var drafts = lines.Select(l => new InvoiceLineDraft(l.Description, l.Quantity, l.UnitPrice, l.TaxRate)).ToList();
        var invoice = await issuer.IssueAsync(
            contact.Id,
            InvoiceTypes.Standard,
            today,
            Currency,
            created =>
            {
                created.SetFiscalFlags(Jurisdiction, booking.SplitPayment, reverseCharge: false);
                created.SetDueDate(due);
                created.SetNotes(wording);
                created.SetLocale(contact.DocumentLanguage);
                created.SetPublicAdministrationReference(
                    OrderBlock,
                    Reference(booking),
                    booking.VisitDate,
                    Filled(booking.CupCode),
                    Filled(booking.CigCode));
            },
            drafts,
            cancellationToken).ConfigureAwait(false);
        return new SchoolInvoiceReference(invoice.Id, invoice.InvoiceNumber);
    }

    /// <summary>
    /// The school as a customer: the contact the booking points to, or a new one created from the booking. The destination code of an
    /// invoice to the public administration is the IPA office code.
    /// </summary>
    /// <param name="booking">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact.</returns>
    private async Task<Contact> ContactAsync(SchoolBooking booking, CancellationToken cancellationToken)
    {
        var contact = booking.CustomerContactId is { } id ? await contacts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        if (contact is null)
        {
            contact = new Contact(ContactTypes.Customer, "IT");
            contact.SetLegalProfile(legalType: null, booking.InstituteName, firstName: null, lastName: null);
            contact.SetInvoicing(booking.IpaOfficeCode, pec: null, defaultIncoterm: null);
            await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
            booking.CustomerContactId = contact.Id;
            return contact;
        }

        if (!string.Equals(contact.SdiCode, booking.IpaOfficeCode, StringComparison.Ordinal))
        {
            contact.SetInvoicing(booking.IpaOfficeCode, contact.Pec, contact.DefaultIncoterm);
        }

        return contact;
    }
}
