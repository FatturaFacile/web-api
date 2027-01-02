// <copyright file="RecoveryWorkflow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The status workflow of a recovery case.
/// </summary>
public static class RecoveryWorkflow
{
    /// <summary>A new case.</summary>
    public const string Open = "open";

    /// <summary>Being worked on.</summary>
    public const string InProgress = "in_progress";

    /// <summary>Waiting for the customer.</summary>
    public const string PendingCustomer = "pending_customer";

    /// <summary>Resolved.</summary>
    public const string Resolved = "resolved";

    /// <summary>Closed.</summary>
    public const string Closed = "closed";

    /// <summary>Whether a status ends the work.</summary>
    /// <param name="status">The status.</param>
    /// <returns>True for resolved and closed.</returns>
    public static bool IsFinal(string status) =>
        string.Equals(status, Resolved, StringComparison.Ordinal) || string.Equals(status, Closed, StringComparison.Ordinal);

    /// <summary>The statuses a case can move to.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The next statuses.</returns>
    public static IReadOnlyList<string> Next(string status) => status switch
    {
        Open => [InProgress, PendingCustomer, Resolved, Closed],
        InProgress => [PendingCustomer, Resolved, Closed],
        PendingCustomer => [InProgress, Resolved, Closed],
        Resolved => [Closed, InProgress],
        _ => [],
    };
}
