// <copyright file="PreservationProposalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The states of a disposal proposal.</summary>
public static class PreservationProposalStatuses
{
    /// <summary>Waiting for a decision.</summary>
    public const string Pending = "pending";

    /// <summary>Approved, waiting to be executed.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Executed: the files were destroyed.</summary>
    public const string Executed = "executed";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Pending, Approved, Rejected, Executed];
}
