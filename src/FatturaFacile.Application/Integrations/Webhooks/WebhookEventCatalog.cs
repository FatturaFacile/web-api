// <copyright file="WebhookEventCatalog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>
/// The events that can be subscribed to: only the Laravel catalogue entries the application already raises. The data
/// carries identifiers, never names or addresses.
/// </summary>
public static class WebhookEventCatalog
{
    /// <summary>Gets the events.</summary>
    public static IReadOnlyList<WebhookEventDefinition> All { get; } =
    [
        new(
            AcademyErpEvents.InvoicePosted,
            "Invoice issued",
            "invoicing",
            "A sales invoice has been posted (issued) and is final.",
            "WebhookDataInvoicingInvoicePosted",
            Fields(("invoice_id", "Invoice id (UUID)", "invoice_id"), ("customer_id", "Customer id (UUID)", "contact_id"))),
        new(
            AcademyErpEvents.SalesOrderApproved,
            "Order confirmed",
            "sales",
            "A sales order has been approved (confirmed).",
            "WebhookDataSalesOrderApproved",
            Fields(("sales_order_id", "Sales order id (UUID)", "sales_order_id"), ("approved_by", "Id of the user who approved it", "user_id"))),
        new(
            AcademyErpEvents.PurchaseOrderApproved,
            "Purchase order approved",
            "procurement",
            "A purchase order has been approved.",
            "WebhookDataProcurementPurchaseOrderApproved",
            Fields(("purchase_order_id", "Purchase order id (UUID)", "purchase_order_id"))),
    ];

    /// <summary>Finds an event.</summary>
    /// <param name="name">The name.</param>
    /// <returns>The event, or null.</returns>
    public static WebhookEventDefinition? Find(string? name) =>
        All.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.Ordinal));

    private static Dictionary<string, WebhookFieldDefinition> Fields(params (string Name, string Description, string Source)[] entries) =>
        entries.ToDictionary(f => f.Name, f => new WebhookFieldDefinition("string", Nullable: true, f.Description, f.Source), StringComparer.Ordinal);
}
