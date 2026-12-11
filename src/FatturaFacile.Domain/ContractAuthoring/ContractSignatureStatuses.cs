// <copyright file="ContractSignatureStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ContractAuthoring;

/// <summary>
/// The states of an e-signature request (Laravel "ContractSignatureRequest::Statuses").
/// </summary>
public static class ContractSignatureStatuses
{
    /// <summary>The request is prepared and not sent.</summary>
    public const string Draft = "draft";

    /// <summary>The request was sent to the signers.</summary>
    public const string Sent = "sent";

    /// <summary>Every signer signed.</summary>
    public const string Completed = "completed";

    /// <summary>A signer declined.</summary>
    public const string Declined = "declined";

    /// <summary>The request was cancelled.</summary>
    public const string Cancelled = "cancelled";

    /// <summary>The request expired before everyone signed.</summary>
    public const string Expired = "expired";

    /// <summary>Gets every state.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Sent, Completed, Declined, Cancelled, Expired];

    /// <summary>Gets the states of a request that is still running.</summary>
    public static IReadOnlyList<string> Open { get; } = [Draft, Sent];
}
