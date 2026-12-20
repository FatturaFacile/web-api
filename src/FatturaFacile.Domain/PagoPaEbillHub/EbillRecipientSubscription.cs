// <copyright file="EbillRecipientSubscription.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>What the network said about a customer of a biller ("ebill_recipient_subscriptions").</summary>
public sealed class EbillRecipientSubscription : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the biller profile.</summary>
    public Guid BillerProfileId { get; set; }

    /// <summary>Gets or sets the account of the customer at the network.</summary>
    public string? EbillAccountId { get; set; }

    /// <summary>Gets or sets the e-mail address the customer was looked up by.</summary>
    public string? LookupEmail { get; set; }

    /// <summary>Gets or sets the UID the customer was looked up by.</summary>
    public string? LookupUid { get; set; }

    /// <summary>Gets or sets the status, see <see cref="EbillSubscriptionStatuses"/>.</summary>
    public string SubscriptionStatus { get; set; } = EbillSubscriptionStatuses.NotSubscribed;

    /// <summary>Gets or sets a value indicating whether a standing approval is in force.</summary>
    public bool StandingApprovalActive { get; set; }

    /// <summary>Gets or sets when the network was last asked.</summary>
    public DateTime? LastVerifiedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
