// <copyright file="CmmsReorderVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Cmms;

/// <summary>The statuses and triggers of the reorder requests.</summary>
public static class CmmsReorderVocabulary
{
    /// <summary>Waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>Approved without a purchase requisition.</summary>
    public const string Approved = "approved";

    /// <summary>Turned into a purchase requisition.</summary>
    public const string Converted = "converted";

    /// <summary>Refused.</summary>
    public const string Rejected = "rejected";

    /// <summary>Raised by the consumption of a work order.</summary>
    public const string WorkOrderTrigger = "work_order";

    /// <summary>Raised by the stock check.</summary>
    public const string ThresholdTrigger = "threshold";

    /// <summary>Asked for by hand.</summary>
    public const string ManualTrigger = "manual";

    /// <summary>Gets the statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Pending, Approved, Converted, Rejected];
}
