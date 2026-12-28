// <copyright file="PosOrderPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Completes the API shape of orders with their lines, payments, conflicts and invoice.</summary>
/// <param name="lines">The order lines.</param>
/// <param name="payments">The payment lines.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PosOrderPresenter(IRepository<PosOrderLine> lines, IRepository<PosPaymentLine> payments, IRepository<Invoice> invoices, IMapper mapper)
{
    /// <summary>Writes the conflicts of an order for storage.</summary>
    /// <param name="conflicts">The conflicts.</param>
    /// <returns>The JSON, or null when there is none.</returns>
    public static string? Serialize(IReadOnlyList<PosConflictDto> conflicts)
    {
        ArgumentNullException.ThrowIfNull(conflicts);
        return conflicts.Count == 0 ? null : JsonSerializer.Serialize(conflicts);
    }

    /// <summary>Presents orders.</summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented orders, in the same order.</returns>
    public Task<IReadOnlyList<PosOrderDto>> PresentAsync(IReadOnlyList<PosOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return PresentCoreAsync(orders, cancellationToken);
    }

    /// <summary>Presents one order.</summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presented order.</returns>
    public async Task<PosOrderDto> PresentAsync(PosOrder order, CancellationToken cancellationToken) =>
        (await PresentAsync([order], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<PosOrderDto>> PresentCoreAsync(IReadOnlyList<PosOrder> orders, CancellationToken cancellationToken)
    {
        var ids = orders.Select(o => o.Id).ToArray();
        var rows = (await lines.ListAsync(l => ids.Contains(l.PosOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.PosOrderId);
        var paid = (await payments.ListAsync(p => ids.Contains(p.PosOrderId), cancellationToken).ConfigureAwait(false)).ToLookup(p => p.PosOrderId);
        var invoiceIds = orders.Select(o => o.LinkedInvoiceId).OfType<Guid>().ToArray();
        var found = invoiceIds.Length == 0
            ? []
            : (await invoices.ListAsync(i => invoiceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        PosOrderInvoiceDto? InvoiceOf(PosOrder order)
        {
            if (order.LinkedInvoiceId is not { } invoiceId || !found.TryGetValue(invoiceId, out var invoice))
            {
                return null;
            }

            var qrBill = string.Equals(order.DocumentType, PosDocumentTypes.SwissQrBill, StringComparison.Ordinal) ? $"/api/v1/sales/invoices/{invoice.Id:D}/qr-bill" : null;
            return new PosOrderInvoiceDto(invoice.Id, invoice.InvoiceNumber, qrBill);
        }

        return
        [
            .. orders.Select(order => mapper.Map<PosOrderDto>(order) with
            {
                PayableTotal = order.TotalGross + order.CashRoundingAdjustment,
                ConflictDetails = order.ConflictDetails is { } json ? JsonSerializer.Deserialize<List<PosConflictDto>>(json)! : [],
                Lines = [.. rows[order.Id].OrderBy(l => l.Position).Select(mapper.Map<PosOrderLineDto>)],
                Payments = [.. paid[order.Id].OrderBy(p => p.Id).Select(mapper.Map<PosPaymentDto>)],
                Invoice = InvoiceOf(order),
            }),
        ];
    }
}
