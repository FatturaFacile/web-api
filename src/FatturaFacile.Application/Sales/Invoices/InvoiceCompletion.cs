// <copyright file="InvoiceCompletion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Completes the creation of an invoice from another document: the timeline of the invoice records where it came from, the
/// unit of work saves everything that was tracked and the invoice is assembled for the response.
/// </summary>
/// <param name="events">The document timeline.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InvoiceCompletion(IDocumentEventRecorder events, InvoiceAssembler assembler, IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Records the event of the source, saves the changes and assembles the invoice.
    /// </summary>
    /// <param name="invoice">The invoice, tracked for insertion.</param>
    /// <param name="eventName">The name of the timeline event ("invoiced_from_order", ...).</param>
    /// <param name="sourceId">The document the invoice was created from.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved invoice with its contact and lines.</returns>
    public Task<InvoiceDto> CompleteAsync(Invoice invoice, string eventName, Guid sourceId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentException.ThrowIfNullOrWhiteSpace(eventName);
        return CompleteCoreAsync(invoice, eventName, sourceId, cancellationToken);
    }

    private async Task<InvoiceDto> CompleteCoreAsync(Invoice invoice, string eventName, Guid sourceId, CancellationToken cancellationToken)
    {
        await events.RecordAsync(
            DocumentTypes.Invoice,
            invoice.Id,
            eventName,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["source_id"] = sourceId },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(invoice, cancellationToken).ConfigureAwait(false);
    }
}
