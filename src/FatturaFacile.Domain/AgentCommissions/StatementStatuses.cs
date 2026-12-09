// <copyright file="StatementStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The status of a commission statement.
/// </summary>
public static class StatementStatuses
{
    /// <summary>Longest stored value.</summary>
    public const int MaxLength = 20;

    /// <summary>Drawn up and not approved yet.</summary>
    public const string Draft = "draft";

    /// <summary>Approved for payment.</summary>
    public const string Approved = "approved";

    /// <summary>The commission invoice or self-billing data is prepared.</summary>
    public const string Invoiced = "invoiced";

    /// <summary>Settled.</summary>
    public const string Paid = "paid";

    /// <summary>Voided.</summary>
    public const string Void = "void";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Approved, Invoiced, Paid, Void];
}
