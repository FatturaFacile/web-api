// <copyright file="TopSellingProductsWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Best sellers of the current month by quantity, from invoices (credit notes subtract, proformas ignored) or from
/// confirmed sales orders (drafts and cancelled orders ignored), which suits shops without invoicing.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="invoiceItems">The lines of the invoices.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The lines of the sales orders.</param>
/// <param name="context">The clock and the currency.</param>
public sealed class TopSellingProductsWidget(
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceItems,
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    DashboardContext context) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "top_selling_products";

    /// <summary>The documents the sales are read from.</summary>
    public static readonly IReadOnlyList<string> Sources = ["invoices", "orders"];

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "Top selling products";

    /// <inheritdoc/>
    public override string Description => "Best sellers of the current month.";

    /// <inheritdoc/>
    public override string Type => "bar_chart";

    /// <inheritdoc/>
    public override int DefaultWidth => 4;

    /// <inheritdoc/>
    public override int DefaultHeight => 4;

    /// <inheritdoc/>
    public override IReadOnlyList<WidgetOption> Options { get; } =
    [
        WidgetOption.Number("limit", 1, 20, 5),
        WidgetOption.OneOf("source", Sources, "invoices"),
    ];

    /// <inheritdoc/>
    public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken)
    {
        var resolved = Resolve(settings);
        return GetCoreAsync((int)resolved["limit"], (string)resolved["source"], cancellationToken);
    }

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Present(ProductSales sales) =>
        new(StringComparer.Ordinal)
        {
            ["product_id"] = sales.ProductId,
            ["sku"] = null,
            ["name"] = sales.Name,
            ["quantity"] = Math.Round(sales.Quantity, 4, MidpointRounding.AwayFromZero),
            ["revenue"] = Math.Round(sales.Revenue, 2, MidpointRounding.AwayFromZero),
        };

    private static ProductSales Combine(IGrouping<Guid, ProductSales> group) =>
        new(group.Key, group.First().Name, group.Sum(l => l.Quantity), group.Sum(l => l.Revenue));

    private static IReadOnlyList<ProductSales> Total(IReadOnlyList<ProductSales> lines) =>
        [.. lines.GroupBy(l => l.ProductId).Select(Combine)];

    private async Task<IReadOnlyList<ProductSales>> FromInvoicesAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var documents = (await invoices.ListAsync(
            i => i.InvoiceType != InvoiceTypes.Proforma && i.Date >= from && i.Date <= to,
            cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var ids = documents.Keys.ToList();
        var lines = await invoiceItems.ListAsync(i => ids.Contains(i.InvoiceId) && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        var sold = new List<ProductSales>(lines.Count);
        foreach (var line in lines)
        {
            var sign = string.Equals(documents[line.InvoiceId].InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -1m : 1m;
            sold.Add(new ProductSales(line.ProductId!.Value, line.Description, sign * line.Quantity, sign * line.LineTotal));
        }

        return Total(sold);
    }

    private async Task<IReadOnlyList<ProductSales>> FromOrdersAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var documents = await orders.ListAsync(
            o => o.Status != SalesOrderStatus.Draft && o.Status != SalesOrderStatus.Cancelled && o.Date >= from && o.Date <= to,
            cancellationToken).ConfigureAwait(false);
        var ids = documents.Select(o => o.Id).ToList();
        var lines = await orderItems.ListAsync(i => ids.Contains(i.SalesOrderId) && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        return Total([.. lines.Select(l => new ProductSales(l.ProductId!.Value, l.Description, l.Quantity, l.LineTotal))]);
    }

    private async Task<object> GetCoreAsync(int limit, string source, CancellationToken cancellationToken)
    {
        var today = context.Today;
        var from = new DateOnly(today.Year, today.Month, 1);
        var to = from.AddMonths(1).AddDays(-1);
        var rows = string.Equals(source, "orders", StringComparison.Ordinal)
            ? await FromOrdersAsync(from, to, cancellationToken).ConfigureAwait(false)
            : await FromInvoicesAsync(from, to, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["currency"] = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            ["source"] = source,
            ["from"] = Iso(from),
            ["to"] = Iso(to),
            ["products"] = rows.OrderByDescending(r => r.Quantity).ThenBy(r => r.ProductId).Take(limit).Select(Present).ToList(),
        };
    }
}
