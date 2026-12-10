// <copyright file="RevenueKpiWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// The net invoiced amount of a period (credit notes subtract, proformas are ignored) compared with the previous period.
/// </summary>
/// <param name="invoices">The invoices.</param>
/// <param name="context">The clock and the currency.</param>
public sealed class RevenueKpiWidget(IRepository<Invoice> invoices, DashboardContext context) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "revenue_kpi";

    /// <summary>The periods the widget can show.</summary>
    public static readonly IReadOnlyList<string> Periods = ["current_month", "previous_month", "current_quarter", "current_year", "last_30_days"];

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "Revenue";

    /// <inheritdoc/>
    public override string Description => "Net invoiced amount of the selected period compared with the previous one.";

    /// <inheritdoc/>
    public override string Type => "kpi_card";

    /// <inheritdoc/>
    public override int DefaultWidth => 4;

    /// <inheritdoc/>
    public override int DefaultHeight => 3;

    /// <inheritdoc/>
    public override IReadOnlyList<WidgetOption> Options { get; } = [WidgetOption.OneOf("period", Periods, "current_month")];

    /// <summary>Gets the selected period and the one right before it.</summary>
    /// <param name="period">The period.</param>
    /// <param name="today">Today.</param>
    /// <returns>The current range and the previous range, both inclusive.</returns>
    public static ((DateOnly From, DateOnly To) Current, (DateOnly From, DateOnly To) Previous) Ranges(string period, DateOnly today)
    {
        if (string.Equals(period, "last_30_days", StringComparison.Ordinal))
        {
            var from = today.AddDays(-29);
            return ((from, today), (from.AddDays(-30), from.AddDays(-1)));
        }

        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var start = period switch
        {
            "previous_month" => monthStart.AddMonths(-1),
            "current_quarter" => new DateOnly(today.Year, ((today.Month - 1) / 3 * 3) + 1, 1),
            "current_year" => new DateOnly(today.Year, 1, 1),
            _ => monthStart,
        };
        var months = period switch
        {
            "current_quarter" => 3,
            "current_year" => 12,
            _ => 1,
        };
        return ((start, start.AddMonths(months).AddDays(-1)), (start.AddMonths(-months), start.AddDays(-1)));
    }

    /// <inheritdoc/>
    public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken) =>
        GetCoreAsync((string)Resolve(settings)["period"], cancellationToken);

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    private static string Iso(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<(decimal Total, int Count)> RevenueAsync((DateOnly From, DateOnly To) range, CancellationToken cancellationToken)
    {
        var rows = await invoices.ListAsync(
            i => i.InvoiceType != InvoiceTypes.Proforma && i.Date >= range.From && i.Date <= range.To,
            cancellationToken).ConfigureAwait(false);
        var total = rows.Sum(i => string.Equals(i.InvoiceType, InvoiceTypes.CreditNote, StringComparison.Ordinal) ? -i.TotalNet : i.TotalNet);
        return (Round(total), rows.Count);
    }

    private async Task<object> GetCoreAsync(string period, CancellationToken cancellationToken)
    {
        var (current, previous) = Ranges(period, context.Today);
        var (total, count) = await RevenueAsync(current, cancellationToken).ConfigureAwait(false);
        var (previousTotal, _) = await RevenueAsync(previous, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["period"] = period,
            ["currency"] = await context.CurrencyAsync(cancellationToken).ConfigureAwait(false),
            ["from"] = Iso(current.From),
            ["to"] = Iso(current.To),
            ["value"] = total,
            ["invoices_count"] = count,
            ["previous_from"] = Iso(previous.From),
            ["previous_to"] = Iso(previous.To),
            ["previous_value"] = previousTotal,
            ["change_percent"] = previousTotal != 0m
                ? Math.Round((total - previousTotal) / Math.Abs(previousTotal) * 100m, 1, MidpointRounding.AwayFromZero)
                : (decimal?)null,
        };
    }
}
