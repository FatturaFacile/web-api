// <copyright file="InvoiceLineStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Reads and writes the lines of an invoice and computes the document totals from them.
/// </summary>
/// <param name="items">The line repository.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class InvoiceLineStore(IRepository<InvoiceItem> items, ITenantProvider tenants)
{
    /// <summary>
    /// Lists the lines of an invoice in the order they were written.
    /// </summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public async Task<IReadOnlyList<InvoiceItem>> ListAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var rows = await items.ListAsync(i => i.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(i => i.Position).ThenBy(i => i.Id)];
    }

    /// <summary>
    /// Writes the lines of a new invoice and stores the computed totals on it.
    /// </summary>
    /// <param name="invoice">The invoice (tracked for insertion).</param>
    /// <param name="drafts">The resolved lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The totals stored on the invoice.</returns>
    public Task<DocumentTotals> WriteAsync(Invoice invoice, IReadOnlyList<InvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(drafts);
        return WriteCoreAsync(invoice, drafts, cancellationToken);
    }

    private static InvoiceItem Build(Guid invoiceId, Guid? tenant, InvoiceLineDraft draft, decimal lineNet)
    {
        var item = new InvoiceItem(invoiceId, draft.Description, draft.Quantity, draft.UnitPrice, draft.TaxRate);
        item.AssignTenant(tenant);
        item.SetProduct(draft.ProductId);
        item.SetAmounts(draft.DiscountPercentage, lineNet);
        item.SetSources(draft.SalesOrderItemId, draft.DeliveryNoteItemId, draft.DeductedInvoiceItemId);
        item.SetUom(draft.Uom);
        item.SetCustoms(draft.TaricCode, draft.CountryOfOrigin, draft.OriginType, draft.MadeInLabel);
        item.SetCompetencePeriod(draft.CompetenceStartDate, draft.CompetenceEndDate);
        return item;
    }

    private async Task<DocumentTotals> WriteCoreAsync(Invoice invoice, IReadOnlyList<InvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        var priced = drafts.Select(d => d.ToPricedLine()).ToList();
        var lineNets = DocumentTotalsCalculator.LineNets(priced);
        var totals = DocumentTotalsCalculator.Calculate(priced);
        var tenant = invoice.TenantId ?? tenants.TenantId;
        for (var index = 0; index < drafts.Count; index++)
        {
            var item = Build(invoice.Id, tenant, drafts[index], lineNets[index]);
            item.SetPosition(index);
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }

        invoice.SetTotals(totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return totals;
    }
}
