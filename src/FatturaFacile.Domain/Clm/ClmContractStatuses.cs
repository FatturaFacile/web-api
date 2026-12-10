// <copyright file="ClmContractStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Clm;

/// <summary>
/// The lifecycle states of a CLM contract.
/// </summary>
public static class ClmContractStatuses
{
    /// <summary>The value "Draft".</summary>
    public const string Draft = "Draft";

    /// <summary>The value "InNegotiation".</summary>
    public const string InNegotiation = "InNegotiation";

    /// <summary>The value "PendingSignature".</summary>
    public const string PendingSignature = "PendingSignature";

    /// <summary>The value "Active".</summary>
    public const string Active = "Active";

    /// <summary>The value "NoticeGiven".</summary>
    public const string NoticeGiven = "NoticeGiven";

    /// <summary>The value "Expired".</summary>
    public const string Expired = "Expired";

    /// <summary>The value "Terminated".</summary>
    public const string Terminated = "Terminated";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, InNegotiation, PendingSignature, Active, NoticeGiven, Expired, Terminated];

    /// <summary>Determines whether a contract in a state can still be edited: not once it is terminated or expired.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the contract can be edited.</returns>
    public static bool CanBeEdited(string status) => !Is(status, Terminated, Expired);

    /// <summary>Determines whether a contract in a state can be sent for signature: a draft or a contract in negotiation.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the contract can be sent.</returns>
    public static bool CanBeSentForSignature(string status) => Is(status, Draft, InNegotiation);

    /// <summary>Determines whether a contract in a state can be renewed: not a draft, not after a notice, not once terminated.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the contract can be renewed.</returns>
    public static bool CanBeRenewed(string status) => !Is(status, NoticeGiven, Terminated, Draft);

    /// <summary>Determines whether a contract in a state can receive a termination notice: an active one or one waiting for signature.</summary>
    /// <param name="status">The state.</param>
    /// <returns><see langword="true"/> when the contract can receive a notice.</returns>
    public static bool CanReceiveNotice(string status) => Is(status, Active, PendingSignature);

    private static bool Is(string status, params ReadOnlySpan<string> candidates)
    {
        foreach (var candidate in candidates)
        {
            if (string.Equals(status, candidate, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
