// <copyright file="PaymentRunStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Lifecycle of a payment run (batch): draft, then the CFO approval, then the execution of the transfers.
/// </summary>
public static class PaymentRunStatuses
{
    /// <summary>The run is being prepared.</summary>
    public const string Draft = "draft";

    /// <summary>The run waits for the CFO.</summary>
    public const string PendingCfoApproval = "pending_cfo_approval";

    /// <summary>The CFO authorized the run.</summary>
    public const string Authorized = "authorized";

    /// <summary>The CFO refused the run.</summary>
    public const string Rejected = "rejected";

    /// <summary>The run was paid.</summary>
    public const string Executed = "executed";

    /// <summary>The run was dropped.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The client name of <see cref="PendingCfoApproval"/>.</summary>
    public const string ClientPendingApproval = "pending_approval";

    /// <summary>The client name of <see cref="Authorized"/>.</summary>
    public const string ClientApproved = "approved";

    /// <summary>
    /// Determines whether the items of a run are still reserved by it (and so unavailable to another run).
    /// </summary>
    /// <param name="status">The wire status.</param>
    /// <returns><see langword="true"/> for a draft, pending or authorized run.</returns>
    public static bool IsActive(string? status) =>
        string.Equals(status, Draft, StringComparison.Ordinal)
        || string.Equals(status, PendingCfoApproval, StringComparison.Ordinal)
        || string.Equals(status, Authorized, StringComparison.Ordinal);

    /// <summary>
    /// Translates a status of the domain into the one of the web client.
    /// </summary>
    /// <param name="status">The wire status.</param>
    /// <returns>The client status.</returns>
    public static string ToClient(string status) => status switch
    {
        PendingCfoApproval => ClientPendingApproval,
        Authorized => ClientApproved,
        _ => status,
    };

    /// <summary>
    /// Translates a status of the web client into the one of the domain.
    /// </summary>
    /// <param name="status">The client status.</param>
    /// <returns>The wire status.</returns>
    public static string FromClient(string status) => status switch
    {
        ClientPendingApproval => PendingCfoApproval,
        ClientApproved => Authorized,
        _ => status,
    };
}
