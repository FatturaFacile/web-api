// <copyright file="PortalInvoiceMapper.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Portal.Documents;

/// <summary>
/// Shared projection and line-loading helpers for customer portal invoice queries.
/// </summary>
internal static class PortalInvoiceMapper
{
    /// <summary>Executes a grid-paginated invoice query and attaches ordered invoice line items.</summary>
    /// <param name="query">The filtered and ordered invoice query.</param>
    /// <param name="grid">The grid request.</param>
    /// <param name="gridQuery">The grid query engine.</param>
    /// <param name="invoiceItems">The invoice item repository.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The paginated or values grid result.</returns>
    public static async Task<GridResult<PortalInvoiceDto>> ExecuteGridAsync(
        IQueryable<Invoice> query,
        GridRequest grid,
        IGridQuery gridQuery,
        IRepository<InvoiceItem> invoiceItems,
        CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(
            query,
            PortalInvoiceListing.Columns,
            grid,
            rows => rows.Select(i => new PortalInvoiceDto(
                i.Id,
                i.InvoiceNumber,
                i.Date,
                i.DueDate,
                i.Currency,
                i.TotalNet,
                i.TotalTax,
                i.TotalGross,
                i.TotalPaid,
                i.PaymentStatus,
                i.PaymentStatus == InvoiceStatuses.Paid,
                i.Notes,
                Items: null)),
            cancellationToken).ConfigureAwait(false);

        if (result.Page is not { } page || page.Items.Count == 0)
        {
            return result;
        }

        var invoiceIds = page.Items.Select(i => i.Id).ToList();
        var items = await invoiceItems.ListAsync(item => invoiceIds.Contains(item.InvoiceId), cancellationToken).ConfigureAwait(false);
        var byInvoice = items
            .GroupBy(item => item.InvoiceId)
            .ToDictionary(
                g => g.Key,
                IReadOnlyList<PortalInvoiceItemDto> (g) => g.OrderBy(x => x.Position)
                    .Select(x => new PortalInvoiceItemDto(
                        x.Id,
                        x.Description,
                        x.Quantity,
                        x.UnitPrice,
                        x.TaxRate,
                        x.LineTotal))
                    .ToList());

        return result.Map(dto => dto with
        {
            Items = byInvoice.GetValueOrDefault(dto.Id, []),
        });
    }
}
