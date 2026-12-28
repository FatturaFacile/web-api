// <copyright file="DocumentTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The documents with a print language, and the module that guards each.</summary>
public static class DocumentTypes
{
    /// <summary>Invoices.</summary>
    public const string Invoice = "invoice";

    /// <summary>Quotes.</summary>
    public const string Quote = "quote";

    /// <summary>Delivery notes.</summary>
    public const string DeliveryNote = "delivery_note";

    /// <summary>Payment reminders.</summary>
    public const string PaymentReminder = "payment_reminder";

    /// <summary>Purchase orders.</summary>
    public const string PurchaseOrder = "purchase_order";

    /// <summary>Gets the module of a document type, or <see langword="null"/> for an unknown type.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The module.</returns>
    public static string? ModuleOf(string type) => type switch
    {
        Invoice or Quote or DeliveryNote or PaymentReminder => "invoicing",
        PurchaseOrder => "procurement",
        _ => null,
    };
}
