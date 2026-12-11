// <copyright file="RmaPreparer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Checks a return authorisation (Laravel "RmaService::prepare"): the customer, the source document, the return window, the
/// reasons and the lines against what the source lines sold less what other returns already took back.
/// </summary>
/// <param name="contacts">The customers.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The invoice lines.</param>
/// <param name="salesOrders">The sales orders.</param>
/// <param name="salesOrderItems">The sales order lines.</param>
/// <param name="products">The products.</param>
/// <param name="reasons">The reason codes.</param>
/// <param name="settings">The settings of the returns.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="returned">The quantities other returns took back.</param>
/// <param name="calendar">The calendar of the company.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The preparer reads the customer, the source documents, the products, the reasons and the quantities already returned.")]
public sealed class RmaPreparer(
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesOrder> salesOrders,
    IRepository<SalesOrderItem> salesOrderItems,
    IRepository<CatalogProduct> products,
    IRepository<ReturnReasonCode> reasons,
    ReturnsSettingsProvider settings,
    ReturnsApprovalAccess access,
    RmaReturnedQuantities returned,
    ITenantCalendar calendar)
{
    /// <summary>
    /// Checks a return and prices its lines from the source lines.
    /// </summary>
    /// <param name="draft">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The day of the request, whether the window was overridden and the priced lines.</returns>
    public Task<PreparedRma> PrepareAsync(RmaDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return PrepareCoreAsync(draft, cancellationToken);
    }

    /// <summary>
    /// Requires that a reason code exists and is active.
    /// </summary>
    /// <param name="code">The reason code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the code is checked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The code is unknown or inactive.</exception>
    public Task EnsureReasonAsync(string code, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(code);
        return EnsureReasonCoreAsync(code, line: null, cancellationToken);
    }

    private static Source Pricing(Guid? productId, string description, decimal quantity, decimal unitPrice, decimal discount) =>
        new(productId, description, quantity, ReturnEligibilityCalculator.Fourth(unitPrice * (1m - (discount / 100m))));

    private static bool IsReturnable([NotNullWhen(true)] Invoice? invoice, Guid contactId) =>
        invoice is not null && invoice.ContactId == contactId && !invoice.IsCreditNote && !invoice.IsProforma;

    private async Task<PreparedRma> PrepareCoreAsync(RmaDraft draft, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(c => c.Id == draft.ContactId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownCustomer();
        }

        var setting = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        await EnsureReasonCoreAsync(draft.ReasonCode, line: null, cancellationToken).ConfigureAwait(false);
        var invoice = await FindInvoiceAsync(draft, cancellationToken).ConfigureAwait(false);
        var order = await FindOrderAsync(draft, cancellationToken).ConfigureAwait(false);
        if (invoice is null && order is null)
        {
            throw ReturnsErrors.NoSource();
        }

        var requestedOn = draft.RequestedOn ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var window = setting.ReturnWindowDays > 0 ? setting.ReturnWindowDays : ReturnsSetting.DefaultWindowDays;
        var outside = (invoice?.Date ?? order!.Date).AddDays(window) < requestedOn;
        if (outside)
        {
            if (!draft.OverrideWindow)
            {
                throw ReturnsErrors.WindowPassed(window);
            }

            if (!await access.IsApproverAsync(cancellationToken).ConfigureAwait(false))
            {
                throw ReturnsErrors.OverrideRefused();
            }
        }

        var lines = new List<PreparedRmaLine>(draft.Lines.Count);
        var requested = new Dictionary<Guid, decimal>();
        for (var index = 0; index < draft.Lines.Count; index++)
        {
            lines.Add(await PrepareLineAsync(draft, invoice, order, index, requested, cancellationToken).ConfigureAwait(false));
        }

        return new PreparedRma(requestedOn, outside, lines);
    }

    private async Task<PreparedRmaLine> PrepareLineAsync(RmaDraft draft, Invoice? invoice, SalesOrder? order, int index, Dictionary<Guid, decimal> requested, CancellationToken cancellationToken)
    {
        var line = draft.Lines[index];
        var quantity = ReturnEligibilityCalculator.Fourth(line.Quantity);
        var (itemId, field, source) = line switch
        {
            { InvoiceItemId: { } id } => (id, "invoice_item_id", invoice is null ? null : await ReadInvoiceItemAsync(invoice, id, cancellationToken).ConfigureAwait(false)),
            { SalesOrderItemId: { } id } => (id, "sales_order_item_id", order is null ? null : await ReadOrderItemAsync(order, id, cancellationToken).ConfigureAwait(false)),
            _ => throw ReturnsErrors.LineWithoutSource(index),
        };
        if (source is not { ProductId: { } productId })
        {
            throw ReturnsErrors.LineOutsideSource(index, field);
        }

        requested[itemId] = requested.GetValueOrDefault(itemId) + quantity;
        var already = await returned.OfAsync(line.InvoiceItemId, line.InvoiceItemId is null ? line.SalesOrderItemId : null, draft.ExceptRmaId, cancellationToken).ConfigureAwait(false);
        var available = source.Quantity - already;
        if (requested[itemId] > available)
        {
            throw ReturnsErrors.TooMuchReturned(index, ReturnEligibilityCalculator.Fourth(Math.Max(0m, available)), source.Description);
        }

        if (!string.IsNullOrEmpty(line.ReasonCode))
        {
            await EnsureReasonCoreAsync(line.ReasonCode, index, cancellationToken).ConfigureAwait(false);
        }

        await EnsureProductAsync(productId, index, field, cancellationToken).ConfigureAwait(false);
        return new PreparedRmaLine(line.InvoiceItemId, line.InvoiceItemId is null ? line.SalesOrderItemId : null, productId, source.Description, quantity, source.UnitPrice, line.SerialNumber, line.LotNumber, line.ReasonCode);
    }

    private async Task<Source?> ReadInvoiceItemAsync(Invoice invoice, Guid itemId, CancellationToken cancellationToken)
    {
        var item = (await invoiceItems.ListAsync(i => i.Id == itemId && i.InvoiceId == invoice.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return item is null ? null : Pricing(item.ProductId, item.Description, item.Quantity, item.UnitPrice, item.DiscountPercentage);
    }

    private async Task<Source?> ReadOrderItemAsync(SalesOrder order, Guid itemId, CancellationToken cancellationToken)
    {
        var item = (await salesOrderItems.ListAsync(i => i.Id == itemId && i.SalesOrderId == order.Id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return item is null ? null : Pricing(item.ProductId, item.Description, item.Quantity, item.UnitPrice, item.DiscountPercentage);
    }

    private async Task<Invoice?> FindInvoiceAsync(RmaDraft draft, CancellationToken cancellationToken)
    {
        if (draft.InvoiceId is not { } id)
        {
            return null;
        }

        var invoice = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return IsReturnable(invoice, draft.ContactId) ? invoice : throw ReturnsErrors.InvoiceUnknown();
    }

    private async Task EnsureProductAsync(Guid productId, int index, string field, CancellationToken cancellationToken)
    {
        if (!await products.AnyAsync(p => p.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.LineOutsideSource(index, field);
        }
    }

    private async Task<SalesOrder?> FindOrderAsync(RmaDraft draft, CancellationToken cancellationToken)
    {
        if (draft.SalesOrderId is not { } id)
        {
            return null;
        }

        var order = await salesOrders.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return order is null || order.ContactId != draft.ContactId ? throw ReturnsErrors.OrderUnknown() : order;
    }

    private async Task EnsureReasonCoreAsync(string code, int? line, CancellationToken cancellationToken)
    {
        _ = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!await reasons.AnyAsync(r => r.Code == code && r.IsActive, cancellationToken).ConfigureAwait(false))
        {
            throw line is { } index ? ReturnsErrors.UnknownLineReason(index, code) : ReturnsErrors.UnknownReason(code);
        }
    }

    private sealed record Source(Guid? ProductId, string Description, decimal Quantity, decimal UnitPrice);
}
