// <copyright file="EbillSubscriptionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>What the network said about a customer of a biller.</summary>
public sealed record EbillSubscriptionDto
{
    /// <summary>Gets the identifier; empty when the answer is not stored because it is not about a customer of the company.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the customer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the biller profile.</summary>
    public Guid BillerProfileId { get; init; }

    /// <summary>Gets the account of the customer at the network.</summary>
    public string? EbillAccountId { get; init; }

    /// <summary>Gets the e-mail address the customer was looked up by.</summary>
    public string? LookupEmail { get; init; }

    /// <summary>Gets the UID the customer was looked up by.</summary>
    public string? LookupUid { get; init; }

    /// <summary>Gets the status.</summary>
    public string SubscriptionStatus { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a standing approval is in force.</summary>
    public bool StandingApprovalActive { get; init; }

    /// <summary>Gets when the network was last asked.</summary>
    public DateTime? LastVerifiedAt { get; init; }
}
