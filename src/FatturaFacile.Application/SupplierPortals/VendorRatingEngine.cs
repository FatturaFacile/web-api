// <copyright file="VendorRatingEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Quality;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>
/// Measures the four KPIs of a supplier over the rolling window of the rules; nothing is stored. A blocking issue of the
/// compliance dossier forces the tier BLOCKED whatever the score.
/// </summary>
/// <param name="sources">The purchasing and quality records.</param>
/// <param name="dossier">The compliance dossier.</param>
public sealed class VendorRatingEngine(VendorRatingSources sources, SupplierDossierBuilder dossier)
{
    private const decimal MaxPenalty = 50m;

    private static readonly string[] Ignored = [PurchaseOrderStatus.Draft, PurchaseOrderStatus.Cancelled, PurchaseOrderStatus.Rejected];

    /// <summary>Rates a supplier.</summary>
    /// <param name="supplier">The supplier.</param>
    /// <param name="rules">The rules.</param>
    /// <param name="asOf">The last day of the window.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rating.</returns>
    public Task<VendorRatingResult> RateAsync(Supplier supplier, VendorRatingRules rules, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(supplier);
        ArgumentNullException.ThrowIfNull(rules);
        return RateCoreAsync(supplier, rules, asOf, cancellationToken);
    }

    private static string Count(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static Dictionary<string, string?> Sample(params (string Key, string? Value)[] values) =>
        values.ToDictionary(v => v.Key, v => v.Value, StringComparer.Ordinal);

    private static VendorRatingKpiResult Delivery(IReadOnlyList<PurchaseOrder> orders, IReadOnlyList<PurchaseOrderLine> lines, IReadOnlyList<PurchaseReceipt> receipts, IReadOnlyList<PurchaseReceiptLine> received, (DateOnly From, DateOnly To) window)
    {
        var byId = orders.Where(o => !Ignored.Contains(o.Status, StringComparer.Ordinal)).ToDictionary(o => o.Id);
        var dates = receipts.ToDictionary(r => r.Id, r => r.ReceivedDate);
        var byLine = received.ToLookup(l => l.PurchaseOrderLineId);
        var judged = 0;
        var onTime = 0;
        var inFull = 0;
        var otif = 0;
        foreach (var line in lines)
        {
            if (!byId.TryGetValue(line.PurchaseOrderId, out var order))
            {
                continue;
            }

            var due = line.ConfirmedDeliveryDate ?? line.PromisedDeliveryDate ?? line.ExpectedDeliveryDate ?? order.ExpectedDeliveryDate ?? order.DeliveryDueDate;
            var target = line.QuantityConfirmed ?? (line.QuantityOrdered - line.QuantityCancelled);
            if (due is not { } day || day < window.From || day > window.To || target <= 0m)
            {
                continue;
            }

            var total = byLine[line.Id].Sum(l => l.QuantityReceived);
            var byDue = byLine[line.Id].Where(l => dates.TryGetValue(l.PurchaseReceiptId, out var date) && date <= day).Sum(l => l.QuantityReceived);
            judged++;
            onTime += byDue > 0m ? 1 : 0;
            inFull += total >= target ? 1 : 0;
            otif += byDue >= target ? 1 : 0;
        }

        return new(
            VendorRatingVocabulary.Delivery,
            VendorRatingMath.Percent(otif, judged),
            Sample(("lines", Count(judged)), ("on_time_lines", Count(onTime)), ("in_full_lines", Count(inFull)), ("otif_lines", Count(otif)), ("late_or_short_lines", Count(judged - otif))));
    }

    private static VendorRatingKpiResult Quality(IReadOnlyList<PurchaseReceiptLine> lines, IReadOnlyList<QualityNonconformity> reports)
    {
        var received = lines.Sum(l => l.QuantityReceived);
        var kept = lines.Sum(l => Math.Max(0m, (string.Equals(l.InspectionStatus, PurchaseReceiptLine.NotRequiredInspection, StringComparison.Ordinal) ? l.QuantityAccepted : l.QuantityReleased) - l.QuantityReturned));
        var acceptance = VendorRatingMath.Percent(kept, received);
        var penalty = 0m;
        var open = 0;
        foreach (var report in reports)
        {
            var points = report.Severity switch { QualityVocabulary.Critical => 15m, QualityVocabulary.Major => 5m, _ => 2m };
            var isOpen = QualityVocabulary.OpenStatuses.Contains(report.Status, StringComparer.Ordinal);
            open += isOpen ? 1 : 0;
            penalty += isOpen ? points : points / 2m;
        }

        penalty = Math.Min(VendorRatingMath.Round(penalty), MaxPenalty);
        var rejected = lines.Count(l => l.QuantityRejected > 0m);
        decimal? value = acceptance is null && reports.Count == 0 ? null : Math.Max(0m, (acceptance ?? 100m) - penalty);
        return new(
            VendorRatingVocabulary.Quality,
            value,
            Sample(
                ("receipt_lines", Count(lines.Count)),
                ("inspected_lines", Count(lines.Count(l => !string.Equals(l.InspectionStatus, PurchaseReceiptLine.NotRequiredInspection, StringComparison.Ordinal)))),
                ("rejected_lines", Count(rejected)),
                ("rejected_lines_percent", VendorRatingMath.Text(VendorRatingMath.Percent(rejected, lines.Count))),
                ("acceptance_rate", VendorRatingMath.Text(acceptance)),
                ("ncr_count", Count(reports.Count)),
                ("ncr_open", Count(open)),
                ("ncr_penalty", VendorRatingMath.Text(penalty))));
    }

    private async Task<VendorRatingKpiResult> PriceAsync(Guid supplierId, IReadOnlyList<PurchaseOrder> orders, IReadOnlyList<PurchaseOrderLine> lines, (DateOnly From, DateOnly To) window, CancellationToken cancellationToken)
    {
        var inWindow = orders.Where(o => !Ignored.Contains(o.Status, StringComparer.Ordinal) && o.Date >= window.From && o.Date <= window.To).Select(o => o.Id).ToHashSet();
        var priced = lines.Where(l => l.ListUnitPrice is not null && inWindow.Contains(l.PurchaseOrderId)).ToList();
        var atList = priced.Sum(l => l.QuantityOrdered * l.ListUnitPrice!.Value);
        var atOrder = priced.Sum(l => l.QuantityOrdered * l.UnitPrice);
        decimal? quoted = VendorRatingMath.Percent(atList, atOrder) is { } share ? Math.Min(100m, share) : null;

        var from = window.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var until = window.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var runs = await sources.MatchingRuns.ListAsync(r => r.SupplierId == supplierId && r.IsCurrent && r.EvaluatedAt >= from && r.EvaluatedAt < until, cancellationToken).ConfigureAwait(false);
        var runIds = runs.Select(r => r.Id).ToList();
        var matched = runIds.Count == 0
            ? []
            : (await sources.MatchLines.ListAsync(l => runIds.Contains(l.RunId), cancellationToken).ConfigureAwait(false))
                .Where(l => l.OrderedUnitPrice > 0m && l.InvoicedUnitPrice > 0m && l.InvoicedQuantity > 0m)
                .ToList();
        var ordered = matched.Sum(l => l.OrderedUnitPrice * l.InvoicedQuantity);
        var overspend = matched.Sum(l => Math.Max(0m, l.InvoicedUnitPrice - l.OrderedUnitPrice) * l.InvoicedQuantity);
        decimal? invoiced = VendorRatingMath.Percent(overspend, ordered) is { } over ? Math.Max(0m, 100m - over) : null;

        decimal[] scores = [.. new[] { quoted, invoiced }.OfType<decimal>()];
        return new(
            VendorRatingVocabulary.Price,
            scores.Length == 0 ? null : VendorRatingMath.Round(scores.Sum() / scores.Length),
            Sample(("priced_order_lines", Count(priced.Count)), ("quoted_price_score", VendorRatingMath.Text(quoted)), ("invoice_lines", Count(matched.Count)), ("invoiced_price_score", VendorRatingMath.Text(invoiced))));
    }

    private async Task<VendorRatingResult> RateCoreAsync(Supplier supplier, VendorRatingRules rules, DateOnly asOf, CancellationToken cancellationToken)
    {
        var supplierId = supplier.Id;
        var contactId = supplier.ContactId ?? supplier.Id;
        (DateOnly From, DateOnly To) window = (asOf.AddMonths(-rules.WindowMonths).AddDays(1), asOf);

        var orders = await sources.Orders.ListAsync(o => o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        var orderIds = orders.Select(o => o.Id).ToList();
        var lines = orderIds.Count == 0 ? [] : await sources.OrderLines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var receipts = orderIds.Count == 0 ? [] : await sources.Receipts.ListAsync(r => orderIds.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var receiptIds = receipts.Select(r => r.Id).ToList();
        var received = receiptIds.Count == 0 ? [] : await sources.ReceiptLines.ListAsync(l => receiptIds.Contains(l.PurchaseReceiptId), cancellationToken).ConfigureAwait(false);
        var windowIds = receipts.Where(r => r.ReceivedDate >= window.From && r.ReceivedDate <= window.To).Select(r => r.Id).ToHashSet();
        var reports = await sources.Nonconformities.ListAsync(
            n => (n.SupplierId == supplierId || n.ContactId == supplierId || n.ContactId == contactId) && n.DetectedAt >= window.From,
            cancellationToken).ConfigureAwait(false);
        reports = [.. reports.Where(n => string.Equals(n.Source, NcrVocabulary.SupplierSource, StringComparison.Ordinal) && !string.Equals(n.Status, QualityVocabulary.Cancelled, StringComparison.Ordinal) && n.DetectedAt <= window.To)];
        var compliance = (await dossier.BuildAsync(supplier, cancellationToken).ConfigureAwait(false)).Summary;

        List<VendorRatingKpiResult> results =
        [
            Delivery(orders, lines, receipts, received, window),
            Quality([.. received.Where(l => windowIds.Contains(l.PurchaseReceiptId))], reports),
            await PriceAsync(supplierId, orders, lines, window, cancellationToken).ConfigureAwait(false),
            new(
                VendorRatingVocabulary.Compliance,
                compliance.CompletenessPercent is { } percent ? decimal.Parse(percent, CultureInfo.InvariantCulture) : null,
                Sample(("completeness_percent", compliance.CompletenessPercent), ("blocking_issues", Count(compliance.BlockingIssues.Count)))),
        ];

        var (score, kpis) = VendorRatingMath.Combine(results, rules);
        var tier = score is { } value ? VendorRatingMath.TierFor(rules, value) : null;
        if (compliance.BlockingIssues.Count > 0)
        {
            tier = VendorRatingVocabulary.Blocked;
        }

        return new(score, tier, kpis, compliance.BlockingIssues, rules, window.From, window.To);
    }
}
