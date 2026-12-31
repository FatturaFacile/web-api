// <copyright file="PostInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Handles <see cref="PostInvoiceCommand"/>: the emission freezes the exchange rate, consumes the declaration of intent and fixes
/// the payment schedule and books the ledger entry (see <see cref="InvoiceEmission"/>).
/// </summary>
/// <param name="invoices">The invoice repository.</param>
/// <param name="emission">The service that issues a document.</param>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="lines">The line store.</param>
/// <param name="fiscal">The service that derives the fiscal charges.</param>
/// <param name="journal">The ledger poster, which creates the posting accounts first.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
/// <param name="sequence">The number series, for drafts with a provisional number.</param>
public sealed class PostInvoiceCommandHandler(
    IRepository<Invoice> invoices,
    InvoiceEmission emission,
    IDocumentEventRecorder events,
    InvoiceAssembler assembler,
    IUnitOfWork unitOfWork,
    InvoiceLineStore lines,
    InvoiceFiscalApplier fiscal,
    IInvoiceJournalPoster journal,
    IAcademyErpEventPublisher academy,
    IDocumentSequence sequence)
    : IRequestHandler<PostInvoiceCommand, InvoiceDto>
{
    /// <summary>
    /// The code of the business rule violation raised when the invoice is a proforma.
    /// </summary>
    public const string ProformaNotPostableCode = "invoice_proforma_not_postable";

    /// <summary>
    /// The code of the business rule violation raised when the invoice cannot move to posted from its status.
    /// </summary>
    public const string CannotBePostedCode = "invoice_cannot_be_posted";

    /// <inheritdoc />
    public Task<InvoiceDto> Handle(PostInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<InvoiceDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(Invoice), id);
        if (string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal))
        {
            return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
        }

        if (invoice.IsProforma)
        {
            throw new BusinessRuleViolationException(ProformaNotPostableCode, "A proforma cannot be posted: convert it into an invoice.");
        }

        if (!InvoiceStatuses.Machine.Allows(invoice.Status, InvoiceStatuses.Posted))
        {
            throw new BusinessRuleViolationException(
                CannotBePostedCode,
                $"Invoice in status [{invoice.Status}] cannot be posted.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = invoice.Status });
        }

        if (invoice.HasDraftNumber())
        {
            var number = await sequence.NextAsync(InvoiceTypes.SeriesOf(invoice.InvoiceType), invoice.Date.Year, cancellationToken).ConfigureAwait(false);
            invoice.AssignIssueNumber(number.Number, number.FiscalYear, number.SequentialNumber);
        }

        var stored = await lines.ListAsync(invoice.Id, cancellationToken).ConfigureAwait(false);
        await fiscal.ApplyAsync(invoice, [.. stored.Select(i => new InvoiceTaxLine(i.TaxRate, i.LineTotal))], cancellationToken).ConfigureAwait(false);
        await journal.PrepareAsync(invoice, stored, cancellationToken).ConfigureAwait(false);
        await emission.EmitAsync(invoice, stored, cancellationToken).ConfigureAwait(false);
        invoices.Update(invoice);
        await events.RecordAsync(DocumentTypes.Invoice, invoice.Id, "posted", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await academy.PublishAsync(
            AcademyErpEvents.InvoicePosted,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = invoice.Id, ["contact_id"] = invoice.ContactId },
            cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
