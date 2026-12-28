// <copyright file="NotificationAlertMetrics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The figures an alert rule can watch.</summary>
public static class NotificationAlertMetrics
{
    /// <summary>Overdue amount of one customer.</summary>
    public const string CustomerOverdueTotal = "customer_overdue_total";

    /// <summary>Open amount of all invoices.</summary>
    public const string OpenInvoicesTotal = "open_invoices_total";

    /// <summary>Stock rules below their minimum.</summary>
    public const string LowStockItemsCount = "low_stock_items_count";

    /// <summary>Electronic invoices rejected by SDI.</summary>
    public const string SdiRejectedCount = "sdi_rejected_count";

    /// <summary>Gets the figures.</summary>
    public static IReadOnlyList<string> All { get; } = [CustomerOverdueTotal, OpenInvoicesTotal, LowStockItemsCount, SdiRejectedCount];
}
