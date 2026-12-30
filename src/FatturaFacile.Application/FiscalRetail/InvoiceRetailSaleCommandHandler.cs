// <copyright file="InvoiceRetailSaleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>
/// Issues the invoice of a till sale. When the closure of the session already booked the sale, its revenue and tax are
/// taken back from that booking, because the invoice books them.
/// </summary>
/// <param name="orders">The sales.</param>
/// <param name="orderLines">The sale lines.</param>
/// <param name="payments">The payments.</param>
/// <param name="sessions">The sessions.</param>
/// <param name="terminals">The tills.</param>
/// <param name="contacts">The customers.</param>
/// <param name="returns">The returns.</param>
/// <param name="documents">The commercial documents.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoicing">The invoice of the till.</param>
/// <param name="ledger">The till bookings.</param>
/// <param name="sequence">The lock of the till sales.</param>
/// <param name="calendar">The tenant calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one invoice, injected.")]
public sealed class InvoiceRetailSaleCommandHandler(
    IRepository<PosOrder> orders,
    IRepository<PosOrderLine> orderLines,
    IRepository<PosPaymentLine> payments,
    IRepository<PosSession> sessions,
    IRepository<PosTerminal> terminals,
    IRepository<Contact> contacts,
    IRepository<RetailReturn> returns,
    IRepository<CommercialDocument> documents,
    IRepository<Invoice> invoices,
    PosInvoicing invoicing,
    PosLedger ledger,
    IDocumentSequence sequence,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<InvoiceRetailSaleCommand, RetailSaleInvoiceDto>
{
    /// <inheritdoc/>
    public Task<RetailSaleInvoiceDto> Handle(InvoiceRetailSaleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RetailSaleInvoiceDto> HandleCoreAsync(InvoiceRetailSaleCommand request, CancellationToken cancellationToken)
    {
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        _ = await sequence.NextAsync(RetailReturnService.SaleLock, 0, cancellationToken).ConfigureAwait(false);
        var order = await orders.GetByIdAsync(request.PosSaleId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosOrder), request.PosSaleId);
        if (order.LinkedInvoiceId is { } existing)
        {
            var issued = await invoices.GetByIdAsync(existing, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(Invoice), existing);
            return new RetailSaleInvoiceDto(issued.Id, issued.InvoiceNumber, order.Id);
        }

        if (!PosOrderStatuses.IsSettled(order.Status)
            || await returns.AnyAsync(r => r.PosSaleId == order.Id, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException("pos_invoice_sale_not_invoiceable", "Only a completed sale without returns can be invoiced.");
        }

        // The takings of a documented sale are already in the corrispettivi: an invoice would declare them twice.
        var issuedFor = await documents.ListAsync(
            d => d.PosSaleId == order.Id && d.DocumentType == CommercialDocument.SaleType,
            cancellationToken).ConfigureAwait(false);

        // A void names the document it cancels, not the sale behind it.
        var issuedIds = issuedFor.Select(d => (Guid?)d.Id).ToList();
        var voids = await documents.ListAsync(
            d => d.DocumentType == CommercialDocument.VoidType && issuedIds.Contains(d.RelatedDocumentId),
            cancellationToken).ConfigureAwait(false);
        var voided = voids.Select(d => d.RelatedDocumentId).ToHashSet();
        if (issuedFor.Any(d => !voided.Contains(d.Id)))
        {
            throw new BusinessRuleViolationException("pos_invoice_sale_documented", "This sale has a commercial document: void it before invoicing the sale.");
        }

        var customer = await contacts.GetByIdAsync(request.ContactId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw new FieldRuleViolationException("pos_reference_not_found", "contact_id", "The selected record does not exist.");
        var session = (await sessions.GetByIdAsync(order.PosSessionId, cancellationToken).ConfigureAwait(false))!;
        var terminal = await terminals.GetByIdAsync(order.PosTerminalId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PosTerminal), order.PosTerminalId);
        var documentType = string.Equals(terminal.Jurisdiction, PosJurisdictions.Switzerland, StringComparison.Ordinal)
            ? PosDocumentTypes.SwissQrBill
            : PosDocumentTypes.FatturaPa;
        PosInvoicing.EnsureCustomerFits(documentType, customer);

        var lines = (await orderLines.ListAsync(l => l.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Position)
            .ToList();
        var paid = await payments.ListAsync(p => p.PosOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        if (PosSessionStatuses.IsFinal(session.Status) && session.JournalEntryId is not null)
        {
            // Booked before the sale changes: a first-use account is saved on its own.
            await ledger.ReclassifyAsync(order, customer.Id, lines, cancellationToken).ConfigureAwait(false);
        }

        var settlement = new PosSettlement(
            order.CashRoundingAdjustment,
            order.ChangeGiven,
            [.. paid.Select(p => new PosTender(p.TenderType, p.Amount, p.CashTendered, p.ChangeGiven, new PosPaymentInput(p.TenderType, p.Amount)))]);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var invoiceId = await invoicing.IssueAsync(
            new PosOrderDraft(session, terminal, customer, documentType, order.PriceListId, lines),
            settlement,
            order.OrderNumber!,
            today,
            cancellationToken).ConfigureAwait(false);
        order.LinkedInvoiceId = invoiceId;
        order.Status = PosOrderStatuses.Invoiced;
        order.CustomerId ??= customer.Id;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        var invoice = (await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false))!;
        return new RetailSaleInvoiceDto(invoice.Id, invoice.InvoiceNumber, order.Id);
    }
}
