// <copyright file="CustomerReturnAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Returns.Warranties;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.CustomerReturns;

/// <summary>
/// Builds the views of customer returns with their lines and the names of their customers and source documents.
/// </summary>
/// <param name="lines">The lines of the returns.</param>
/// <param name="contacts">The customers.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
public sealed class CustomerReturnAssembler(
    IRepository<CustomerReturnLine> lines,
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    IRepository<DeliveryNote> deliveryNotes)
{
    /// <summary>
    /// Builds the views of customer returns, in the order given.
    /// </summary>
    /// <param name="returns">The returns.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<CustomerReturnDto>> BuildAsync(IReadOnlyCollection<CustomerReturn> returns, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(returns);
        return BuildCoreAsync(returns, cancellationToken);
    }

    private static CustomerReturnDto Build(CustomerReturn r, string? customerName, Invoice? invoice, DeliveryNote? note, IReadOnlyList<CustomerReturnLineDto> lines) =>
        new(
            r.Id,
            r.RmaNumber,
            r.RmaBarcode,
            r.ReturnTrackingNumber,
            r.Carrier,
            r.Status,
            r.Channel,
            r.ContactId,
            customerName,
            r.InvoiceId,
            invoice?.InvoiceNumber,
            invoice?.Date,
            r.DeliveryNoteId,
            note?.DdtNumber,
            r.SalesOrderId,
            r.WarehouseId,
            r.ReasonCode,
            r.RequestedOn,
            r.WithinReturnWindow,
            r.WithinWarrantyWindow,
            r.WindowOverridden,
            r.DaysSincePurchase,
            r.RestockingFeeApplicable,
            r.RestockingFeePercent,
            r.RestockingFeeAmount,
            r.GrossReturnAmount,
            r.NetRefundableAmount,
            r.PhotoUrls,
            r.CustomerNotes,
            r.InternalNotes,
            r.ResolutionType,
            r.CreditNoteId,
            r.CreditNoteReference,
            r.ApprovedAt,
            r.ReceivedAt,
            r.InspectedAt,
            r.ResolvedAt,
            r.ClosedAt,
            r.RejectedAt,
            r.RejectionReason,
            lines,
            r.CreatedAt,
            r.UpdatedAt);

    private async Task<IReadOnlyList<CustomerReturnDto>> BuildCoreAsync(IReadOnlyCollection<CustomerReturn> returns, CancellationToken cancellationToken)
    {
        var ids = returns.Select(r => r.Id).ToList();
        var contactIds = returns.Select(r => r.ContactId).Distinct().ToList();
        var invoiceIds = returns.Where(r => r.InvoiceId is not null).Select(r => r.InvoiceId!.Value).Distinct().ToList();
        var noteIds = returns.Where(r => r.DeliveryNoteId is not null).Select(r => r.DeliveryNoteId!.Value).Distinct().ToList();
        var lineRows = (await lines.ListAsync(l => ids.Contains(l.CustomerReturnId), cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .GroupBy(l => l.CustomerReturnId)
            .ToDictionary(g => g.Key, g => g.Select(CustomerReturnLineDto.From).ToList());
        var contactRows = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var invoiceRows = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var noteRows = (await deliveryNotes.ListAsync(n => noteIds.Contains(n.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(n => n.Id);
        return
        [
            .. returns.Select(r =>
            {
                _ = contactRows.TryGetValue(r.ContactId, out var contact);
                Invoice? invoice = null;
                DeliveryNote? note = null;
                _ = r.InvoiceId is { } invoiceId && invoiceRows.TryGetValue(invoiceId, out invoice);
                _ = r.DeliveryNoteId is { } noteId && noteRows.TryGetValue(noteId, out note);
                return Build(r, WarrantyAssembler.CustomerName(contact), invoice, note, lineRows.GetValueOrDefault(r.Id) ?? []);
            }),
        ];
    }
}
