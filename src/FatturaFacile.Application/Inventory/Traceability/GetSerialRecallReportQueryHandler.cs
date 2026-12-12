// <copyright file="GetSerialRecallReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// Handles <see cref="GetSerialRecallReportQuery"/>.
/// </summary>
/// <param name="access">The recall permission check.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="items">The stock items.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="lotReports">The lot recall report builder.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSerialRecallReportQueryHandler(
    LotRecallAccess access,
    IRepository<StockSerialNumber> serials,
    IRepository<StockLot> lots,
    IRepository<StockItem> items,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<Invoice> invoices,
    IRepository<Contact> contacts,
    LotRecallReportBuilder lotReports,
    IDateTimeProvider clock)
    : IRequestHandler<GetSerialRecallReportQuery, SerialRecallReportDto>
{
    private static readonly string[] OnHandStatuses = [StockSerialNumber.InStock, StockSerialNumber.Reserved];

    /// <inheritdoc/>
    public Task<SerialRecallReportDto> Handle(GetSerialRecallReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SerialRecallReportDto> HandleCoreAsync(GetSerialRecallReportQuery query, CancellationToken cancellationToken)
    {
        await access.EnsureAllowedAsync(cancellationToken).ConfigureAwait(false);
        var serial = await serials.GetByIdAsync(query.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockSerialNumber), query.Id);
        var item = await items.GetByIdAsync(serial.StockItemId, cancellationToken).ConfigureAwait(false);
        var lot = serial.LotId is { } lotId ? await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false) : null;
        var report = lot is null ? null : await lotReports.BuildAsync(lot, LotRecallOptions.ReportOnly, cancellationToken).ConfigureAwait(false);
        return new SerialRecallReportDto(
            "serial",
            serial.Id,
            serial.SerialNumber,
            item?.Sku,
            item?.Name,
            serial.Status,
            string.IsNullOrEmpty(serial.ComplianceStatus) ? StockLot.ComplianceReleased : serial.ComplianceStatus,
            serial.BlockReason,
            OnHandStatuses.Contains(serial.Status, StringComparer.Ordinal) ? 1m : 0m,
            serial.SalesDeliveryNoteId is null ? 0m : 1m,
            clock.UtcNow,
            await DeliveryAsync(serial, cancellationToken).ConfigureAwait(false),
            report);
    }

    private async Task<SerialRecallDeliveryDto?> DeliveryAsync(StockSerialNumber serial, CancellationToken cancellationToken)
    {
        if (serial.SalesDeliveryNoteId is not { } noteId || await deliveryNotes.GetByIdAsync(noteId, cancellationToken).ConfigureAwait(false) is not { } note)
        {
            return null;
        }

        var customerId = serial.ContactId ?? note.ContactId;
        var customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false);
        var invoice = serial.InvoiceId is { } invoiceId ? await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) : null;
        return new SerialRecallDeliveryDto(
            customerId,
            customer?.DisplayName ?? "Customer",
            customer?.VatNumber,
            customer?.Email,
            note.Id,
            note.DdtNumber,
            note.Date,
            note.Status,
            invoice?.Id,
            invoice?.InvoiceNumber,
            invoice?.Date);
    }
}
