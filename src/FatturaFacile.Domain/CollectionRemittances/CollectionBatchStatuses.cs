// <copyright file="CollectionBatchStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The statuses of a remittance.</summary>
public static class CollectionBatchStatuses
{
    /// <summary>Draft.</summary>
    public const string Draft = "DRAFT";

    /// <summary>Validated.</summary>
    public const string Validated = "VALIDATED";

    /// <summary>Bank file generated.</summary>
    public const string FileGenerated = "FILE_GENERATED";

    /// <summary>Sent to the bank.</summary>
    public const string Submitted = "SUBMITTED_TO_BANK";

    /// <summary>Some items settled.</summary>
    public const string PartiallySettled = "PARTIALLY_SETTLED";

    /// <summary>Every item settled.</summary>
    public const string Settled = "SETTLED";

    /// <summary>Closed with unpaid items.</summary>
    public const string ClosedWithUnpaids = "CLOSED_WITH_UNPAIDS";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Validated, FileGenerated, Submitted, PartiallySettled, Settled, ClosedWithUnpaids];

    /// <summary>Gets the statuses that still hold the credit line.</summary>
    public static IReadOnlyList<string> Active { get; } = [Validated, FileGenerated, Submitted, PartiallySettled];
}
