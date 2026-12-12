// <copyright file="PaymentProposalStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The statuses of a payment proposal (Laravel "PaymentProposal").
/// </summary>
public static class PaymentProposalStatuses
{
    /// <summary>Prepared, waiting for a second person to approve it.</summary>
    public const string Draft = "draft";

    /// <summary>Approved: the proposal became a payment batch.</summary>
    public const string Converted = "converted";

    /// <summary>Refused, with a reason.</summary>
    public const string Rejected = "rejected";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Converted, Rejected];
}
