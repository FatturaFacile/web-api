// <copyright file="CashFlowTrendWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Money in (customer payments by payment date) against money out (paid supplier invoices by due date, credit notes
/// excluded) for the latest months, current month included.
/// </summary>
/// <param name="payments">The customer payments.</param>
/// <param name="supplierInvoices">The supplier invoices.</param>
/// <param name="context">The clock and the currency.</param>
public sealed class CashFlowTrendWidget(IRepository<InvoicePayment> payments, IRepository<PassiveInvoice> supplierInvoices, DashboardContext context) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "cash_flow_trend";

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "Cash flow";

    /// <inheritdoc/>
    public override string Description => "Money in against money out over the latest months.";

    /// <inheritdoc/>
    public override string Type => "line_chart";

    /// <inheritdoc/>
    public override int DefaultWidth => 8;

    /// <inheritdoc/>
    public override int DefaultHeight => 4;

    /// <inheritdoc/>
    public override IReadOnlyList<WidgetOption> Options { get; } = [WidgetOption.Number("months", 2, 12, 6)];

    /// <inheritdoc/>
    public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken) =>
        GetCoreAsync((int)Resolve(settings)["months"], cancellationToken);

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string Bucket(DateOnly date) => date.ToString("yyyy-MM", CultureInfo.InvariantCulture);

    private async Task<object> GetCoreAsync(int months, CancellationToken cancellationToken)
    {
        var today = context.Today;
        var first = new DateOnly(today.Year, today.Month, 1).AddMonths(-(months - 1));
        var last = first.AddMonths(months).AddDays(-1);
        var received = await payments.ListAsync(
            p => p.Type == InvoicePayment.TypePayment && p.PaidAt >= first && p.PaidAt <= last,
            cancellationToken).ConfigureAwait(false);
        var inflow = received.GroupBy(p => Bucket(p.PaidAt), StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Sum(p => p.Amount), StringComparer.Ordinal);
        var paid = await supplierInvoices.ListAsync(
            i => i.PaymentStatus == PassiveInvoiceStatuses.Paid
                && i.DocumentType != PassiveInvoiceStatuses.CreditNoteDocumentType
                && (i.DueDate ?? i.Date) >= first
                && (i.DueDate ?? i.Date) <= last,
            cancellationToken).ConfigureAwait(false);
        var outflow = paid.GroupBy(i => Bucket(i.DueDate ?? i.Date), StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Sum(i => i.TotalAmount), StringComparer.Ordinal);
        var series = new List<Dictionary<string, object?>>(months);
        for (var month = first; month <= last; month = month.AddMonths(1))
        {
            var key = Bucket(month);
            var money = Round(inflow.GetValueOrDefault(key));
            var spent = Round(outflow.GetValueOrDefault(key));
            series.Add(new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["month"] = key,
                ["inflow"] = money,
                ["outflow"] = spent,
                ["net"] = Round(money - spent),
            });
        }

        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["currency"] = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            ["months"] = series,
            ["total_inflow"] = Round(series.Sum(s => (decimal)s["inflow"]!)),
            ["total_outflow"] = Round(series.Sum(s => (decimal)s["outflow"]!)),
        };
    }
}
