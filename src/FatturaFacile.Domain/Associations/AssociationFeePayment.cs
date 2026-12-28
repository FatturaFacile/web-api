// <copyright file="AssociationFeePayment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A payment of a fee instalment ("assoc_fee_payments").
/// </summary>
public sealed class AssociationFeePayment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Method of an online payment.</summary>
    public const string OnlineMethod = "online";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the instalment identifier.</summary>
    public Guid FeeInstalmentId { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the payment date.</summary>
    public DateOnly PaidOn { get; set; }

    /// <summary>Gets or sets the payment method.</summary>
    public string Method { get; set; } = string.Empty;

    /// <summary>Gets or sets the external reference.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets the accounting document.</summary>
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the accounting payment.</summary>
    public Guid? PaymentId { get; set; }

    /// <summary>Gets or sets the receipt identifier.</summary>
    public Guid? ReceiptId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
