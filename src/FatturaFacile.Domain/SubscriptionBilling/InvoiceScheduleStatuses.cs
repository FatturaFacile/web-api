// <copyright file="InvoiceScheduleStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The statuses of a billed period.
/// </summary>
public static class InvoiceScheduleStatuses
{
    /// <summary>Planned.</summary>
    public const string Scheduled = "scheduled";

    /// <summary>Claimed by a billing that is not finished.</summary>
    public const string Processing = "processing";

    /// <summary>Invoiced.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>Nothing to invoice for the period.</summary>
    public const string Skipped = "skipped";

    /// <summary>The invoice could not be created; the next billing tries again.</summary>
    public const string Failed = "failed";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "cancelled";
}
