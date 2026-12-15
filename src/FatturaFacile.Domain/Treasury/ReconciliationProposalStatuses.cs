// <copyright file="ReconciliationProposalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The states of a proposal of the smart reconciliation.</summary>
public static class ReconciliationProposalStatuses
{
    /// <summary>Waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>Booked.</summary>
    public const string Applied = "applied";

    /// <summary>Discarded by a person: it is not proposed again for the same line.</summary>
    public const string Rejected = "rejected";

    /// <summary>Replaced by a newer computation or by another proposal of the line.</summary>
    public const string Superseded = "superseded";
}
