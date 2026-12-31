// <copyright file="OmniLinkedEntityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The records a conversation can start from.</summary>
public static class OmniLinkedEntityTypes
{
    /// <summary>An invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>A quote.</summary>
    public const string Quote = "quote";

    /// <summary>An appointment.</summary>
    public const string Appointment = "appointment";

    /// <summary>A support ticket.</summary>
    public const string SupportTicket = "support_ticket";

    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>A contact.</summary>
    public const string Contact = "contact";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Invoice, Quote, Appointment, SupportTicket, SalesOrder, Contact];
}
