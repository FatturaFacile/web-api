// <copyright file="InvoiceScheduleKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of billed period of a subscription.
/// </summary>
public static class InvoiceScheduleKinds
{
    /// <summary>A recurring period.</summary>
    public const string Recurring = "recurring";

    /// <summary>The invoice of a proration (a plan or quantity change).</summary>
    public const string Proration = "proration";

    /// <summary>The credit note of a proration or of a cancellation.</summary>
    public const string Credit = "credit";
}
