// <copyright file="ConvertProformaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="ConvertProformaCommand"/> (Laravel "ConvertToInvoice::fromProforma"): only a proforma can be
/// converted, and only once. The invoice is numbered on the invoice series, dated today on the calendar of the company,
/// carries the lines of the proforma and is issued at once; the Italian fiscal data of the proforma (withholding, pension
/// fund, stamp duty, declaration of intent) are not part of this API yet.
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="lines">The line store.</param>
/// <param name="issuer">The service that numbers and issues a document.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="completion">The service that completes the creation of an invoice.</param>
public sealed class ConvertProformaCommandHandler(
    IRepository<Invoice> invoices,
    InvoiceLineStore lines,
    InvoiceIssuer issuer,
    ITenantCalendar calendar,
    InvoiceCompletion completion)
    : IRequestHandler<ConvertProformaCommand, InvoiceDto>
{
    /// <inheritdoc/>
    public Task<InvoiceDto> Handle(ConvertProformaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private static InvoiceLineDraft ToDraft(InvoiceItem item) =>
        new(item.Description, item.Quantity, item.UnitPrice, item.TaxRate, item.DiscountPercentage) { ProductId = item.ProductId };

    private async Task<InvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var proforma = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        if (!proforma.IsProforma)
        {
            throw RequestValidationException.ForField("invoice", "Only proforma invoices can be converted.");
        }

        if (await invoices.AnyAsync(i => i.ProformaId == id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("invoice", "This proforma has already been converted.");
        }

        var stored = await lines.ListAsync(id, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var invoice = await issuer.IssueAsync(
            proforma.ContactId,
            InvoiceTypes.Standard,
            today,
            proforma.Currency,
            created =>
            {
                created.SetFiscalFlags(proforma.Jurisdiction, proforma.SplitPayment, proforma.ReverseCharge);
                created.SetPaymentDetails(paymentTermId: null, proforma.PaymentMethod, proforma.PaymentTerms);
                created.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proforma.Id, relatedInvoiceId: null);
                created.SetNotes(proforma.Notes);
                created.SetFiscalOptions(proforma.StampDutyApplied, proforma.StampDutyCharged, proforma.EnasarcoEnabled, proforma.EnasarcoAgentType);
                created.SetVatNature(proforma.VatNature);
                created.LinkDeclaration(proforma.DeclarationOfIntentId);
                if (proforma.ExchangeRateSource is { } rateSource)
                {
                    created.SetExchangeRate(proforma.ExchangeRate, rateSource);
                }
            },
            [.. stored.Select(ToDraft)],
            cancellationToken).ConfigureAwait(false);
        return await completion.CompleteAsync(invoice, "converted_from_proforma", proforma.Id, cancellationToken).ConfigureAwait(false);
    }
}
