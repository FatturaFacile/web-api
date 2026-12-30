// <copyright file="TerminalTransactionStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalPrinters;

/// <summary>The states of a payment on a terminal.</summary>
public static class TerminalTransactionStatuses
{
    /// <summary>Recorded, not yet handed to the terminal.</summary>
    public const string Initiated = "Initiated";

    /// <summary>The terminal waits for the customer.</summary>
    public const string AwaitingCustomer = "AwaitingCustomer";

    /// <summary>Paid.</summary>
    public const string Approved = "Approved";

    /// <summary>Refused.</summary>
    public const string Declined = "Declined";

    /// <summary>Cancelled.</summary>
    public const string Cancelled = "Cancelled";

    /// <summary>Left unfinished for too long.</summary>
    public const string Timeout = "Timeout";

    /// <summary>The terminal could not be used.</summary>
    public const string Error = "Error";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Initiated, AwaitingCustomer, Approved, Declined, Cancelled, Timeout, Error];

    /// <summary>Whether a state can never change again.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> for a final state.</returns>
    public static bool IsFinal(string status) => status is not (Initiated or AwaitingCustomer);
}
