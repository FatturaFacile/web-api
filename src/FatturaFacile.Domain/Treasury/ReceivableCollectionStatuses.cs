// <copyright file="ReceivableCollectionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The states of an expected collection.</summary>
public static class ReceivableCollectionStatuses
{
    /// <summary>Nothing received.</summary>
    public const string Pending = "pending";

    /// <summary>Partly received.</summary>
    public const string Partial = "partial";

    /// <summary>Past due and ready for dunning.</summary>
    public const string Overdue = "overdue";

    /// <summary>Fully received.</summary>
    public const string Collected = "collected";
}
