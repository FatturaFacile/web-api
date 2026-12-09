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
    /// Stores on a new invoice the totals of the lines it is about to receive, without tracking them yet.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="drafts">The resolved lines.</param>
    /// <returns>The rate and net amount of every line.</returns>
    public static IReadOnlyList<InvoiceTaxLine> Price(Invoice invoice, IReadOnlyList<InvoiceLineDraft> drafts)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(drafts);
        var priced = drafts.Select(d => d.ToPricedLine()).ToList();
        var totals = DocumentTotalsCalculator.Calculate(priced);
        invoice.SetTotals(totals.Subtotal, totals.DiscountTotal, totals.TotalNet, totals.TotalTax, totals.TotalGross);
        return [.. priced.Select(line => new InvoiceTaxLine(line.TaxRate, DocumentTotalsCalculator.LineNet(line)))];
    }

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

    /// <summary>
    /// Builds the lines of an invoice without tracking them, so the document can be checked before anything is staged.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <param name="drafts">The resolved lines.</param>
    /// <returns>The lines in their order.</returns>
    public IReadOnlyList<InvoiceItem> Compose(Invoice invoice, IReadOnlyList<InvoiceLineDraft> drafts)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(drafts);
        var lineNets = DocumentTotalsCalculator.LineNets([.. drafts.Select(d => d.ToPricedLine())]);
        var tenant = invoice.TenantId ?? tenants.TenantId;
        return
        [
            .. drafts.Select((draft, index) =>
            {
                var item = Build(invoice.Id, tenant, draft, lineNets[index]);
                item.SetPosition(index);
                return item;
            }),
        ];
    }

    /// <summary>
    /// Tracks the lines of a new invoice without changing its totals.
    /// </summary>
    /// <param name="composed">The lines built by <see cref="Compose"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the lines are tracked.</returns>
    public Task StageAsync(IReadOnlyList<InvoiceItem> composed, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(composed);
        return StageCoreAsync(composed, cancellationToken);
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

    private async Task StageCoreAsync(IReadOnlyList<InvoiceItem> composed, CancellationToken cancellationToken)
    {
        foreach (var item in composed)
        {
            await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<DocumentTotals> WriteCoreAsync(Invoice invoice, IReadOnlyList<InvoiceLineDraft> drafts, CancellationToken cancellationToken)
    {
        await StageCoreAsync(Compose(invoice, drafts), cancellationToken).ConfigureAwait(false);
        _ = Price(invoice, drafts);
        return DocumentTotalsCalculator.Calculate([.. drafts.Select(d => d.ToPricedLine())]);
    }
}
