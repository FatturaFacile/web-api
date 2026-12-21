// <copyright file="AssociationPaymentLink.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// Online payment link for an association fee instalment ("assoc_payment_links").
/// </summary>
public sealed class AssociationPaymentLink : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Status for a pending payment link.</summary>
    public const string PendingStatus = "pending";

    /// <summary>Status for a paid payment link.</summary>
    public const string PaidStatus = "paid";

    /// <summary>Status for a failed payment link.</summary>
    public const string FailedStatus = "failed";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the fee instalment identifier.</summary>
    public Guid FeeInstalmentId { get; set; }

    /// <summary>Gets or sets the payment provider name.</summary>
    public string Provider { get; set; } = "local";

    /// <summary>Gets or sets the unique provider reference.</summary>
    public string ProviderReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the payable amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the status ("pending", "paid", "failed").</summary>
    public string Status { get; set; } = PendingStatus;

    /// <summary>Gets or sets the optional expiration timestamp.</summary>
    public DateTime? ExpiresAt { get; set; }

    /// <summary>Gets or sets when the payment was completed.</summary>
    public DateTime? PaidAt { get; set; }

    /// <summary>Gets or sets the linked fee payment identifier.</summary>
    public Guid? FeePaymentId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
