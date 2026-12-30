// <copyright file="CommunicationPlaceholders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Communication;

/// <summary>The dynamic placeholders of templates, with their sample values and the values of a document.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="companies">The companies.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CommunicationPlaceholders(
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<Contact> contacts,
    IRepository<Tenant> companies,
    ITenantProvider tenant,
    TimeProvider clock)
{
    /// <summary>The document type of invoices.</summary>
    public const string Invoice = "invoice";

    /// <summary>The document type of quotes.</summary>
    public const string Quote = "quote";

    /// <summary>The document type of delivery notes.</summary>
    public const string DeliveryNote = "delivery_note";

    private const string DateFormat = "yyyy-MM-dd";

    private const string AmountFormat = "0.00";

    /// <summary>Gets the placeholders: name, group and sample value.</summary>
    public static IReadOnlyList<(string Name, string Group, string Sample)> Catalogue { get; } =
    [
        ("client_name", "client", "Rossi Impianti SA"),
        ("client_email", "client", "amministrazione@rossi-impianti.example"),
        ("client_vat_number", "client", "CHE-123.456.789"),
        ("document_number", "document", "INV-2027-0042"),
        ("invoice_number", "document", "INV-2027-0042"),
        ("quote_number", "document", "QT-2027-0007"),
        ("document_date", "document", "2027-03-15"),
        ("due_date", "document", "2027-04-14"),
        ("total", "document", "1250.00"),
        ("currency", "document", "CHF"),
        ("balance_due", "document", "1250.00"),
        ("company_name", "company", "Acme Servizi Sagl"),
        ("today", "company", "2027-03-20"),
        ("note", "message", string.Empty),
        ("number", "legacy", "INV-2027-0042"),
        ("contact_name", "legacy", "Rossi Impianti SA"),
    ];

    /// <summary>Gets the sample value of every placeholder.</summary>
    /// <returns>The values by name.</returns>
    public static IDictionary<string, string> Samples() => Catalogue.ToDictionary(p => p.Name, p => p.Sample, StringComparer.Ordinal);

    /// <summary>Reads the values of an invoice, a quote or a delivery note of the active company.</summary>
    /// <param name="documentType">"invoice", "quote" or "delivery_note".</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values by name.</returns>
    /// <exception cref="EntityNotFoundException">The document does not exist.</exception>
    public async Task<IDictionary<string, string>> ForDocumentAsync(string documentType, Guid documentId, CancellationToken cancellationToken)
    {
        if (string.Equals(documentType, Invoice, StringComparison.Ordinal))
        {
            var invoice = await invoices.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
            if (invoice is not { IsDeleted: false })
            {
                throw CommunicationErrors.DocumentNotFound();
            }

            var values = await CommonAsync(invoice.ContactId, invoice.InvoiceNumber, invoice.Date, invoice.DueDate, cancellationToken).ConfigureAwait(false);
            values["invoice_number"] = invoice.InvoiceNumber;
            return WithAmounts(values, invoice.TotalGross, invoice.OutstandingAmount, invoice.Currency);
        }

        if (string.Equals(documentType, DeliveryNote, StringComparison.Ordinal))
        {
            var note = await deliveryNotes.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
            if (note is not { IsDeleted: false })
            {
                throw CommunicationErrors.DocumentNotFound();
            }

            // A delivery note carries no amounts: their placeholders stay empty.
            var shipped = await CommonAsync(note.ContactId, note.DdtNumber, note.Date, due: null, cancellationToken).ConfigureAwait(false);
            shipped["total"] = shipped["balance_due"] = shipped["currency"] = string.Empty;
            return shipped;
        }

        var quote = await quotes.GetByIdAsync(documentId, cancellationToken).ConfigureAwait(false);
        if (quote is not { IsDeleted: false })
        {
            throw CommunicationErrors.DocumentNotFound();
        }

        var quoted = await CommonAsync(quote.ContactId, quote.QuoteNumber, quote.Date, quote.ValidUntil, cancellationToken).ConfigureAwait(false);
        quoted["quote_number"] = quote.QuoteNumber;
        return WithAmounts(quoted, quote.TotalGross, quote.TotalGross, quote.Currency);
    }

    /// <summary>Gets the name of the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The legal name, else the name.</returns>
    public async Task<string> CompanyNameAsync(CancellationToken cancellationToken)
    {
        var company = tenant.TenantId is { } id ? await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var legal = company?.LegalName;
        return string.IsNullOrWhiteSpace(legal) ? company?.Name ?? string.Empty : legal;
    }

    private static string Day(DateOnly? date) => date?.ToString(DateFormat, CultureInfo.InvariantCulture) ?? string.Empty;

    private static Dictionary<string, string> WithAmounts(Dictionary<string, string> values, decimal total, decimal balance, string currency)
    {
        values["total"] = total.ToString(AmountFormat, CultureInfo.InvariantCulture);
        values["balance_due"] = balance.ToString(AmountFormat, CultureInfo.InvariantCulture);
        values["currency"] = currency;
        return values;
    }

    private async Task<Dictionary<string, string>> CommonAsync(Guid contactId, string number, DateOnly date, DateOnly? due, CancellationToken cancellationToken)
    {
        var contact = await contacts.GetByIdAsync(contactId, cancellationToken).ConfigureAwait(false);
        var name = contact?.DisplayName ?? string.Empty;
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["client_name"] = name,
            ["client_email"] = contact?.Email ?? string.Empty,
            ["client_vat_number"] = contact?.VatNumber ?? string.Empty,
            ["document_number"] = number,
            ["invoice_number"] = string.Empty,
            ["quote_number"] = string.Empty,
            ["document_date"] = Day(date),
            ["due_date"] = Day(due),
            ["company_name"] = await CompanyNameAsync(cancellationToken).ConfigureAwait(false),
            ["today"] = Day(DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)),
            ["note"] = string.Empty,
            ["number"] = number,
            ["contact_name"] = name,
        };
    }
}
