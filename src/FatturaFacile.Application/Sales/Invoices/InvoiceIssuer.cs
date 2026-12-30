// <copyright file="InvoiceIssuer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Creates and issues a sales document from a header and resolved lines (Laravel "InvoiceService::issue" over the
/// invoicing service): the number comes from the gapless series of the document type and year, the lines and totals are
/// computed in decimal arithmetic, <see cref="InvoiceFiscalApplier"/> derives the stamp duty and ENASARCO of an Italian
/// document and, unless the document is a proforma, it is posted at once by <see cref="InvoiceEmission"/> (exchange rate
/// frozen, declaration of intent consumed, payment schedule fixed, ledger booked). Credit notes cannot take the credited
/// total of their invoice above its total.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="sequence">The document number series.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="emission">The service that issues a document.</param>
/// <param name="fiscal">The service that derives the fiscal charges.</param>
/// <param name="journal">The ledger poster, which creates the posting accounts before anything is staged.</param>
public sealed class InvoiceIssuer(
    IRepository<Invoice> invoices,
    InvoiceLineStore lines,
    IDocumentSequence sequence,
    ITenantCalendar calendar,
    InvoiceEmission emission,
    InvoiceFiscalApplier fiscal,
    IInvoiceJournalPoster journal)
{
    /// <summary>
    /// The error key of a credit note that goes beyond its invoice.
    /// </summary>
    public const string CreditNoteField = "items";

    private const int DefaultDueDays = 30;

    /// <summary>
    /// Creates a document and, unless it is a proforma, issues it; nothing is saved.
    /// </summary>
    /// <param name="contactId">The customer contact.</param>
    /// <param name="invoiceType">The invoice type (see <see cref="InvoiceTypes"/>).</param>
    /// <param name="date">The document date (its year selects the number series).</param>
    /// <param name="currency">The ISO 4217 currency code.</param>
    /// <param name="configure">Sets the remaining attributes of the invoice before its lines are written.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <param name="series">The number series, or <see langword="null"/> for the series of the invoice type (a self-invoice
    /// has its own).</param>
    /// <returns>The invoice, tracked for insertion.</returns>
    /// <exception cref="RequestValidationException">A credit note goes beyond the total of the invoice it credits.</exception>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The optional number series completes the header, the configuration and the lines of the document.")]
    public Task<Invoice> IssueAsync(
        Guid contactId,
        string invoiceType,
        DateOnly date,
        string currency,
        Action<Invoice> configure,
        IReadOnlyList<InvoiceLineDraft> drafts,
        CancellationToken cancellationToken,
        string? series = null)
    {
        ArgumentNullException.ThrowIfNull(invoiceType);
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(drafts);
        return IssueCoreAsync(contactId, invoiceType, date, currency, configure, drafts, series ?? InvoiceTypes.SeriesOf(invoiceType), cancellationToken);
    }

    /// <summary>
    /// Builds, posts and stages a document with a number given by the caller, outside every series. Nothing is saved.
    /// </summary>
    /// <param name="number">The document number.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="invoiceType">The document type.</param>
    /// <param name="date">The document date.</param>
    /// <param name="currency">The document currency.</param>
    /// <param name="configure">The header of the document, set before the fiscal charges are computed.</param>
    /// <param name="drafts">The lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document, tracked for insertion.</returns>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The number completes the header, the configuration and the lines of the document.")]
    public Task<Invoice> IssueNumberedAsync(
        string number,
        Guid contactId,
        string invoiceType,
        DateOnly date,
        string currency,
        Action<Invoice> configure,
        IReadOnlyList<InvoiceLineDraft> drafts,
        CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(number);
        ArgumentNullException.ThrowIfNull(invoiceType);
        ArgumentNullException.ThrowIfNull(currency);
        ArgumentNullException.ThrowIfNull(configure);
        ArgumentNullException.ThrowIfNull(drafts);
        return ComposeAsync(new Invoice(contactId, number, invoiceType, date, currency), configure, drafts, cancellationToken);
    }

    /// <summary>
    /// Gets the date a document created now carries and the day its payment falls due by default: today on the calendar
    /// of the company, and thirty days later.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The date of the document and its default due date.</returns>
    public async Task<(DateOnly Today, DateOnly DueDate)> TodayAndDueAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return (today, today.AddDays(DefaultDueDays));
    }

    /// <summary>
    /// Gets the date and the due date of a generated document: what the caller stated, otherwise today on the calendar of the
    /// company and thirty days after it.
    /// </summary>
    /// <param name="overrides">What the caller stated.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The date of the document and its due date.</returns>
    public Task<(DateOnly Date, DateOnly DueDate)> HeaderDatesAsync(BillingOverrides overrides, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(overrides);
        return HeaderDatesCoreAsync(overrides, cancellationToken);
    }

    /// <summary>
    /// Checks that the exchange rate of a document can be resolved before the document is staged.
    /// </summary>
    /// <param name="currency">The currency of the document.</param>
    /// <param name="date">The date of the document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the rate is known.</returns>
    public Task EnsureRateAsync(string currency, DateOnly date, CancellationToken cancellationToken) =>
        emission.EnsureRateAsync(currency, date, cancellationToken);

    private async Task<(DateOnly Date, DateOnly DueDate)> HeaderDatesCoreAsync(BillingOverrides overrides, CancellationToken cancellationToken)
    {
        var (today, due) = await TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        return (overrides.Date.Value ?? today, overrides.DueDate.Value ?? due);
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The optional number series completes the header, the configuration and the lines of the document.")]
    private async Task<Invoice> IssueCoreAsync(
        Guid contactId,
        string invoiceType,
        DateOnly date,
        string currency,
        Action<Invoice> configure,
        IReadOnlyList<InvoiceLineDraft> drafts,
        string series,
        CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(series, date.Year, cancellationToken).ConfigureAwait(false);
        var invoice = new Invoice(contactId, number.Number, invoiceType, date, currency);
        invoice.SetNumbering(number.FiscalYear, number.SequentialNumber);
        return await ComposeAsync(invoice, configure, drafts, cancellationToken).ConfigureAwait(false);
    }

    private async Task<Invoice> ComposeAsync(Invoice invoice, Action<Invoice> configure, IReadOnlyList<InvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        configure(invoice);
        var priced = InvoiceLineStore.Price(invoice, drafts);
        await fiscal.ApplyAsync(invoice, priced, cancellationToken).ConfigureAwait(false);
        if (invoice.IsCreditNote && invoice.RelatedInvoiceId is { } relatedId)
        {
            await AssertWithinOriginalAsync(invoice, relatedId, cancellationToken).ConfigureAwait(false);
        }

        var composed = lines.Compose(invoice, drafts);
        if (!invoice.IsProforma)
        {
            await journal.PrepareAsync(invoice, composed, cancellationToken).ConfigureAwait(false);
        }

        await lines.StageAsync(composed, cancellationToken).ConfigureAwait(false);

        if (!invoice.IsProforma)
        {
            await emission.EmitAsync(invoice, composed, cancellationToken).ConfigureAwait(false);
        }

        await invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);
        return invoice;
    }

    private async Task AssertWithinOriginalAsync(Invoice creditNote, Guid originalId, CancellationToken cancellationToken)
    {
        var original = await invoices.GetByIdAsync(originalId, cancellationToken).ConfigureAwait(false);
        if (original is null)
        {
            return;
        }

        var credited = (await invoices.ListAsync(
            i => i.RelatedInvoiceId == originalId && i.InvoiceType == InvoiceTypes.CreditNote && i.Status == InvoiceStatuses.Posted,
            cancellationToken).ConfigureAwait(false)).Sum(i => i.TotalGross);
        if (credited + creditNote.TotalGross > original.TotalGross)
        {
            throw RequestValidationException.ForField(CreditNoteField, "The credit notes of an invoice cannot exceed its total.");
        }
    }
}
