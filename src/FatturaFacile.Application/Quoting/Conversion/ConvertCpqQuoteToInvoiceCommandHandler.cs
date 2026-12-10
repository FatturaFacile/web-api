// <copyright file="ConvertCpqQuoteToInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Quoting.Conversion;

/// <summary>
/// Handles <see cref="ConvertCpqQuoteToInvoiceCommand"/> (Laravel "ConvertQuoteToInvoiceHandler"): only an accepted quote with a
/// customer record and a billable line converts; a quote already converted into an invoice answers with that invoice and one
/// converted into a sales order is refused (422).
/// </summary>
/// <param name="quotes">The quotes.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="issuer">The invoice issuer.</param>
/// <param name="completion">The invoice completion.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="user">The current user.</param>
public sealed class ConvertCpqQuoteToInvoiceCommandHandler(
    IRepository<CpqQuote> quotes,
    IRepository<Invoice> invoices,
    InvoiceIssuer issuer,
    InvoiceCompletion completion,
    QuoteAuditTrail audit,
    ICurrentUserService user) : IRequestHandler<ConvertCpqQuoteToInvoiceCommand, CpqInvoiceConversionDto>
{
    private const string Event = "invoiced_from_cpq_quote";

    /// <inheritdoc/>
    public Task<CpqInvoiceConversionDto> Handle(ConvertCpqQuoteToInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static InvoiceLineDraft ToDraft(CpqBillableLine line) =>
        new(line.Description, line.Quantity, line.UnitPrice, line.TaxRate) { ProductId = line.ProductId, Uom = line.Uom };

    private static string Notes(CpqQuote quote, string label) =>
        $"{label} from quote {quote.QuoteNumber}; signed proposal SHA-256 {quote.SignedDocumentHash}"
        + (quote.PaymentTerms is null ? string.Empty : $"; payment terms: {quote.PaymentTerms}");

    private async Task<CpqInvoiceConversionDto> HandleCoreAsync(ConvertCpqQuoteToInvoiceCommand command, CancellationToken cancellationToken)
    {
        var quote = await quotes.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.Quote();
        if (quote.ConvertedInvoiceId is { } existingId)
        {
            var existing = await invoices.GetByIdAsync(existingId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Invoice), existingId);
            return new CpqInvoiceConversionDto(existing.Id, existing.InvoiceNumber, existing.IsDeposit);
        }

        if (quote.ConvertedSalesOrderId is not null)
        {
            throw QuotingErrors.ConvertedToOrder(quote.QuoteNumber);
        }

        if (!string.Equals(quote.Status, CpqQuoteStatuses.Accepted, StringComparison.Ordinal))
        {
            throw QuotingErrors.NotAcceptedYet(quote.QuoteNumber, quote.Status);
        }

        var contactId = quote.ContactId ?? throw QuotingErrors.WithoutCustomer();
        var percent = command.DownPaymentPercent.Value;
        var isDeposit = percent is not null;
        IReadOnlyList<InvoiceLineDraft> drafts = percent is { } down
            ? [.. QuoteBillableLines.DownPayment(quote, down).Select(l => new InvoiceLineDraft(l.Description, 1m, l.Amount, l.TaxRate))]
            : [.. QuoteBillableLines.Of(quote).Select(ToDraft)];
        if (drafts.Count == 0)
        {
            throw QuotingErrors.NoBillableLine();
        }

        var (today, _) = await issuer.TodayAndDueAsync(cancellationToken).ConfigureAwait(false);
        var label = percent is { } share ? "Down payment " + share.ToString("0.####", CultureInfo.InvariantCulture) + "%" : "Invoice";
        var invoice = await issuer.IssueAsync(
            contactId,
            InvoiceTypes.Standard,
            today,
            quote.Currency,
            created =>
            {
                created.SetNotes(Notes(quote, label));
                if (isDeposit)
                {
                    created.MarkDeposit();
                }
            },
            drafts,
            cancellationToken).ConfigureAwait(false);

        quote.MarkConvertedToInvoice(invoice.Id);
        quotes.Update(quote);
        _ = await audit.RecordAsync(quote, "converted_to_invoice", user.UserId?.ToString(), ipAddress: null, new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["down_payment_percent"] = percent }, cancellationToken).ConfigureAwait(false);
        _ = await completion.CompleteAsync(invoice, Event, quote.Id, cancellationToken).ConfigureAwait(false);
        return new CpqInvoiceConversionDto(invoice.Id, invoice.InvoiceNumber, invoice.IsDeposit);
    }
}
