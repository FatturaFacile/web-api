// <copyright file="PayableItemStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// Where a supplier open item stands on its way to payment. A held item (disputed or administratively blocked) can never be
/// proposed, authorized or paid until the hold is released with an audited reason.
/// </summary>
public static class PayableItemStatuses
{
    /// <summary>The item is free to be proposed for payment.</summary>
    public const string Open = "open";

    /// <summary>A draft or pending payment run reserves the item.</summary>
    public const string InProposal = "in_proposal";

    /// <summary>An approved payment run reserves the item.</summary>
    public const string Authorized = "authorized";

    /// <summary>Nothing is left to pay.</summary>
    public const string Paid = "paid";

    /// <summary>The item is in dispute with the supplier.</summary>
    public const string Disputed = "disputed";

    /// <summary>The item is under administrative block.</summary>
    public const string Blocked = "blocked";

    /// <summary>The name of the "in proposal" status in the contract of the web client.</summary>
    public const string ClientInBatch = "in_batch";

    /// <summary>
    /// Determines whether a status is a hold (dispute or administrative block).
    /// </summary>
    /// <param name="status">The wire status.</param>
    /// <returns><see langword="true"/> for a dispute or a block.</returns>
    public static bool IsHold(string? status) =>
        string.Equals(status, Disputed, StringComparison.Ordinal) || string.Equals(status, Blocked, StringComparison.Ordinal);

    /// <summary>
    /// Determines whether a status reserves the item for a payment run.
    /// </summary>
    /// <param name="status">The wire status.</param>
    /// <returns><see langword="true"/> for "in_proposal" and "authorized".</returns>
    public static bool IsReserved(string? status) =>
        string.Equals(status, InProposal, StringComparison.Ordinal) || string.Equals(status, Authorized, StringComparison.Ordinal);

    /// <summary>
    /// Translates a status of the domain into the one of the web client ("in_proposal" is "in_batch").
    /// </summary>
    /// <param name="status">The wire status.</param>
    /// <returns>The client status.</returns>
    public static string ToClient(string status) =>
        string.Equals(status, InProposal, StringComparison.Ordinal) ? ClientInBatch : status;

    /// <summary>
    /// Translates a status of the web client into the one of the domain ("in_batch" is "in_proposal").
    /// </summary>
    /// <param name="status">The client status.</param>
    /// <returns>The wire status.</returns>
    public static string FromClient(string status) =>
        string.Equals(status, ClientInBatch, StringComparison.Ordinal) ? InProposal : status;
}
