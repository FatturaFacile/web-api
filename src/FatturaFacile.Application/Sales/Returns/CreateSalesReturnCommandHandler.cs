// <copyright file="CreateSalesReturnCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.Returns;

/// <summary>
/// Handles <see cref="CreateSalesReturnCommand"/> (Laravel "SalesReturnService::create"): the source must be an issued delivery
/// note or a posted invoice that is not a proforma or a credit note, the documents given must belong to one customer, and the
/// lines are priced as they were sold and limited to what other returns left.
/// </summary>
/// <param name="notes">The delivery note repository.</param>
/// <param name="invoices">The invoice repository.</param>
/// <param name="resolver">The line resolver.</param>
/// <param name="registrar">The service that numbers and creates the return.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSalesReturnCommandHandler(
    IRepository<DeliveryNote> notes,
    IRepository<Invoice> invoices,
    SalesReturnLineResolver resolver,
    SalesReturnRegistrar registrar,
    ITenantCalendar calendar,
    SalesReturnAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSalesReturnCommand, SalesReturnDto>
{
    /// <summary>
    /// The error key of the delivery note.
    /// </summary>
    public const string NoteField = "delivery_note_id";

    /// <summary>
    /// The error key of the invoice.
    /// </summary>
    public const string InvoiceField = "invoice_id";

    /// <inheritdoc/>
    public Task<SalesReturnDto> Handle(CreateSalesReturnCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void AssertSources(DeliveryNote? deliveryNote, Invoice? salesInvoice)
    {
        if (deliveryNote is null && salesInvoice is null)
        {
            throw RequestValidationException.ForField(NoteField, "State the delivery note or the invoice the goods came with.");
        }

        if (deliveryNote is { IsIssued: false })
        {
            throw RequestValidationException.ForField(NoteField, "Only an issued delivery note can be returned.");
        }

        if (salesInvoice is not null && (!string.Equals(salesInvoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal) || salesInvoice.IsProforma || salesInvoice.IsCreditNote))
        {
            throw RequestValidationException.ForField(InvoiceField, "Only a posted invoice can be returned.");
        }

        if (deliveryNote is not null && salesInvoice is not null && deliveryNote.ContactId != salesInvoice.ContactId)
        {
            throw RequestValidationException.ForField(InvoiceField, "The delivery note and the invoice belong to different customers.");
        }
    }

    private async Task<SalesReturnDto> HandleCoreAsync(CreateSalesReturnCommand command, CancellationToken cancellationToken)
    {
        var note = command.DeliveryNoteId.Value is { } noteId
            ? await notes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(DeliveryNote), noteId)
            : null;
        var invoice = command.InvoiceId.Value is { } invoiceId
            ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(Invoice), invoiceId)
            : null;
        AssertSources(note, invoice);
        var date = command.Date.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var lines = await resolver.ResolveAsync(command.Items.Value!, note, invoice, cancellationToken).ConfigureAwait(false);
        var created = await registrar.RegisterAsync(note, invoice, date, command.Reason.Value!, command.Notes.Value, lines, cancellationToken).ConfigureAwait(false);
        if (command.WarehouseId.Value is { } warehouseId)
        {
            created.SetSources(created.SalesOrderId, created.DeliveryNoteId, created.InvoiceId, warehouseId);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(created, cancellationToken).ConfigureAwait(false);
    }
}
